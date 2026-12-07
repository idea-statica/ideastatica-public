# Chapter 6.3 — which checks need no member length, and which do

> **Superseded in part, 2026-12-03.** The survey of which §6.3 checks need no length stands. The state of the code has moved on: the §6.3 formulas live in `Services/Formulas63_Mothballed/` (not `Services/Formulas/`), `NorsokCheckRunner.cs` no longer has the §6.3 comment or `EvaluateTubularMemberFormulas` and runs §6.4 only, and the CBFEM chapter is mothballed too (`Services/Cbfem_Mothballed/`). The `NorsokCheckRunner.cs:…` line references below are to the August revision.

*2026-08-27. Companion to `CHAPTER_63_FINDINGS.md`, which disconnected §6.3. That document's
reasoning is about Eq 6.27 specifically; this one asks which checks it applies to.*

Every quote below was read from `N-004u3-16016541.pdf` (Rev. 3, February 2013) with
`pdftotext -layout`. Where the extraction is unreliable, this document says so instead of
resolving it. The one such case — the exponents in Eq 6.23, which `pdftotext` cannot render — was
settled 2026-09-02 by reading the page itself; see the end.

## The finding: Eq 6.28 was disconnected for Eq 6.27's reasons

§6.3.8.2 contains **two** checks, and the norm separates them in one sentence. Eq 6.27 is the
beam-column check, and then, verbatim:

> **and at all cross sections along their length:**
>
> `N_Sd/N_cl,Rd + √(M²_y,Sd + M²_z,Sd)/M_Rd ≤ 1.0`   (6.28)
>
> `N_cl,Rd = f_cl·A/γ_M`   design axial **local** buckling resistance

Eq 6.28 contains no `k`, no `l`, no `C_m` and no `N_E`. Its axial resistance is *local* buckling:
`f_cl` comes from Eq 6.6–6.8, which take only `f_y` and `f_cle`, and `f_cle = 2·C_e·E·t/D` — section
and material, nothing else. **Eq 6.28 is evaluable from a connection model alone.**

