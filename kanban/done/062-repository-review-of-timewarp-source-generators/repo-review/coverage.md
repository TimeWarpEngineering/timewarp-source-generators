# Coverage

One row per area. A `skipped` row marked "pending" has not been reached yet; its boundary unit replaces the row.
Statuses: `examined`, `sampled`, `skipped`, `unverified`.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| Project manifests, props, `.slnx`, `.editorconfig`, `BannedSymbols.txt`, release tables, global usings | `packaging` | examined | read in full; A and F built in two temporary variants |
| TWA0055 analyzer, shape, marker, fix, tests, docs | `basecall` | examined | all 13 files read in full; the test suite was not run |
| Consumer use of TWA0055 in sibling repositories | `basecall` | sampled | text search, then four repositories at the cited lines |
| TW0001, TW0007, TWA0038, path helpers, tests, C, docs | `filerules` | examined | all 27 files read in full; the test suite and the smoke console were not run |
| Consumer use of TW0001, TW0007 and TWA0038 in sibling repositories | `filerules` | sampled | text search, then the cited sections of three repositories |
| TWA0004, TWA0053, TWA0054, fix, tests, docs | `regions` | examined | all 12 files read in full; the fix was run on four snippets, the test suite was not run |
| Consumer use of TWA0004, TWA0053 and TWA0054 in sibling repositories | `regions` | sampled | line-based counts over 33 checkouts, then the cited files of four repositories |
| TWA0023, skip set, tests, docs | `typestem` | examined | all 9 files read in full; the analyzer was run on a probe and three sibling sources, the test suite was not run |
| Consumer use of TWA0023 in sibling repositories | `typestem` | sampled | text searches, then the cited lines and five attribute copies |
| HP spike | `typestem` | examined | all 14 files read in full; not built or rerun |
| Test harness (driver, failure tests, assertions, runner, manifest) | `packaging` | examined | read in full; the test suite was not run |
| PP spike, `spikes/overview.md` | `packaging` | examined | read in full; not built |
| Readme, glossary, release notes, documentation outside rule pages | `packaging` | examined | read in full and compared with the code last |
| `unlicense.md`, `assets/logo.png`, `skills/.gitkeep` | `packaging` | sampled | first lines, image header, empty file |
| Published beta.23 package and sibling manifests | `packaging` | sampled | nuspec, file list, nuget.org record, text searches |
| Dev CLI, DT, workflow, probe script | `delivery` | examined | all files read in full and compared with CI run records; dev CLI and tests not run |
| Git hooks, tool config, `nuget.config`, `.gitignore`, `.mailmap`, `.envrc`, editor task | `delivery` | examined | read in full; hooks not run |
| Avatar SVGs | `delivery` | sampled | header only |
| DevCli package, Amuru.Tools, sibling dev CLIs and workflows | `delivery` | sampled | the cited files, then text searches |
| Cross-boundary edges, merged findings, reviewer conflicts | synthesis | sampled | the cited lines in A, F and T, then eight sibling repositories and their task records; nothing was built or run |
| Recorded test, build and audit results | none | unverified | taken from tasks 060 and 061; nothing was rerun |
| `kanban/` | none | skipped | out of scope; intent evidence only |
| `artifacts/`, `bin/`, `obj/` | none | skipped | ignored build output, out of scope |

## Challenge round 1

Re-read the cited lines for the 43 open findings. No area status changed. Miss RR-x-02 is `readme.md`, already examined under `packaging`.

## Challenge round 2 and disposition

No area status changed. The four round 2 findings and RR-x-02 were re-read by gpt-6.3-astra. Disposition re-read the lines it lists; nothing was built or run.

## Recommendations

No area status changed. Missing boundaries: none; all six were reviewed. Coverage stays partial because the recorded test, build and
audit results were never rerun, and because areas marked `sampled` were read only in part. For the recommendations, four recent tasks in
timewarp-nuru and timewarp-ganda and one proposal in timewarp-architecture were read. Nothing was built or run.
