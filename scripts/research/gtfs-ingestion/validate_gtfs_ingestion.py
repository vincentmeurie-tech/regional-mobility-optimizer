import csv
import hashlib
import io
import json
import re
import sys
import zipfile

from collections import Counter, defaultdict
from datetime import date
from pathlib import Path


def require(condition, message):
    if not condition:
        raise ValueError(message)


def parse_date(value):
    require(
        re.fullmatch(r"[0-9]{8}", value) is not None,
        f"Invalid GTFS date: {value!r}",
    )

    return date(
        int(value[:4]),
        int(value[4:6]),
        int(value[6:8]),
    )


def parse_time(value):
    require(
        re.fullmatch(r"[0-9]+:[0-9]{2}:[0-9]{2}", value) is not None,
        f"Invalid GTFS time: {value!r}",
    )

    hours, minutes, seconds = map(int, value.split(":"))

    require(
        minutes <= 59 and seconds <= 59,
        f"Invalid GTFS time components: {value!r}",
    )

    result = hours * 3600 + minutes * 60 + seconds

    require(
        result <= 9223372036854775807,
        f"GTFS time overflow: {value!r}",
    )

    return result


def parse_sequence(value):
    require(
        re.fullmatch(r"[0-9]+", value) is not None,
        f"Invalid sequence: {value!r}",
    )

    result = int(value)

    require(
        result <= 9223372036854775807,
        f"Sequence overflow: {value!r}",
    )

    return result


def parse_permission(value):
    return {
        "": "Allowed",
        "0": "Allowed",
        "1": "Prohibited",
        "2": "Unresolved",
        "3": "Unresolved",
    }[value]


def read_table(archive, name, required, optional=False):
    entries = [
        item for item in archive.infolist()
        if item.filename == name
    ]

    if not entries and optional:
        return []

    require(
        len(entries) == 1,
        f"Expected exactly one archive entry: {name}",
    )

    with archive.open(entries[0]) as raw:
        with io.TextIOWrapper(
            raw,
            encoding="utf-8-sig",
            newline="",
        ) as text:

            reader = csv.DictReader(text, strict=True)
            headers = reader.fieldnames

            require(headers is not None, f"Empty table: {name}")

            require(
                len(headers) == len(set(headers)),
                f"Duplicate headers: {name}",
            )

            require(
                all(header != "" for header in headers),
                f"Empty header: {name}",
            )

            require(
                set(required).issubset(headers),
                f"Required headers missing: {name}",
            )

            rows = list(reader)

    for index, row in enumerate(rows, start=2):
        require(
            None not in row and None not in row.values(),
            f"Invalid row width: {name}:{index}",
        )

    return rows


def unique_index(rows, column):
    indexed = {}

    for row in rows:
        key = row[column]

        require(
            bool(key.strip()),
            f"Blank required identifier: {column}",
        )

        require(
            key not in indexed,
            f"Duplicate {column}: {key!r}",
        )

        indexed[key] = row

    return indexed


def reconstruct_calendar(archive, service_date):
    weekdays = (
        "monday", "tuesday", "wednesday",
        "thursday", "friday", "saturday", "sunday",
    )

    calendar_rows = read_table(
        archive,
        "calendar.txt",
        ["service_id", *weekdays, "start_date", "end_date"],
        optional=True,
    )

    exception_rows = read_table(
        archive,
        "calendar_dates.txt",
        ["service_id", "date", "exception_type"],
        optional=True,
    )

    require(
        calendar_rows or exception_rows,
        "No service rules available.",
    )

    calendar = unique_index(calendar_rows, "service_id")

    defined = set(calendar)
    active = set()

    weekday_column = weekdays[service_date.weekday()]

    for service_id, row in calendar.items():
        start = parse_date(row["start_date"])
        end = parse_date(row["end_date"])

        require(start <= end, "Invalid calendar range.")

        require(
            all(row[day] in ("0", "1") for day in weekdays),
            "Invalid weekday flag.",
        )

        if start <= service_date <= end:
            if row[weekday_column] == "1":
                active.add(service_id)

    seen_exceptions = set()

    for row in exception_rows:
        service_id = row["service_id"]

        require(
            bool(service_id.strip()),
            "Blank exception service ID.",
        )

        exception_date = parse_date(row["date"])
        exception_type = row["exception_type"]

        require(
            exception_type in ("1", "2"),
            "Invalid calendar exception type.",
        )

        key = (service_id, exception_date)

        require(
            key not in seen_exceptions,
            f"Duplicate calendar exception: {key!r}",
        )

        seen_exceptions.add(key)

        if exception_type == "1":
            defined.add(service_id)

        if exception_date != service_date:
            continue

        if exception_type == "1":
            active.add(service_id)
        else:
            active.discard(service_id)

    return defined, active