`CHAPTER_63_FINDINGS.md` treats §6.3.8.2 as one item ("two inputs that **Eq 6.27** needs cannot be
expressed by the app at all") and its three findings are all about Eq 6.27 — `N_Ez = N_Ey`, `C_m`
case (b), and the (b)/(c) exclusivity. None of them touch Eq 6.28, and the document never names it
as separable. It went dark with its neighbour.

The same holds for Eq 6.44 and Eq 6.51 in §6.3.9 — the section-level twins of 6.28 — but those need
an external pressure `p_Sd`, which a connection model does not carry, so they stay out regardless.

## Evaluable from a connection model alone

Cross-section, material, joint forces, γ_M. No length, no end moments.

| check | equation | why it is length-free |
|---|---|---|
| §6.3.1 applicability | — | `t ≥ 6 mm`, `D/t < 120` — geometry |
| Axial tension | 6.1 | `N_t,Rd = A·f_y/γ_M`, with "γ_M = 1.15" stated inline |
| Bending | 6.9–6.12 | `M_Rd = f_m·W/γ_M`; `f_m` branches only on `f_y·D/(E·t)` |
| Beam shear | 6.13 | `V_Rd = A·f_y/(2√3·γ_M)` |
| Torsional shear | 6.14 | `M_T,Rd = 2·I_p·f_y/(D·√3·γ_M)` |
| Tension + bending | 6.26 | the norm's own words: "at all cross sections along their length" |
| **Compression + bending, cross-section** | **6.28** | **the finding above** — but an upper bound on a compression member, see below |
| Shear + bending | 6.31–6.32 | ratios of 6.9 and 6.13 — but see the ±20° proviso below |
| Shear + bending + torsion | 6.33 | `f_m,Red = f_m·√(1 − 3(τ_T,Sd/f_d)²)`, all section-level |

For a member in **tension** this set is complete: every §6.3 limit state that applies to it is
checked, except the pressure clauses. A member that passes has passed.

For a member in **compression** it is NOT complete, and the difference matters — the two checks left
out (6.2 and 6.27) are the buckling ones, and what remains (6.28) is an upper bound rather than a
conservative stand-in. See "Pure compression" below before deciding how to report it.

### Pure compression has no length-free check of its own — and Eq 6.28 is NOT a substitute

§6.3 contains exactly one axial-compression check, Eq 6.2 `N_Sd ≤ A·f_c/γ_M`, and `f_c` runs through
the slenderness:

> `f_c = [1.0 − 0.28·λ²]·f_cl` for `λ ≤ 1.34`, `f_c = (0.9/λ²)·f_cl` for `λ > 1.34`   (6.3, 6.4)
> `λ = √(f_cl/f_E) = (kl/i)·√(f_cl/(π²E))`   (6.5)

So there is no "compression without stability" clause. The norm does not contemplate one — a
compression member without a buckling length is not a case it recognises.

**Eq 6.28 covers the same force, but only as an upper bound.** With `M = 0` it reduces to
`N_Sd ≤ A·f_cl/γ_M`, which is exactly Eq 6.2 evaluated at `λ = 0`. That is *local* buckling alone.

The size of the gap is a function of **SLENDERNESS λ, never of length**:

| λ | `f_c/f_cl` — how much Eq 6.28 over-states the compression capacity |
|---|---|
| 0 | 1.000 |
| 0.30 | 0.975 |
| 0.59 | 0.902 |
| 1.00 | 0.720 |
| 1.34 | 0.497 (the branch limit; above it `f_c = 0.9·f_cl/λ²`) |

**Do not turn this into a rule about metres.** `λ = (kl/i)·√(f_cl/(π²E))`, so the length that
reaches a given λ scales with the radius of gyration — a smaller section reaches the same slenderness
at a far shorter length. Measured for S355 at `k = 1.0`:

| section | `i` [mm] | length at −2.5 % | length at −10 % |
|---|---|---|---|
| CHS 500×20 | 169.9 | 3.88 m | 7.76 m |
| CHS 273×12.5 | 92.2 | 2.11 m | 4.21 m |
| CHS 219.1×10 | 74.0 | 1.69 m | 3.38 m |
| CHS 141.3×6.5 | 47.7 | 1.09 m | 2.18 m |
| CHS 102×8.3 | 33.3 | 0.76 m | 1.52 m |
| CHS 76×3.5 | 25.7 | 0.59 m | 1.17 m |
| CHS 42×2.5 | 14.0 | 0.32 m | 0.64 m |
| CHS 30×3 | 9.6 | 0.22 m | 0.44 m |

The same 10 % over-statement arrives at 7.8 m on the largest of these and at **0.44 m** on the
smallest — a factor of eighteen. The bottom five rows are the sections in `gate_coverage.ideaCon`, i.e. a real
joint, so this is not a corner case: on a slender brace the gap opens within the length of the brace
itself.

**This is the one place in the length-free subset where leaving a check out is UNCONSERVATIVE.**
The other eight are complete checks — a member that passes them has passed that limit state. Eq 6.28
on a compression member is a ceiling: it can report 60 % where Eq 6.2 would report 83 % at λ = 1.0,
and the reader has no way to see the difference because no length was ever entered.

Consequences for how the subset would have to be reported, if it is ever built:

- Eq 6.28 must not be labelled or read as "the compression check". It is the cross-section check.
- A member in compression should carry an explicit note that the buckling check (6.2) was NOT
  performed, in the same place the result appears — not only in documentation. The precedent is
  already in this app: a brace with no result shows an em dash rather than 0.0 %, because a number
  that looks like a result and is not is worse than an admitted gap.
- **The note cannot be qualified by a length**, e.g. "negligible for short members": there is no
  length at which it is safe across sections, and the app knows the section but not the length, so
  it can state neither λ nor the size of the gap. The honest statement is that the buckling check
  was not performed, with no estimate of what it would have cost.

### The ±20° proviso on 6.31/6.33, which the app does not check

The norm gates both:

> provided that the direction of the shear force and the moment vectors are orthogonal within ± 20°

`NorsokCheckRunner.cs` builds a resultant `V` from `(Vy, Vz)` and a resultant `M` from `(My, Mz)`
independently, so the condition is neither checked nor guaranteed. It IS checkable from the joint
forces — the angle between the two vectors — and doing so turns an unstated assumption into a
stated one.

## Correctly excluded, and what each would need

| check | equation | what it would take |
|---|---|---|
| Axial compression | 6.2–6.8 | one unbraced length `l` per member (and per side of a through member); `k` can default to 1.0 |
| Compression + bending, stability | 6.27, 6.29, 6.30 | the same `l`, plus `k_y` and `k_z` **separately** |
| Hoop buckling | 6.15–6.20 | an external pressure `p_Sd`, plus a DIFFERENT length: "length of tubular between stiffening rings, diaphragms, or end connections" |
| Ring stiffener | 6.21 | out of scope — it sizes a detail, it is not a member utilisation |
| Tension/compression + bending + pressure | 6.34–6.51 | `p_Sd` and a Method A/B declaration; gated on Eq 6.15 first |

## C_m has a conservative default in the norm; kl does not

This matters because it shrinks the re-enabling checklist, even though it does not by itself
re-enable anything.

**`C_m = 1.0` is a valid conservative bound for every row of Table 6-2.** The norm says what the
factor is for:

> The use of the moment reduction factor (Cm) in the combined interaction equations, such as
> Equation (6.27), is to obtain an equivalent moment that is **less conservative**.

So omitting the reduction is safe. And the norm prescribes 1.0 itself for the one case Table 6-2
declines to cover:

> For a cantilever tubular member, Cm=1.0.

Every tabulated value is ≤ 1.0: case (a) is 0.85; case (c) is "1.0 − 0.4·N_Sd/N_E, **or 0.85,
whichever is less**"; case (b) is `0.6 − 0.4·M1,Sd/M2,Sd` where the ratio is "smaller to larger
moments" and "negative when bent in single curvature", so it cannot fall below −1 and `C_m` cannot
exceed 1.0.

**Cost**: `C_m` multiplies the moment term of Eq 6.27 linearly, so against case (a) the moment term
grows by `1/0.85 = 1.176`. On the BENCHMARK.md DIAGONAL 1 example that is 76.6 % → 86.6 %, about ten
utilisation points — bounded, and in the safe direction.

**`kl` has no such default.** `N_E = π²EA/(kl/i)²`, so as `kl` grows `N_E → 0`, `1 − N_Sd/N_Ey` goes
negative and the amplifier changes sign. A conservative default would have to be infinite. The norm
offers only Table 6-2's tabulated `k` (0.7 / 0.8 / 1.0, keyed to structural element types a
connection model does not know) and "in lieu of such a rational analysis, values of effective length
factors, k, and moment reduction factors, Cm, may be taken from Table 6-2" — which relieves the
designer of computing `k`, never of knowing `l`.

