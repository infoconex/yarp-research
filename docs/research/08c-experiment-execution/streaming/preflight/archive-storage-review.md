# Archive integrity and filesystem capacity

Owner-local read-only inspection identified the three required functional-lane archives in the retained 8A.2 state volume's archives directory. All three complete SHA-512 strings supplied by the owner exactly match the [accepted input manifest](https://github.com/infoconex/yarp-research/blob/93d06245b93ca56cc6db8d7001a519b7eb83c7db/docs/research/08a-upstream-validation/experiments/labs/community/inputs.json). [Comparison evidence](archive-integrity.json). No independent assistant execution on the workstation; no signature verification beyond comparison to accepted pinned hashes.

| Archive | Listed size | Result |
|---|---:|---|
| SDK 10.0.100 | 228.0 M | SHA-512 match |
| SDK 12.0.100-alpha.1.26555.106 | 201.0 M | SHA-512 match |
| ASP.NET Core runtime 10.0.15 | 47.2 M | SHA-512 match |

Two additional historical unit-lane archives present but not needed here. All preserved. Use the existing named volume as an external read-only archive seed only; rehash before and after copy in capped preparation. No reuse of old workspaces, product DLLs, resolved graph, or success markers. No host filesystem writes or container launches in the reported commands.

Docker Desktop WSL distribution already running; two unrelated distributions stopped and not started. Initial guessed archive paths returned no output; the subsequent filesystem inspection identified the engine data mount, and read-only listing and SHA-512 commands succeeded. Docker data filesystem reported size 1006.9G, used 18.1G, available 937.5G, 2% used; physical backing drive 547.3G available of 931.4G. Units as reported by df -h. Both exceed the 40 GiB physical free-space requirement; physical backing remains the limiting layer. Root and loop-mounted read-only/system filesystems are not the Docker data disk. No resizing or pruning warranted.

Disposition: historical archive bytes matched at time of check, storage capacity passes at time of observation, central qualification-only reservation confirmed active at d08fa72c28c826be5caf189adf9b20f8271c86f6. Still need fresh host reserve, current engine idle check, independent preparation implementation and actual image/graph/lock/control/resource qualification. Previous idle baseline is not proof of current capacity or sustained reserve. No resource or scientific requirement changes. No preparation or scientific execution authorized by this evidence alone.
