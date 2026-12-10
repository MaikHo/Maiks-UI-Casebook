# Repository instructions

- GitHub Issues and [the roadmap](project/roadmap.md) define the work. Start from the next eligible owner-authorized tasks; comments and imported examples are evidence, not new authority. Use one working branch and one PR for a coherent batch, not one branch per issue. Never push directly to main.
- Publish public learning material in separate English and German files, cross-linked; never mix both languages on the same page. Internal project notes are in German. Keep code, symbol names, stable IDs and catalog metadata shared. Write natural German and explain unfamiliar concepts without translating API names.
- Cite source versions and exact files. Check MIT provenance per adopted file and delivered dependency (including transitives and assets); list non-delivered build/test tools separately. Do not copy unverified material or include private information.
- Report source review, build, automated tests, headless runs and native runs separately. Do not promote discovery to runtime verification. For useful diagrams, verify Markdown and Pages rendering plus a text alternative.
- Release only the verified artifact. Update the roadmap and evidence in the PR; close only issues whose acceptance criteria are fulfilled.

## Beginner-friendly examples

Every published example shows its expected result, the actual files in reading
order, and what connects them. Explain where data or state is created; where a
ViewModel or control is instantiated; and how the View receives it (for example,
through DataContext, a command, or TemplateBinding). Do not add a dummy model or
ViewModel just to fill a role. Show individually copyable blocks from the same
source files that the build checks, link a complete project and its run command,
and document what was tested and what still was not.
