"""Synthetic verification of the exploratory GTFS inspector."""

import io
import unittest
from zipfile import ZipFile

from inspect_gtfs import (
    inspect_calendars,
    inspect_stop_times,
    key_diagnostics,
    parse_time,
)


def occurrence(sequence, stop, arrival, departure, trip="T1"):
    return {
        "trip_id": trip,
        "stop_id": stop,
        "stop_sequence": sequence,
        "arrival_time": arrival,
        "departure_time": departure,
    }


class ScheduledTimeTests(unittest.TestCase):

    def test_extended_time(self):
        self.assertEqual(parse_time("25:15:00"), 90900)

    def test_invalid_minutes(self):
        with self.assertRaises(ValueError):
            parse_time("24:60:00")

    def test_missing_time(self):
        self.assertIsNone(parse_time(""))


class StopTimeTests(unittest.TestCase):

    def test_midnight_crossing(self):
        rows = [
            occurrence("1", "A", "23:50:00", "23:50:00"),
            occurrence("2", "B", "24:10:00", "24:13:00"),
            occurrence("3", "C", "24:45:00", "24:45:00"),
        ]

        result = inspect_stop_times(rows)

        self.assertEqual(result["maximum_scheduled_seconds"], 89100)
        self.assertEqual(result["time_values_at_or_beyond_24_hours"], 4)
        self.assertEqual(result["departure_before_arrival"], 0)
        self.assertEqual(result["arrival_before_previous_departure"], 0)
        self.assertEqual(result["trips_with_incomplete_chronology_check"], 0)

    def test_repeated_stop_is_not_duplicate_sequence(self):
        rows = [
            occurrence("1", "A", "08:00:00", "08:00:00"),
            occurrence("2", "B", "08:10:00", "08:10:00"),
            occurrence("3", "A", "08:20:00", "08:20:00"),
        ]

        result = inspect_stop_times(rows)

        self.assertEqual(result["repeated_trip_stop_pairs"], 1)
        self.assertEqual(result["trips_with_repeated_stops"], 1)
        self.assertEqual(
            result["duplicate_trip_sequence_rows_beyond_first"],
            0,
        )

    def test_numeric_sequence_collision(self):
        rows = [
            occurrence("1", "A", "08:00:00", "08:00:00"),
            occurrence("01", "B", "08:10:00", "08:10:00"),
        ]

        raw = key_diagnostics(rows, ("trip_id", "stop_sequence"))
        result = inspect_stop_times(rows)

        self.assertEqual(raw["distinct_keys"], 2)
        self.assertEqual(
            result["duplicate_trip_sequence_rows_beyond_first"],
            1,
        )
        self.assertEqual(
            result[
                "trips_excluded_from_chronology_check_for_duplicate_sequences"
            ],
            1,
        )
        self.assertEqual(result["trips_with_incomplete_chronology_check"], 1)

    def test_intra_occurrence_inversion_only(self):
        rows = [
            occurrence("1", "A", "08:05:00", "08:00:00"),
            occurrence("2", "B", "08:10:00", "08:10:00"),
        ]

        result = inspect_stop_times(rows)

        self.assertEqual(result["departure_before_arrival"], 1)
        self.assertEqual(result["arrival_before_previous_departure"], 0)

    def test_inter_occurrence_inversion_only(self):
        rows = [
            occurrence("1", "A", "08:00:00", "08:15:00"),
            occurrence("2", "B", "08:10:00", "08:20:00"),
        ]

        result = inspect_stop_times(rows)

        self.assertEqual(result["departure_before_arrival"], 0)
        self.assertEqual(result["arrival_before_previous_departure"], 1)

    def test_invalid_sequence_excludes_inter_occurrence_check(self):
        rows = [
            occurrence("1", "A", "08:20:00", "08:20:00"),
            occurrence("invalid", "B", "08:10:00", "08:10:00"),
            occurrence("3", "C", "08:00:00", "08:00:00"),
        ]

        result = inspect_stop_times(rows)

        self.assertEqual(result["invalid_stop_sequences"], 1)
        self.assertEqual(
            result[
                "trips_excluded_from_inter_occurrence_check_for_invalid_sequences"
            ],
            1,
        )
        self.assertEqual(result["trips_with_incomplete_chronology_check"], 1)
        self.assertEqual(result["arrival_before_previous_departure"], 0)

    def test_missing_times_leave_chronology_incomplete(self):
        rows = [
            occurrence("1", "A", "08:00:00", "08:00:00"),
            occurrence("2", "B", "", ""),
            occurrence("3", "C", "08:20:00", "08:20:00"),
        ]

        result = inspect_stop_times(rows)

        self.assertEqual(
            result["missing_time_values"],
            {"arrival_time": 1, "departure_time": 1},
        )
        self.assertEqual(result["trips_with_incomplete_time_values"], 1)
        self.assertEqual(result["trips_with_incomplete_chronology_check"], 1)

    def test_overlapping_incomplete_categories(self):
        rows = [
            occurrence("invalid", "A", "", ""),
        ]

        result = inspect_stop_times(rows)

        self.assertEqual(result["invalid_stop_sequences"], 1)
        self.assertEqual(result["trips_with_incomplete_time_values"], 1)
        self.assertEqual(result["trips_with_incomplete_chronology_check"], 1)

    def test_unsorted_input(self):
        rows = [
            occurrence("2", "B", "08:10:00", "08:10:00"),
            occurrence("1", "A", "08:00:00", "08:00:00"),
        ]

        result = inspect_stop_times(rows)

        self.assertEqual(result["arrival_before_previous_departure"], 0)
        self.assertEqual(result["trips_with_incomplete_chronology_check"], 0)


class CalendarTests(unittest.TestCase):

    def test_addition_removal_and_unknown_service(self):
        buffer = io.BytesIO()

        with ZipFile(buffer, "w") as archive:

            archive.writestr(
                "calendar.txt",
                "service_id,monday,tuesday,wednesday,thursday,"
                "friday,saturday,sunday,start_date,end_date\n"
                "REGULAR,1,1,1,1,1,1,1,20261201,20270131\n",
            )

            archive.writestr(
                "calendar_dates.txt",
                "service_id,date,exception_type\n"
                "REGULAR,20261228,2\n"
                "ADDED,20261228,1\n"
                "REMOVAL_ONLY,20261228,2\n",
            )

        trips = [
            {"service_id": "REGULAR"},
            {"service_id": "ADDED"},
            {"service_id": "ADDED"},
            {"service_id": "REMOVAL_ONLY"},
            {"service_id": "UNKNOWN"},
        ]

        buffer.seek(0)

        with ZipFile(buffer) as archive:
            result = inspect_calendars(archive, trips)

        self.assertEqual(result["trips_with_unknown_service"], 1)
        self.assertEqual(result["trips_with_removal_only_service"], 1)

        self.assertEqual(
            result["date_probes"]["2026-12-28"],
            {
                "active_service_ids": 1,
                "active_trip_definitions": 2,
            },
        )

        self.assertEqual(
            result["date_probes"]["2027-01-12"],
            {
                "active_service_ids": 1,
                "active_trip_definitions": 1,
            },
        )


if __name__ == "__main__":
    unittest.main()
