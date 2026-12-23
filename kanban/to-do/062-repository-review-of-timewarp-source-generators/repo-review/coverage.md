# Coverage

One row per area. A `skipped` row marked "pending" has not been reached yet; its boundary unit replaces the row.
Statuses: `examined`, `sampled`, `skipped`, `unverified`.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| Project manifests, props, `.slnx`, `Directory.Packages.props` | `packaging` | sampled | inventory read them for edges; rubric review pending |
| TWA0055 analyzer, shape, marker, fix, tests, docs | `basecall` | examined | all 13 files read in full; the test suite was not run |
| Consumer use of TWA0055 in sibling repositories | `basecall` | sampled | text search, then four repositories at the cited lines |
| TW0001, TW0007, TWA0038, path helpers, tests, C, docs | `filerules` | examined | all 27 files read in full; the test suite and the smoke console were not run |
| Consumer use of TW0001, TW0007 and TWA0038 in sibling repositories | `filerules` | sampled | text search, then the cited sections of three repositories |
| TWA0004, TWA0053, TWA0054, fix, tests, docs | `regions` | examined | all 12 files read in full; the fix was run on four snippets, the test suite was not run |
| Consumer use of TWA0004, TWA0053 and TWA0054 in sibling repositories | `regions` | sampled | line-based counts over 33 checkouts, then the cited files of four repositories |
| TWA0023, skip set, tests, docs | `typestem` | examined | all 9 files read in full; the analyzer was run on a probe and three sibling sources, the test suite was not run |
| Consumer use of TWA0023 in sibling repositories | `typestem` | sampled | text searches, then the cited lines and five attribute copies |
| HP spike | `typestem` | examined | all 14 files read in full; not built or rerun |
| Test harness (driver, runner, assertions) | `packaging` | skipped | pending; inventory read regions only |
| PP spike, `spikes/overview.md` | `packaging` | skipped | pending; inventory read the manifest and overview |
| Readme, glossary, releases, documentation outside rule pages | `packaging` | sampled | inventory compared the overview pages with the diagram; `documentation/releases.md` not read |
| Dev CLI, DT, workflow, probe script | `delivery` | sampled | inventory read three handlers, the workflow and the probe for ownership; rubric review pending |
| Git hooks, tool config, `nuget.config`, `.gitignore`, editor tasks, avatars | `delivery` | skipped | pending; inventory read two hooks and the tool config |
| Recorded test, build and audit results | none | unverified | taken from tasks 060 and 061; nothing was rerun |
| `kanban/` | none | skipped | out of scope; intent evidence only |
| `artifacts/`, `bin/`, `obj/` | none | skipped | ignored build output, out of scope |
