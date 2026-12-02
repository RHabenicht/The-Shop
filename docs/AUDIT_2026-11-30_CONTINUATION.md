# The Shop 0.2.18 — continuation audit (29 November 2026, US Central)

Baseline: SourceForge release archive `The Shop 0.2.18 source code.zip`, embedded Git revision `6918360036bba1825acf431d689abbed48ec7c67`. This is an unbuilt candidate patch, not a release. Version and original-author credits are unchanged.

## Source-confirmed defects and candidate corrections

| ID | Area | Defect and correction |
| --- | --- | --- |
| SHOP-001 | Editor data loss | User close, open and legacy import could discard unsaved work. Compare the current serialized editor state with the last saved or loaded snapshot; prompt Save/Discard/Cancel. A failed or cancelled save does not permit replacement. Invalid in-progress entries count as unsaved. This guards ordinary user actions, not forced process termination or OS shutdown. |
| SHOP-002 | Individual amplifiers | Duplicate detection used the same generic target for all amplifiers. Key by trimmed device name and instance, case-insensitively, so separate target devices are allowed. Existing same-device/instance duplicate rejection remains. |
| SHOP-003 | Legacy import | UI exception filter omitted ArgumentException and OverflowException from calculation/validation. Report those exceptions rather than letting them escape the event handler. |
| SHOP-004 | Retrofit cost presentation | Individual-only retrofit costs were omitted from the main desktop totals and combined HTML retrofit total rows. Show the existing calculated list and street totals even when there are no catalog retrofit selections. |
| SHOP-005 | Fin-drive Availability consistency | Installed retrofit quotes were passed Availability before the fin-drive +4 target modifier, while the displayed vehicle and preview used the final rating. Resolve the same rating before installed quotes. Preserve base acquisition days and existing source formulas. |

## Regression coverage added

Three new rules cases: amplifier target/instance identity, individual-only retrofit cost totals in HTML, fin-drive inherited Availability. Desktop smoke checks for untouched/reverted/invalid/edited/saved/reopened editor state and individual retrofit cost display. The exception-handling change and actual modal Save/Discard/Cancel paths still need interactive Windows verification. The source has not been independently compared with the Rigger 3 Revised book during this pass; these changes address implementation consistency, not new book interpretations.

## Verification required before publication

- `dotnet run --project tests/TheShop.Rules.Audit -c Release` (previous recorded 653 cases; candidate adds three, expected 656 if executed).
- On Windows, `dotnet run --project tests/TheShop.Desktop.Smoke -c Release`.
- Manually exercise close/open/import Save, Discard and Cancel; include invalid input, failed save, and a corrupt incoming file. Check that cancelled operations retain the editor state.
- Run the installer verification on a newly built package before replacing the published installer. Do not rename to The Shop 2.0 until release criteria are met.

No .NET SDK or Windows runtime was available in the audit environment. No tests were executed, no installer was produced, and no remote repository was changed. Git patch whitespace and clean application to the original archive are checked separately.

The Piranha launcher active-vs-cargo prerequisite distinction is deliberately unchanged. Further equipment compatibility and source coverage remain open.

## Follow-up validation (2 December 2026)

The candidate changes were applied to a clean checkout of revision `6918360`. The .NET 10.0.404 rules audit passed with 656 cases. A further Rigger 3 Revised p. 89 check found that active Piranha ammunition could be accepted without an installed Piranha launcher. A new rule rejects that case while permitting inactive ammunition carried as cargo. The audit now passes 657 cases. The Windows editor and installer checks remain subject to the 0.2.19 GitHub Actions run; interactive Save/Discard/Cancel paths remain to be verified on Windows.

An additional platform check on pp. 88 and 91 found that active ANDREWS and AIM-11R entries without a mount could bypass their installed-weapon restrictions. Installed ANDREWS now requires its mount (which is separately checked for turret size and nuclear power); active AIM-11R remains aircraft-only. Inactive ordnance may still be carried as cargo. The rules audit is 658 cases after this correction.