**What this changes:** `l` is the single irreducible input. With `k = 1.0` and `C_m = 1.0` both taken
from the norm, re-enabling Eq 6.27 needs one number per member (two for a through member) rather
than the seven-per-member grid `CHAPTER_63_FINDINGS.md` costs it at.

## Where CHAPTER_63_FINDINGS.md is overstated

- **It treats §6.3.8.2 as one check.** The substantive item — see the top of this document.
- **"`C_m ≤ 1.0` is a real bound, though the norm never says so."** The norm does say so, for
  cantilevers, and the same paragraph of that document then quotes it. Comm. 6.3.8.2's "less
  conservative" sentence settles the factor's character.
- **The re-enabling cost is over-stated.** Its "175 values per connection" table assumes `M1` per
  plane per load effect; `C_m = 1.0` removes that column entirely.

## Resolved 2026-09-02: Eq 6.23 is implemented wrongly — three ways

The equation, read off the rendered page (p. 22) by a human and cross-checked against the text
layer:

> `λ̄_s = |σ_c,Sd|/f_cl · λ_c + (σ_p,Sd/f_h)² · λ_h`   (6.23)

`MaterialFactorCalc.cs:54-56` computes `√((σ_c,Sd/f_cl)²·ξ_c + (σ_p,Sd/f_h)²·ξ_h)`. Three
differences, and they are not variations on one mistake:

1. **The axial term is not squared** in the norm — it is first power, and inside an absolute value.
   The code squares it.
2. **The hoop term IS squared**, and the code has that right.
3. **There is no square root** over the sum. The code takes one.

So the code evaluates `√(a² + b²)` where the norm asks for `a + b²`.

