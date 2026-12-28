# Work notes

## Results

TimeWarp.SourceGenerators 1.0.0-beta.24 is in use in every repository of the live reposet, and what it replaces is deleted.

- The package update went out with the wave run `20261227T201055Z-924303`.
- The leftover edits went out as one repo change, `source-generators-beta24-cleanup`, on 2026-12-28. It merged in 13 repositories: amuru 209, architecture 712, ganda 958, jaribu 140, nuru 730, state 233, terminal 103, crunchit 074, taratibu 123, mediator 089, flexbox 201, dev-tools 074, dev-tools-app 006.
- **RR-typestem-02:** the internal copies of the opt-out attribute are gone. timewarp-architecture keeps its public attribute, because it ships it.
- **RR-basecall-02:** the `NavigationManager` and `TextWriter` exemptions are gone from the five configurations that listed them (architecture, crunchit, dev-tools-app, ganda, state).
- **RR-filerules-01:** no repository sets `excluded_files` any more.
- **RR-regions-01:** timewarp-terminal turns TWA0053 off for `source/` in its `.editorconfig`.
- **RR-x-01:** timewarp-flexbox and timewarp-nuru had no workaround for package files left. timewarp-state keeps the section for its isolated package cache, which also handles CS8669.

timewarp-jenzi is not in the live reposet and was not changed.

### How to validate

- In each repository, search for `type-stem-identifier-attribute.cs` and `excluded_files`: only timewarp-architecture still has the attribute.
- Master CI of the repositories is green after the merges.
