# Recipe Management System: Part B Redevelopment

Target framework: .NET 10. Test framework: xUnit.

Repository: https://github.com/hejiatao6666-hash/recipe-management-part-b-week-2026

## Current Progress

This separate project starts from the completed Part A version at `part-a-final-en`. The previously completed Part B project remains a separate version. This repository records a new redevelopment from 7 December 2026, following the student's confirmation that the instructor allowed an extension. It does not claim that the new work took place earlier.

The first checkpoint implemented the LINQ title search. The second checkpoint adds LINQ ingredient search over the original ingredient strings. Both searches match partial text using `StringComparison.OrdinalIgnoreCase`, return each matching catalogue recipe once, and return all recipes for null, empty or whitespace-only queries. Results are returned as read-only lists. Ingredient matching uses `Any` so that several matching ingredients do not duplicate a recipe in the result.

The 56 Part A tests and 11 title-search cases are retained. The second checkpoint adds 12 ingredient-search cases covering case variations, partial matches, no match, ingredient-only matching, duplicate matches, original-string preservation, blank queries, an empty catalogue and catalogue additions/removals. All 79 current test cases pass. The protein report and the four saved-recipe methods retain their supplied placeholders. This is a development checkpoint, not a complete Part B submission.

## Four Development Checkpoints

| Checkpoint | Date | Work | Status |
| --- | --- | --- | --- |
| 1 | 2026-12-07 | Verify the Part A baseline; implement LINQ title search and tests. | Completed in the previous session |
| 2 | 2026-12-07 | Implement LINQ ingredient search and tests. | Completed |
| 3 | 2026-12-07 | Implement the highest-protein report and saved recipes; test missing data, counts, duplicate prevention and membership. | Planned |
| 4 | 2026-12-07 | Complete the integrated workflow, console verification and English Design.md; audit required cases, run final build/tests, verify a clean extraction, tag and push the final version, and package the ZIP with Git history. | Planned |

The original schedule was revised on 7 December to four main development checkpoints, including the previous session. Future rows are plans, not completed work. Each commit and push records work actually performed at that time. The inherited Part A and schedule-update commits remain in the history, so the total number of commits exceeds four. Late-submission acceptance is subject to the instructor's extension arrangements.

## Implementation Progress

### 5 November 2026: Recipe Catalogue

- Store recipes in a `Dictionary<int, Recipe>`.
- Validate null collection arguments, non-positive IDs, blank titles and duplicate IDs during construction.
- Add, find and remove recipes, with safe handling of invalid input and missing IDs.
- Create private fields for the five required collections and expose their counts.
- Pass 18 catalogue tests.

### 6 November 2026: Shopping List

- Append ingredients to a `List<string>` in their original order, preserving the original strings and duplicates.
- Return 0 for a missing recipe; recipes without ingredients leave the shopping list unchanged.
- Return a read-only view to protect the internal list from modification by callers.
- Clear the shopping list and update its count without changing the recipe's ingredients.
- Add 9 shopping list tests, bringing the passing total to 27.
- Fix a build error caused by extra blank lines before the solution file header.

### 7 November 2026: Cooking Plan and Removal History

- Store the cooking plan in a `LinkedList<int>` in insertion order, rejecting missing and duplicate recipe IDs.
- Remove a planned recipe by ID and push the ID onto a `Stack<int>` only when removal succeeds.
- Peek at the most recently removed ID without changing the history; restore by popping the ID and appending it to the end of the plan.
- Handle an empty stack safely. A deleted or already-planned recipe cannot be restored, but its history entry is still consumed.
- Return a read-only copy of the plan and prevent catalogue deletion of recipes currently in the plan.
- Add 15 linked-list, stack and interaction tests. Together with the supplied history example, 43 tests pass.

### 8 November 2026: Instruction Queue and Final Verification

- Load instructions into a `Queue<string>` in their original order. Peek leaves the queue unchanged; completion removes exactly one instruction from the front.
- Return `null` for empty queue operations. A valid new session replaces the previous instructions; an unsuccessful start leaves the current session unchanged.
- Add 12 queue and workflow tests. All 56 tests pass, including the supplied queue example.
- Test interactions across the catalogue, shopping list, cooking plan, removal history and instruction queue.
- Build all three projects with zero warnings and errors. Verify the console workflow using the supplied dataset of 670 recipes.

All Part A requirements and both Part B searches are implemented. The protein report and saved-recipe methods retain the supplied placeholders. `Design.md` remains the template until the design-writing stage.

## Development Checkpoints

| Date | Work completed |
| --- | --- |
| 2026-11-05 | Starter projects, Git setup, recipe catalogue and catalogue tests |
| 2026-11-06 | Shopping list and list tests |
| 2026-11-07 | Cooking plan, removal history, linked-list and stack tests |
| 2026-11-08 | Instruction queue, workflow tests, full verification and submission packaging |

Earlier commit messages are retained in their original language. The summaries above describe each checkpoint in English.

## Project Structure

- `RecipeManagement.Application`: the supplied console application; references Core.
- `RecipeManagement.Core`: the supplied models, loader and interface, together with the Part A implementation of `RecipeManager`.
- `RecipeManagement.Tests`: xUnit tests; references Core.
- `RecipeManagement.Tests/RecipeManagerPartBTests.cs`: tests for Part B methods completed in this redevelopment.
- `data/recipes.json`: the supplied recipe dataset.
- `Design.md`: the Part B design template.

## Build, Test and Run

Run these commands from the repository root:

```powershell
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

If the default Windows `dotnet` command cannot find an SDK installed in the user directory, use:

```powershell
& "$env:USERPROFILE\.dotnet\dotnet.exe" build
```

If a restricted local terminal reports access denied when the test host monitors its parent process, use the following temporary environment workaround. All tests still run:

```powershell
dotnet test -p:_MSTestEnableParentProcessQuery=false
```

Generated `bin`, `obj`, test results and temporary IDE files are excluded from Git.

## Development Version and Git History

The Part A baseline is identified by `part-a-final-en`. The first checkpoint retains its original `week-day-1` tag. The inherited November commits belong to Part A. To inspect the new redevelopment only, run:

```powershell
git log --oneline --date=iso-strict --format="%h %ad %s"
git log part-a-final-en..HEAD --oneline
git show week-day-1 --stat
```

Final submission packaging is planned for checkpoint 4. The final ZIP should include the hidden `.git` directory, source files, project files, tests, data, English documentation and repository links, excluding `bin` and `obj`. No final ZIP for this redevelopment has been produced yet.

## AI Acknowledgement

I used OpenAI Codex to help interpret requirements, implement the title and ingredient searches, write their tests and edit the English documentation. This statement records the assistance actually provided; future planned work has not yet been completed.