**The direction of the error is unconservative.** For the `a < 1` that a working section produces,
`√(a² + b²) < a + b²`, so `λ̄_s` comes out too small, γ_M from Eq 6.22b too low, and the resistance
too high.

`λ_c`/`λ_h` in the norm's typesetting are the quantities Eq 6.24 defines as `f_y/f_cle` and
`f_y/f_he` — the same two the code calls `ξ_c`/`ξ_h`. Only the symbol differs; nothing is missing.

**Where the square root probably came from:** Eq 6.25, three lines below on the same page, defines
`σ_c,Sd = N_Sd/A + √(M²_y,Sd + M²_z,Sd)/W`. There a square root belongs. Carrying it up into 6.23
is the kind of error that survives review because the neighbouring equation justifies it.

**Nothing has been fixed.** The branch lives in `Services/Formulas63_Mothballed/`, all of §6.3 is
disconnected, and it runs only for class 4 sections (`f_y/f_cle > 0.170`) — below that γ_M = 1.15
and the branch never executes. The BENCHMARK.md case (CHS 500×20, `f_y/f_cle = 0.070`) is in that
safe range. **Re-enabling the variable-γ_M branch means fixing all three points above first**, and
`BENCHMARK.md` has no hand calculation of Eq 6.23 to check the fix against — one has to be made.

## The state of the code, if this subset is ever wanted

Nothing here has been implemented — this document is a survey. What a decision would be starting
from, measured 2026-08-27:

- **§6.3 is disconnected, not removed.** `NorsokCheckRunner.cs:235-240` is a comment where the call
  to `EvaluateTubularMemberFormulas` used to be; that method and everything under
  `Services/Formulas/` still compiles.
- **Eq 6.28 already has its own entry point.** `CompressionBendingCheck.EvaluateCrossSection` takes
  `(N_Sd, N_cl_Rd, M_y_Sd, M_z_Sd, M_Rd)` — no length, no `C_m`, no `N_E` — and returns its own
  result row tagged `6.3.8.2` / `6.28`.
- So the length-free subset is a question of which calls to make and how to report them, not of
  writing formulas. The two things that would still need work: separating the length-free checks
  from the length-dependent ones inside `EvaluateTubularMemberFormulas` (today it is one block), and
  the ±20° proviso on 6.31/6.33, which nothing checks.
- **Hydrostatic pressure is out of scope** by the same reasoning that keeps the length out: `p_Sd`
  would have to be typed, and §6.3.6.1 also needs a second length (between stiffening rings), which
  is a different quantity from the buckling `kl`.

## What was verified, and how

- **Read in the norm** (`pdftotext -layout`): every equation number and threshold in the tables
  above; the "and at all cross sections along their length" sentence separating 6.28 from 6.27;
  `N_cl,Rd = f_cl·A/γ_M` and its "local buckling" description; the `f_cl` chain 6.6–6.8 and
  `f_cle = 2·C_e·E·t/D`; Eq 6.29/6.30 as `π²EA/(kl/i)²` and "k … relate to buckling in the y and z
  directions"; the ±20° proviso; Table 6-2's four notes and its three C_m cases; Comm. 6.3.8.2's
  cantilever and "less conservative" sentences.
- **Not re-verified**: BENCHMARK.md's six hand calculations. They were used only to see which
  equations are already trusted — and to note that Eq 6.14 and the torsion path are NOT among them
  (BENCHMARK.md says so itself).
- **Read off the rendered page** (the text layer cannot carry it): Eq 6.23's exponents. Settled
  2026-09-02 — the implementation is wrong three ways and unconservative; see above.
- The python reference (`n63.py`) is **not** a usable oracle for §6.3.8.3: it implements Eq 6.31 as
  `(M/M_Rd)/√(1.4 − V/V_Rd)`, with a square root the norm does not have. BENCHMARK.md records the
  same error in the source worksheet. The C# `ShearBendingCheck` is correct. Where the python IS
  useful: it takes `k_y` and `k_z` separately and uses `max(k_y, k_z)` for Eq 6.5, which matches the
  norm's "l = longer unbraced length in y or z direction" — independent confirmation of
  `CHAPTER_63_FINDINGS.md`'s first finding.
