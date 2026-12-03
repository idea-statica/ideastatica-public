# Reference implementations (hand verification and the superseded python prototype)

The **C# WPF app (`NorsokChecker`) is the product**. Everything in this folder is reference
material it was ported from — kept for verification of the §6.4 resistance formulas, not for use.

| Folder | What it is |
|---|---|
| `python_prototype/` | The python NORSOK §6.4 pipeline (pywebview app): `norsok/n64.py` = the §6.4 resistance engine, `norsok/extract.py` = topology + K/Y/X force-balance classification. The C# `Services/Norsok64/Norsok64Engine.cs` still agrees with `n64.py` on the Table 6-3/6-4 resistance formulas. It is **no longer an oracle for the rest** — see *Where the C# differs* below — and nothing generates test data from it any more. |
| `verification_scripts/` | The standalone per-joint hand verification scripts (K, X, six T/Y load cases) — the hand-checked ground truth for the Table 6-3/6-4 formulas — plus the benchmark `.ideaCon` projects (`K_CONNECTION`, `X_CONNECTION`, `TY_CONNECTION`, `TY_CONNECTION_UNIT_TEST`) and the gate-coverage model `test_cs.ideaCon`. |

## Where the C# differs from the python on purpose

The python carries the readings below; the C# changed them after review, so a mismatch is not a
defect of the C#:

- **Chord load mean.** The python averages the two chord loadings as `(Begin + End)/2`. The C# negates
  Begin to the internal force first and takes `(End − Begin)/2`, divisor always 2 (an end with no
  loading counts as zero).
- **σ_my sign.** The C# prints and uses σ_my = M·side·R/I, positive for compression in the joint
  footprint, as N-004 defines it.
- **K/X/Y classification.** The python lets a K partner's force be used by several braces and counts an X
  partner's force regardless of its sense. The C# uses each brace force once, per chord side
  (proportional allocation), and X needs forces acting against each other.
- **Brace-plane angle.** The python measures each brace axis against one fitted plane. The C# measures the
  angle between the brace planes pairwise (gate 15°, warning above 5°).
- **Reading the model.** D/T come from the cross-section geometry and f_y from the section's steel
  material; nothing parses a section name or defaults f_y.

Rules of engagement:

- **Do not extend the python** — new functionality goes into the C# app. If a §6.4 resistance formula
  is in doubt, the order of truth is: NORSOK N-004 Rev.3 PDF → `verification_scripts/` →
  `python_prototype/norsok/n64.py` → the C# engine (which should match all three).
- The benchmark `.ideaCon` files are load-bearing: `UT_NorsokChecker/Recorded/record_api.py` records
  the Connection REST API v5 responses for them into `UT_NorsokChecker/TestData/recorded`, and
  `RecordedModelFactsTests` replays those through the real client. The suite itself needs no service.
