# Update to DevCli beta.31, and delete the local build command and trace code

## Description

DevCli beta.31 has a shared Release `build` command, and Nuru joins the caller's trace by itself. The local versions of both can go. The local `--clean` option builds the wrong configuration.

## Checklist

- [ ] **RR-delivery-03:** `dev build --clean` cleans Debug, then builds Release.
  - Where: `tools/dev-cli/endpoints/build-command.cs:17-18,62-73`, against `:78-79`.
  - Fix: DevCli beta.31 has a shared Release `build` command without a clean option (timewarp-nuru task 645). Use it and delete the local command. `dev clean` followed by `dev build` does the same job.
- [ ] **RR-delivery-05:** Trace-context code is copied into twelve repositories and writes a private .NET field.
  - Where: `tools/dev-cli/endpoints/incoming-trace-context.cs:47-53`.
  - Fix: Nuru joins the caller's trace by itself since 4.0.0-beta.31 (timewarp-nuru task 644). Update the package, then delete this file and the call to it in `dev.cs`.
- [ ] **RR-delivery-08:** Documentation drift: telemetry.md lists the wrong routes and repeats the entry point's Design region.
  - Where: `tools/dev-cli/telemetry.md:3-7`; `tools/dev-cli/dev.cs:12-15,28-35`.
  - Fix: say "every route" without listing them, drop the `dotnet test` sentence, and keep the variable table only in `telemetry.md`. Terminal's copy has the same list, so the text is better kept once, in Nuru's telemetry page.
  - Note: Drift: `telemetry.md` changes

## Notes from the review

- Include the shared source from the package's `build` folder, and delete `build-command.cs`. The `workflow` command creates
  `BuildCommand.Handler` itself; the shared one has the same constructor. The local `--quiet` option goes away. If someone needs it,
  keep the local command and delete only `--clean`.
- After deleting `incoming-trace-context.cs`, run `dev` once with `TRACEPARENT` set and check the parent of its span.
- Remaining work for other repositories: each of the eleven other copies of the trace code can go at that repository's next Nuru
  update.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T10 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