def reconstruct(archive_path, feed_id, service_date):
    with zipfile.ZipFile(archive_path, "r") as archive:

        defined, active = reconstruct_calendar(
            archive,
            service_date,
        )

        routes = unique_index(
            read_table(
                archive,
                "routes.txt",
                ["route_id", "route_type"],
            ),
            "route_id",
        )

        stops = unique_index(
            read_table(archive, "stops.txt", ["stop_id"]),
            "stop_id",
        )

        definitions = unique_index(
            read_table(
                archive,
                "trips.txt",
                ["trip_id", "route_id", "service_id"],
            ),
            "trip_id",
        )

        rows = read_table(
            archive,
            "stop_times.txt",
            [
                "trip_id",
                "stop_id",
                "stop_sequence",
                "arrival_time",
                "departure_time",
            ],
        )

        for route in routes.values():
            require(
                route["route_type"] == "3",
                "Unsupported route type in pilot.",
            )

            for field in ("continuous_pickup", "continuous_drop_off"):
                require(
                    route.get(field, "") in ("", "1"),
                    f"Unsupported route field: {field}",
                )

        frequencies = read_table(
            archive,
            "frequencies.txt",
            ["trip_id", "start_time", "end_time", "headway_secs"],
            optional=True,
        )

        require(not frequencies, "Frequency services unsupported.")

    grouped = defaultdict(list)
    seen_sequences = set()

    for row in rows:
        trip_id = row["trip_id"]
        stop_id = row["stop_id"]

        require(
            trip_id in definitions,
            f"Unknown trip: {trip_id!r}",
        )

        require(
            stop_id in stops,
            f"Unknown stop: {stop_id!r}",
        )

        sequence = parse_sequence(row["stop_sequence"])
        key = (trip_id, sequence)

        require(
            key not in seen_sequences,
            f"Duplicate occurrence: {key!r}",
        )

        seen_sequences.add(key)

        for field in (
            "timepoint",
            "continuous_pickup",
            "continuous_drop_off",
        ):
            require(
                row.get(field, "") in ("", "1"),
                f"Unsupported occurrence field: {field}",
            )

        arrival = parse_time(row["arrival_time"])
        departure = parse_time(row["departure_time"])

        require(
            arrival <= departure,
            f"Invalid intra-occurrence chronology: {key!r}",
        )

        grouped[trip_id].append({
            "stopFeedId": feed_id,
            "stopId": stop_id,
            "sequence": sequence,
            "arrivalSeconds": arrival,
            "departureSeconds": departure,
            "boarding": parse_permission(
                row.get("pickup_type", "")
            ),
            "alighting": parse_permission(
                row.get("drop_off_type", "")
            ),
        })

    expected_trips = []

    for trip_id, definition in definitions.items():
        require(
            definition["route_id"] in routes,
            f"Unknown route for trip: {trip_id!r}",
        )

        require(
            definition["service_id"] in defined,
            f"Unknown service for trip: {trip_id!r}",
        )

        occurrences = sorted(
            grouped[trip_id],
            key=lambda row: row["sequence"],
        )

        require(
            len(occurrences) >= 2,
            f"Too few occurrences: {trip_id!r}",
        )

        for previous, current in zip(
            occurrences,
            occurrences[1:],
        ):
            require(
                previous["departureSeconds"]
                <= current["arrivalSeconds"],
                f"Invalid inter-occurrence chronology: {trip_id!r}",
            )

        if definition["service_id"] not in active:
            continue

        expected_trips.append({
            "feedId": feed_id,
            "tripId": trip_id,
            "serviceDate": service_date.isoformat(),
            "occurrences": occurrences,
        })

    expected = {
        "feedId": feed_id,
        "serviceDate": service_date.isoformat(),
        "activeServiceIds": sorted(active),
        "trips": expected_trips,
    }

    source_counts = {
        "routes": len(routes),
        "stops": len(stops),
        "trips": len(definitions),
        "occurrences": len(rows),
    }

    return expected, source_counts


def trip_index(trips):
    result = {}

    for trip in trips:
        key = (
            trip["feedId"],
            trip["tripId"],
            trip["serviceDate"],
        )

        require(
            key not in result,
            f"Duplicate normalized trip identity: {key!r}",
        )

        result[key] = trip

    return result


