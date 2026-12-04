# Fresh reservation preflight — engine unavailable

Reservation: 8C1-QUAL-20261204-02. Reviewed implementation: 01af8e7c72635326605b73d7744bf556cbb42002. Date: 2026-12-04 Pacific.

Owner-local read-only preflight stopped at `docker info` with `Docker read-only check failed: info`; named pipe `dockerDesktopLinuxEngine` was absent. No inventory returned. Owner then confirmed Docker was not running and reported starting it normally. Engine recovery is not yet verified. No preparation, build, container launch, qualification, or science attempted. No cleanup of experimental resources required; retained resources remain untouched.

Preflight remains incomplete; no reviewed receipt. The owner is addressing an ordinary startup prerequisite, not changing host configuration. Next check is a separate read-only engine availability observation, not an automatic workload retry. If unavailable or another blocking condition persists, stop and request central suspension; do not launch preparation. Central grant remains controlling. No resource or scientific criteria changed.
