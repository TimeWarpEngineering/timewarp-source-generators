# Delete finished spike code and the empty roadmap

## Description

Code of finished experiments and an empty roadmap are still in the repository. Keep the written results and delete the rest.

## Decisions

Steven decided on 2026-12-26:

- The code of an experiment is deleted once its question is answered. The written results stay, and name the commit that held the code.

## Checklist

- [ ] **RR-typestem-05:** The finished hot-path spike is code no build compiles, with a copy of a private analyzer method.
  - Where: all of HP except `findings.md` and `results-2026-12-15.md`; the copy is `spikes/analyzer-hot-paths/twa0023-measurements.cs:76-111`. Cited from `source/timewarp-source-generators/type-stem-identifier-analyzer.cs:62-66`, `source/timewarp-source-generators/file-name-rule-analyzer.cs:16`, `source/timewarp-source-generators/global-usings-rule-analyzer.cs:22`, `source/timewarp-source-generators/purpose-region-analyzer.cs:19` and `documentation/developer/reference/analyzers/file-name-rule-analyzer.md:103`.
  - Fix: delete the project and its `.cs` files. Keep both Markdown files, and add the commit that holds the code to `findings.md`. Reword the Design line to "re-measure before caching". The alternative is to add the project to the solution so that it compiles; that keeps the stale copy.
  - Note: Only the results are cited, never the code. Delete the code and project, keep both markdown files
- [ ] **RR-packaging-07:** Leftovers of the removed markdown generator and an empty roadmap.
  PP and the roadmap describe work the package does not do. `spikes/partial-properties-csharp13/findings.md:34-59` still says an
  XML documentation generator exists, and `documentation/developer/roadmap.md` holds only a heading.

  - **Delete:** PP, the roadmap, and its link at `documentation/developer/overview.md:28-29`.
  - **Optional:** `documentation/developer/conceptual/partial-properties-field-keyword.md`, which nothing links to and which
    says itself that the package does not use the feature, and `spikes/overview.md`, which is generic text.
  - **Keep in place:** `spikes/analyzer-hot-paths/findings.md` and its results file. Four Design regions and
    `documentation/developer/reference/analyzers/file-name-rule-analyzer.md:103` cite that folder. The boundary text wanted to move them; that is dropped.
  - **Correction of fact:** PP is outside the solution, but it can still be built by itself.

## Notes from the review

- Keep `findings.md` and `results-2026-12-15.md` where they are. Four Design regions and one page cite that folder.
- Optional in the same change: `partial-properties-field-keyword.md` and `spikes/overview.md`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T16 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

Short names from the review: HP is `spikes/analyzer-hot-paths/`, PP is `spikes/partial-properties-csharp13/`.