def compare(expected, actual):
    require(
        expected["feedId"] == actual["feedId"],
        "Feed ID mismatch.",
    )

    require(
        expected["serviceDate"] == actual["serviceDate"],
        "Service date mismatch.",
    )

    expected_services = set(expected["activeServiceIds"])
    actual_services = set(actual["activeServiceIds"])

    require(
        len(actual_services) == len(actual["activeServiceIds"]),
        "Duplicate active service ID in C# output.",
    )

    require(
        expected_services == actual_services,
        "Active service ID mismatch. "
        f"Missing: {sorted(expected_services - actual_services)!r}; "
        f"unexpected: {sorted(actual_services - expected_services)!r}",
    )

    expected_index = trip_index(expected["trips"])
    actual_index = trip_index(actual["trips"])

    require(
        expected_index.keys() == actual_index.keys(),
        "Active trip identity mismatch. "
        f"Missing: {list(expected_index.keys() - actual_index.keys())[:10]!r}; "
        f"unexpected: {list(actual_index.keys() - expected_index.keys())[:10]!r}",
    )

    for key, expected_trip in expected_index.items():
        actual_trip = actual_index[key]

        expected_rows = expected_trip["occurrences"]
        actual_rows = actual_trip["occurrences"]

        require(
            len(expected_rows) == len(actual_rows),
            f"Occurrence count mismatch for {key!r}",
        )

        for position, (expected_row, actual_row) in enumerate(
            zip(expected_rows, actual_rows),
        ):
            require(
                expected_row == actual_row,
                f"Occurrence divergence for {key!r}, index {position}: "
                f"expected={expected_row!r}; actual={actual_row!r}",
            )


def summarize(expected, source_counts):
    rows = [
        row
        for trip in expected["trips"]
        for row in trip["occurrences"]
    ]

    repeated_visit_trips = sum(
        len({row["stopId"] for row in trip["occurrences"]})
        < len(trip["occurrences"])
        for trip in expected["trips"]
    )

    return {
        "feedId": expected["feedId"],
        "serviceDate": expected["serviceDate"],
        "sourceCounts": source_counts,
        "activeServiceIds": len(expected["activeServiceIds"]),
        "activeTrips": len(expected["trips"]),
        "activeOccurrences": len(rows),
        "distinctActiveStopIds": len({
            row["stopId"] for row in rows
        }),
        "tripsWithRepeatedStops": repeated_visit_trips,
        "occurrencesAtOrAfter24Hours": sum(
            row["arrivalSeconds"] >= 86400
            or row["departureSeconds"] >= 86400
            for row in rows
        ),
        "boardingPermissions": dict(Counter(
            row["boarding"] for row in rows
        )),
        "alightingPermissions": dict(Counter(
            row["alighting"] for row in rows
        )),
        "minimumArrivalSeconds": min(
            (row["arrivalSeconds"] for row in rows),
            default=None,
        ),
        "maximumDepartureSeconds": max(
            (row["departureSeconds"] for row in rows),
            default=None,
        ),
        "divergences": 0,
    }


def write_json(path, value):
    with Path(path).open(
        "x",
        encoding="utf-8",
        newline="\n",
    ) as stream:
        json.dump(value, stream, ensure_ascii=False, indent=2)
        stream.write("\n")


def sha256(path):
    with Path(path).open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest().upper()


def main():
    (
        archive_path,
        feed_id,
        service_date_raw,
        actual_path,
        expected_path,
        summary_path,
        expected_routes,
        expected_stops,
        expected_trips,
        expected_occurrences,
        expected_active_trips,
    ) = sys.argv[1:]

    service_date = date.fromisoformat(service_date_raw)

    expected, source_counts = reconstruct(
        archive_path,
        feed_id,
        service_date,
    )

    required_counts = {
        "routes": int(expected_routes),
        "stops": int(expected_stops),
        "trips": int(expected_trips),
        "occurrences": int(expected_occurrences),
    }

    require(
        source_counts == required_counts,
        f"Source count divergence: {source_counts!r}",
    )

    require(
        len(expected["trips"]) == int(expected_active_trips),
        "Independent active trip count differs from Phase 2.",
    )

    write_json(expected_path, expected)

    with Path(actual_path).open(
        encoding="utf-8",
    ) as stream:
        actual = json.load(stream)

    compare(expected, actual)

    summary = summarize(expected, source_counts)

    summary["archiveSha256"] = sha256(archive_path)
    summary["actualSha256"] = sha256(actual_path)
    summary["expectedSha256"] = sha256(expected_path)

    write_json(summary_path, summary)

    print(json.dumps(summary, indent=2, ensure_ascii=True))
    print("PASS: Exact trip and occurrence concordance.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
