"""Preliminary inspection of acquired GTFS Schedule archives.

This tool uses only the Python standard library.

It supports source investigation and does not implement
the production routing engine or a complete GTFS validator.
"""

import argparse
import csv
import hashlib
import io
import json
import re
from collections import Counter, defaultdict
from datetime import date, datetime
from pathlib import Path
from zipfile import ZipFile


CORE_FIELDS = {
    "agency.txt": ("agency_name",),
    "routes.txt": ("route_id", "route_type"),
    "trips.txt": ("route_id", "service_id", "trip_id"),
    "stops.txt": ("stop_id",),
    "stop_times.txt": (
        "trip_id",
        "stop_id",
        "stop_sequence",
        "arrival_time",
        "departure_time",
    ),
}

WEEKDAYS = (
    "monday",
    "tuesday",
    "wednesday",
    "thursday",
    "friday",
    "saturday",
    "sunday",
)

PROBE_DATES = (
    date(2026, 12, 28),
    date(2027, 1, 12),
)


def digest_file(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def read_table(archive, name, required_fields=()):
    if name not in archive.namelist():
        raise ValueError(f"Missing table: {name}")

    with archive.open(name) as stream:
        wrapper = io.TextIOWrapper(
            stream,
            encoding="utf-8-sig",
            errors="strict",
            newline="",
        )

        reader = csv.DictReader(wrapper, strict=True)
        headers = reader.fieldnames or []

        if not headers:
            raise ValueError(f"Missing CSV header: {name}")

        if len(headers) != len(set(headers)):
            raise ValueError(f"Duplicate CSV columns: {name}")

        missing = set(required_fields) - set(headers)

        if missing:
            raise ValueError(
                f"Missing columns in {name}: {sorted(missing)}"
            )

        rows = []

        for row in reader:
            if None in row or any(value is None for value in row.values()):
                raise ValueError(f"Malformed CSV row in {name}")

            rows.append(row)

        return rows


def key_diagnostics(rows, fields):
    keys = [
        tuple(row[field] for field in fields)
        for row in rows
    ]

    counts = Counter(keys)

    return {
        "row_count": len(keys),
        "distinct_keys": len(counts),
        "duplicate_rows_beyond_first": sum(
            count - 1
            for count in counts.values()
            if count > 1
        ),
        "rows_with_empty_key": sum(
            any(value == "" for value in key)
            for key in keys
        ),
    }


def parse_date(value):
    if not re.fullmatch(r"[0-9]{8}", value):
        raise ValueError(f"Invalid GTFS date: {value!r}")

    return datetime.strptime(value, "%Y%m%d").date()


def parse_time(value):
    if value == "":
        return None

    match = re.fullmatch(
        r"([0-9]{1,}):([0-9]{2}):([0-9]{2})",
        value,
    )

    if match is None:
        raise ValueError(f"Invalid time: {value!r}")

    hours, minutes, seconds = map(int, match.groups())

    if minutes >= 60 or seconds >= 60:
        raise ValueError(f"Invalid time: {value!r}")

    return hours * 3600 + minutes * 60 + seconds


def inspect_calendars(archive, trips):
    names = archive.namelist()
    calendars = []
    exceptions = []

    if "calendar.txt" in names:
        calendars = read_table(
            archive,
            "calendar.txt",
            ("service_id", "start_date", "end_date", *WEEKDAYS),
        )

    if "calendar_dates.txt" in names:
        exceptions = read_table(
            archive,
            "calendar_dates.txt",
            ("service_id", "date", "exception_type"),
        )

    if not calendars and not exceptions:
        raise ValueError("No populated service calendar table")

    regular_services = {}

    for row in calendars:
        service_id = row["service_id"]

        if not service_id or service_id in regular_services:
            raise ValueError(
                f"Invalid or duplicate calendar service: {service_id!r}"
            )

        start = parse_date(row["start_date"])
        end = parse_date(row["end_date"])

        if start > end:
            raise ValueError(f"Invalid calendar interval: {service_id}")

        if any(row[day] not in {"0", "1"} for day in WEEKDAYS):
            raise ValueError(f"Invalid calendar flag: {service_id}")

        regular_services[service_id] = (
            start,
            end,
            tuple(row[day] == "1" for day in WEEKDAYS),
        )

    exception_lookup = {}

    for row in exceptions:
        service_date = parse_date(row["date"])
        service_id = row["service_id"]
        exception_type = row["exception_type"]

        key = (service_id, service_date)

        if not service_id or key in exception_lookup:
            raise ValueError(f"Invalid or duplicate exception: {key}")

        if exception_type not in {"1", "2"}:
            raise ValueError(f"Invalid exception type: {exception_type}")

        exception_lookup[key] = exception_type

    declared_services = set(regular_services)

    declared_services.update(
        service_id
        for service_id, _ in exception_lookup
    )

    added_services = {
        service_id
        for (service_id, _), exception_type in exception_lookup.items()
        if exception_type == "1"
    }

    removal_only_services = (
        declared_services
        - set(regular_services)
        - added_services
    )

    probes = {}

    for probe in PROBE_DATES:
        active = {
            service_id
            for service_id, (start, end, flags)
            in regular_services.items()
            if start <= probe <= end and flags[probe.weekday()]
        }

        for (service_id, service_date), exception_type in exception_lookup.items():
            if service_date != probe:
                continue

            if exception_type == "1":
                active.add(service_id)
            else:
                active.discard(service_id)

        probes[probe.isoformat()] = {
            "active_service_ids": len(active),
            "active_trip_definitions": sum(
                row["service_id"] in active
                for row in trips
            ),
        }

    starts = [
        start
        for start, _, _ in regular_services.values()
    ]

    ends = [
        end
        for _, end, _ in regular_services.values()
    ]

    exception_dates = [
        service_date
        for _, service_date in exception_lookup
    ]

    all_starts = starts + exception_dates
    all_ends = ends + exception_dates

    return {
        "calendar_rows": len(calendars),
        "exception_rows": len(exceptions),
        "declared_date_extent_start": (
            min(all_starts).isoformat() if all_starts else None
        ),
        "declared_date_extent_end": (
            max(all_ends).isoformat() if all_ends else None
        ),
        "trips_with_unknown_service": sum(
            row["service_id"] not in declared_services
            for row in trips
        ),
        "trips_with_removal_only_service": sum(
            row["service_id"] in removal_only_services
            for row in trips
        ),
        "date_probes": probes,
    }


def inspect_stop_times(rows):
    seen_sequences = Counter()
    seen_locations = Counter()
    events_by_trip = defaultdict(list)

    missing_times = Counter()
    invalid_times = Counter()

    invalid_sequences = 0
    trips_with_invalid_sequences = set()
    trips_with_incomplete_times = set()

    extended_times = 0
    maximum_seconds = None

    departure_before_arrival = 0

    for row in rows:
        trip_id = row["trip_id"]
        stop_id = row["stop_id"]

        seen_locations[(trip_id, stop_id)] += 1

        sequence_text = row["stop_sequence"]

        if not re.fullmatch(r"[0-9]+", sequence_text):
            invalid_sequences += 1
            trips_with_invalid_sequences.add(trip_id)
            sequence = None
        else:
            sequence = int(sequence_text)
            seen_sequences[(trip_id, sequence)] += 1

        parsed_times = {}

        for field in ("arrival_time", "departure_time"):
            value = row[field]

            try:
                seconds = parse_time(value)
            except ValueError:
                invalid_times[field] += 1
                seconds = None

            parsed_times[field] = seconds

            if value == "":
                missing_times[field] += 1

            if seconds is None:
                trips_with_incomplete_times.add(trip_id)
                continue

            if seconds >= 86400:
                extended_times += 1

            if maximum_seconds is None or seconds > maximum_seconds:
                maximum_seconds = seconds

        arrival = parsed_times["arrival_time"]
        departure = parsed_times["departure_time"]

        if (
            arrival is not None
            and departure is not None
            and departure < arrival
        ):
            departure_before_arrival += 1

        if sequence is not None:
            events_by_trip[trip_id].append(
                (sequence, arrival, departure)
            )

    trips_with_duplicate_sequences = {
        trip_id
        for (trip_id, _), count in seen_sequences.items()
        if count > 1
    }

    trips_with_ambiguous_order = (
        trips_with_invalid_sequences
        | trips_with_duplicate_sequences
    )

    arrival_before_previous_departure = 0

    for trip_id, events in events_by_trip.items():

        if trip_id in trips_with_ambiguous_order:
            continue

        ordered = sorted(events, key=lambda event: event[0])

        for previous, current in zip(ordered, ordered[1:]):
            previous_departure = previous[2]
            current_arrival = current[1]

            if (
                previous_departure is not None
                and current_arrival is not None
                and current_arrival < previous_departure
            ):
                arrival_before_previous_departure += 1

    incomplete_chronology = (
        trips_with_ambiguous_order
        | trips_with_incomplete_times
    )

    return {
        "stop_time_rows": len(rows),
        "invalid_stop_sequences": invalid_sequences,
        "duplicate_trip_sequence_rows_beyond_first": sum(
            count - 1
            for count in seen_sequences.values()
            if count > 1
        ),
        "repeated_trip_stop_pairs": sum(
            count > 1
            for count in seen_locations.values()
        ),
        "trips_with_repeated_stops": len({
            trip_id
            for (trip_id, _), count in seen_locations.items()
            if count > 1
        }),
        "missing_time_values": dict(missing_times),
        "invalid_time_values": dict(invalid_times),
        "time_values_at_or_beyond_24_hours": extended_times,
        "maximum_scheduled_seconds": maximum_seconds,
        "departure_before_arrival": departure_before_arrival,
        "arrival_before_previous_departure": (
            arrival_before_previous_departure
        ),
        "trips_excluded_from_chronology_check_for_duplicate_sequences": (
            len(trips_with_duplicate_sequences)
        ),
        "trips_excluded_from_inter_occurrence_check_for_invalid_sequences": (
            len(trips_with_invalid_sequences)
        ),
        "trips_with_incomplete_time_values": (
            len(trips_with_incomplete_times)
        ),
        "trips_with_incomplete_chronology_check": (
            len(incomplete_chronology)
        ),
    }


def inspect_feed(path):
    with ZipFile(path) as archive:

        filenames = archive.namelist()

        if len(filenames) != len(set(filenames)):
            raise ValueError("Duplicate archive entry names")

        tables = {
            name: read_table(archive, name, fields)
            for name, fields in CORE_FIELDS.items()
        }

        routes = tables["routes.txt"]
        trips = tables["trips.txt"]
        stops = tables["stops.txt"]
        stop_times = tables["stop_times.txt"]

        route_ids = {row["route_id"] for row in routes}
        trip_ids = {row["trip_id"] for row in trips}
        stop_ids = {row["stop_id"] for row in stops}

        known_occurrence_trips = {
            row["trip_id"]
            for row in stop_times
        }

        profile = {
            "archive_files": filenames,
            "core_table_rows": {
                name: len(rows)
                for name, rows in tables.items()
            },
            "keys": {
                "routes": key_diagnostics(routes, ("route_id",)),
                "trips": key_diagnostics(trips, ("trip_id",)),
                "stops": key_diagnostics(stops, ("stop_id",)),
                "stop_times": key_diagnostics(
                    stop_times,
                    ("trip_id", "stop_sequence"),
                ),
            },
            "referential_integrity": {
                "trips_with_unknown_route": sum(
                    row["route_id"] not in route_ids
                    for row in trips
                ),
                "stop_times_with_unknown_trip": sum(
                    row["trip_id"] not in trip_ids
                    for row in stop_times
                ),
                "stop_times_with_nonempty_unknown_stop": sum(
                    bool(row["stop_id"])
                    and row["stop_id"] not in stop_ids
                    for row in stop_times
                ),
                "stop_times_with_empty_stop_id": sum(
                    not row["stop_id"]
                    for row in stop_times
                ),
                "trip_ids_without_stop_times": len(
                    trip_ids - known_occurrence_trips
                ),
            },
            "route_types": dict(
                Counter(row["route_type"] for row in routes)
            ),
            "calendar": inspect_calendars(archive, trips),
            "schedule": inspect_stop_times(stop_times),
        }

        return profile, {
            "route_ids": route_ids,
            "trip_ids": trip_ids,
            "stop_ids": stop_ids,
        }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--snapshot", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()

    manifest = json.loads(
        (args.snapshot / "acquisition-manifest.json").read_text(
            encoding="utf-8-sig"
        )
    )

    results = []
    namespaces = {}

    for record in manifest:

        feed_id = record["FeedId"]

        result = {
            "feed_id": feed_id,
            "requested_url": record["RequestedUrl"],
            "acquisition_status": record["Status"],
            "acquisition_error": record["Error"],
            "sha256": record["Sha256"],
        }

        if record["Status"] != "ACQUIRED_SCREENED":
            result["inspection_status"] = "NOT_INSPECTED"

            results.append(result)
            continue

        path = args.snapshot / record["FileName"]

        try:

            if digest_file(path).lower() != record["Sha256"].lower():
                raise ValueError("SHA-256 mismatch")

            if path.stat().st_size != record["Bytes"]:
                raise ValueError("Archive size mismatch")

            profile, identifiers = inspect_feed(path)

            result.update(profile)
            result["inspection_status"] = "PROFILED"
            namespaces[feed_id] = identifiers

        except Exception as error:

            result["inspection_status"] = "PROFILE_FAILED"
            result["inspection_error"] = (
                f"{type(error).__name__}: {error}"
            )

        results.append(result)

    overlaps = []

    feed_ids = sorted(namespaces)

    for index, first in enumerate(feed_ids):
        for second in feed_ids[index + 1:]:

            overlaps.append({
                "first_feed": first,
                "second_feed": second,
                "shared_route_id_strings": len(
                    namespaces[first]["route_ids"]
                    & namespaces[second]["route_ids"]
                ),
                "shared_trip_id_strings": len(
                    namespaces[first]["trip_ids"]
                    & namespaces[second]["trip_ids"]
                ),
                "shared_stop_id_strings": len(
                    namespaces[first]["stop_ids"]
                    & namespaces[second]["stop_ids"]
                ),
            })

    report = {
        "inspection_revision": 2,
        "purpose": "Preliminary source profiling, not full GTFS validation",
        "feed_count": len(results),
        "profiled_feed_count": sum(
            result["inspection_status"] == "PROFILED"
            for result in results
        ),
        "date_probes_are_not_selected_experiment_dates": True,
        "feeds": results,
        "cross_feed_identifier_overlaps": overlaps,
        "limitations": [
            "Active trip definitions are not necessarily vehicle departures.",
            "Calendar extents do not guarantee service on every date.",
            "Missing times may be permitted by source semantics.",
            "Empty stop identifiers may require flexible-service interpretation.",
            "Identifier overlap does not establish entity equivalence.",
            "Successful profiling is not evidence of network completeness.",
            "A declared service is not necessarily active on any date.",
            "Intra-occurrence checks require both arrival and departure times.",
            "Inter-occurrence checks require unambiguous numeric sequence order.",
            "Only adjacent occurrences with known boundary times are compared.",
            "Incomplete chronology categories may overlap.",
            "Chronological consistency does not establish routing eligibility.",
        ],
    }

    rendered = json.dumps(
        report,
        indent=2,
        ensure_ascii=True,
        allow_nan=False,
    )

    with args.output.open("x", encoding="utf-8", newline="\n") as stream:
        stream.write(rendered + "\n")

    print(rendered)


if __name__ == "__main__":
    main()
