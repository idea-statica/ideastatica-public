# Brief — the NORSOK §6.4 report

> **Purpose:** the exported PDF must stand on its own for a structural engineer who has never seen
> this tool and is not told how the document was produced.

That sentence is the acceptance criterion, and it is not decoration: it came out of two rounds of
review by an engineer who had the standard, the PDF and nothing else. Every requirement below
failed it at least once.

## Requirements

1. **No verdict without its caveat, in the row that is scanned.** A qualifier that reaches only the
   detail card sixty pages away has not been reported. Applies to geometry outside the §6.4.3.1
   validity ranges (`QUALIFIED`), and to every future caveat of the same shape.
2. **State WHICH, never just THAT.** A count ("2 conditions"), a bare dash, or "outside range" sends
   the reader hunting. Name the parameter and its value: `M1: θ = 20.0°, outside 30–90°`.
3. **One number, one unit.** `Total Checks: 55` added 30 checks to 25 unmet conditions. Counters are
   per unit, and a connection is counted in connections.
4. **A printed number must be traceable to the model.** The checks run on forces resolved into a
   plane; printing only the result made the whole document unverifiable against the IDEA StatiCa
   model. Both frames appear, side by side, at the state that governs each brace.
5. **Say what a printed quantity is FOR.** A number in a column of resistance inputs will be read as
   a resistance input. The angle between brace planes is a check on the joint (§6.4.2), not a
   projection parameter, and the document has to say so where it prints it (the column group is headed
   "checks (not inputs to the resistance)").
6. **Tool thresholds are declared as ours.** The 2° plane-fit tolerance, the >5 mm out-of-plane
   eccentricity and the 5° warning on the angle between brace planes are settings, not §6.4
   requirements, and they print beside real clause references. The ±15° at which brace planes stop
   counting as one plane is §6.4.2's own number and is printed as the clause's: above it the joint is
   Not assessed.
7. **The document does not overclaim.** Not "Compliance Report" for a report in which connections
   routinely go unassessed; not a bare "PASS" when a check ran on extrapolated formulas, and the headline names the
   checked clause ("NORSOK N-004 §6.4: PASS"), not the whole standard; not
   "excluded by §6.4" for actions the clause simply does not cover.
8. **Nothing in the report grows with the number of load effects.** A model may hold arbitrarily
   many. Declare the set in counts; keep the per-brace rows, which are one per brace whatever the
   count.
9. **The report is an insert as well as a document.** It gets bound into someone else's calculation
   package. It therefore prints NO page numbers of its own — see *Compromises*, where the attempt is
   recorded — and the reader numbers the document it lands in.
10. **A gate must be invariant to how the model expresses a thing.** Moving the chord by −e is the
    same joint as moving every brace by +e, and a joint displaced as a rigid body is not displaced
    at all as far as §6.4 is concerned. The evaluation plane therefore sits on the chord axis, not
    on the work point, and a gate measures BETWEEN members rather than from the origin.
11. **Every claim about the output is measured before it is written.** Three statements in our
    round-1 reply were wrong; `reference/verification_scripts/verify_report.py` exists so that
    cannot recur.
12. **A printed substitution evaluates to its printed result.** Every factor that entered the
    result appears in the substitution, and no input is displayed at a precision that breaks the
    arithmetic. This is one rule and it covers five defects that shipped together: the eq (6.57)
    terms summing to something other than the utilisation beside them (21 of 40 checks, the error
    running both ways), `Q_f,K` applied without appearing, `Q_g` as a bare value, the chord
    thickness printed as `7` where the result used 6.5 (80 substitutions), and the out-of-range
    brace mixing one pass's prefactor with the other's result. A reader adding up three printed
    numbers is the first check anyone makes, and it is the one the document failed. "At its printed
    precision" is tested: every substitution recomputes to within one unit of its result's last
    digit (`PrintedSubstitutionTests`), which needs β, γ, sin θ and the Q factors to seven
    significant figures, the N_Rd substitution as f_y·T²/(γ_M·sin θ) in full like M_Rd, and the
    three eq (6.57) addends two decimals finer than the total.
13. **The document does not attribute to the standard anything the standard does not say.** Not a
    `γ_M3` row Table 6-1 has no such factor for, not a tightened quotation inside quote marks, not
    a strict inequality where the clause writes `≥`. A tool threshold is labelled as one wherever
    it prints, even where the number has a basis in a figure.
14. **The document does not contradict itself.** A column header names what the column holds; a
    chapter that says shear and torsion "are listed with each brace's forces" lists them; a
    caveat in the overview reaches the counters that summarise it.
15. **An assumption and a note are different things, and the document says which is which.** An
    assumption (⚠) is a caveat on the result and is counted in the "Assumptions" tile and shown on
    its card. A note (ⓘ) is information that changes no status and no count: it is listed under its
    own "Notes" heading after the assumption cards, with the clause named once. Today the only note
    is a K gap under 50 mm or over D (§6.4.1). In the app a joint with notes only gets a quiet list,
    never a coloured verdict box.
16. **Say what was averaged.** The chord derivation prints both chord loadings, says that Begin is
    sign-converted to the internal force, labels the mean row (End + Begin conv.)/2 so it follows from
    the rows above it (it is (End − Begin_stored)/2, divisor 2) and gives it as a substitution, and says that an end with no loading counts as zero. σ_my is printed with the sign
    the code uses (positive for compression, as §6.4 defines it).
17. **A failing row says why.** A chord that is overstressed (Q_f ≤ 0) carries the reason and the
    Q_f value in the card title, the derivation and the app's row; its utilisation is +∞ and prints
    "> 999 %", never a number the check did not compute.
18. **A classification share is traceable to the forces.** The K derivation lists every partner with
    its pair force f_ij, its gap g_ij and the fraction, and chapter 3 states the allocation: per
    chord side each brace force is used once, f_ij = K_bal·(|q_i|/ΣT)·(|q_j|/ΣC), the leftover goes
    to X across the chord against forces that act against each other, the rest is Y. Every brace's
    derivation page also opens with the whole joint's allocation in that load effect (all braces by
    chord face, K_bal per face, each X pool, net Y = net Σq) and then this brace's K, X and Y
    substitutions; its forces print to 1 N or finer in every force unit so that each line closes.

## Compromises

- **The report prints no page numbers.** Numbering was built (three modes in Page setup, the
  reviewer's own spec) and then removed, because it could not keep its promise: **an OFFSET page
  number cannot be produced in a page margin box on this engine.** Measured six ways in
  a probe test that has since been removed (the figures here are the only record) — a `counter-reset` in `@page` sets the
  exact value AND re-applies on every page (start-at-77 printed 77 on all 187 pages), `@page:first`
  gives 77,1,2, and a document counter works in the page CONTENT but reads 0 from a margin box,
  because page context sees only `page` and `pages`. A reader numbers the document this is bound
  into. Revisit only with a PDF post-processing pass, where an offset is a plain integer — the same
  pass `/Outlines` and the document properties need, so all three would land together.
  `NorsokHtmlReportGenerator.FooterCss` is left as that seam.
- **PDF `/Subject` and `/Author` are absent, and `/Creator` names the browser engine.** Verified by
  compiling: `CoreWebView2PrintSettings` has no such properties. Setting them needs a
  post-processing pass over the finished PDF — the same pass `/Outlines` needs — and both are
  deferred together.
- **KaTeX stays in the equations.** A copied formula comes out in drawing order, which is a real
  defect of the output. Measured cost of removing it: the equations are not static strings, several
  are generated with substituted numbers, so it means rewriting the substitution generators with
  real risk to typesetting that works. Revisit if a reader names a workflow it blocks.
- **The §6.4.3.1 out-of-range rule stays two-variant** (actual vs all-infringed-clamped) rather than
  taking the lesser over every subset of the infringed parameters. Measured on the python reference:
  on physically possible geometry the subset reading is lower in ~42 % of out-of-range cases, median
  3 %. Kept because the clause names one set of imposed limits, not a family — but the report must
  not imply the two printed passes are an envelope, because they are not.
  Pass b) is printed as its three resistances only, without a derivation: the card derives the
  governing pass, and chapter 3 states once which quantities the imposed limit replaces (β, γ, θ —
  so Q_u, Q_g, Q_β and sin θ follow — and g/D for K) and which stay measured (D, T, d, t) — our
  reading of "imposed limiting parameters". Each resistance is the lesser of the two passes.
- **K, Y and X are exact shares; the 10 % rule of §6.4.2 is not applied.** `KyxClassifier.DefaultGate`
  is 0, so a brace balanced to 92 % by same-side braces is 92 % K, not 100 %, and chapter 3 says so
  in one sentence: the proportional algorithm assigns the brace forces exactly and the 10 % rule is
  not applied. The report does not call the 10 % rule a simplification and does not call the exact
  shares conservative. Revisit only with a case where the printed shares mislead a reader who
  applies the 10 % rule by hand.
- **The K/Y/X allocation is the proportional algorithm of requirement 18.** It uses each force once
  and makes the Y shares add up to the chord's beam shear. A nearest-gap-first rule was the earlier
  reading and was dropped.
- **The mixed K/Y/X resistance is the arithmetic average of N_Rd** weighted by the shares (§6.4.3.2),
  with K split per gap. A harmonic average (each share against its own resistance) is more
  conservative, by up to 12.5 % for a 50/50 mixture where N_Rd,K = 2·N_Rd,Y. Kept because the clause
  averages N_Rd itself; chapter 3 states which was used.
- **A K gap over D stays K.** Comm. 6.4.2 says the K resistance "could revert" to a Y joint's and
  gives no threshold, so it is a note, not a rule: the check keeps K with Q_g and shows the note.
- **Node equilibrium is not printed.** The chord's Begin/End loads need not balance the braces in
  the model as loaded, and a residual on the page would read as a finding about the report rather
  than about the model. The §6.4 tab shows it; the engineer knows what they loaded.
- **Unit formatting is not centralised.** 240 × `kN·m` against 60 × `kNm` in the reviewed sample.
  One formatter is the fix and it is not built. (Note the counts came from one extractor: poppler
  and pypdf disagree here, because KaTeX puts a spacing strut inside the unit — a character count
  is a statement about the extractor unless it is settled at font level.)
- **The document is now reviewed internally, as its reader would read it.** The external
  correspondence is closed, so the internal review stands in for the reviewer's independence:
  independent every round with no history, self-opposition before reporting, "it all looks fine"
  not an available answer — and it is not to be softened to reduce noise. Two internal rounds found
  five faces of one fault the three external rounds had seen two of; each also produced one wrong
  conclusion, and both were caught by re-doing the arithmetic rather than by trusting the review.

## Assumptions

| Assumption | Invalidated when |
|---|---|
| One method chapter per connection, so a contents page has no hierarchy to map and is not printed | a second method (§6.3, CIDECT) produces rows — `ShouldRenderContents` then prints it, and §10.3's rules for it apply |
| §6.4 is the only chapter, so the overview is one row per connection | the same — the overview becomes a matrix; see *Decisions* below |
| The reader has the standard, or knows it | the audience widens to non-engineers; clause references would stop carrying their weight |
| The report is read on paper or as a PDF, in greyscale as often as in colour | never rely on colour alone; already a requirement, and the reason every status carries a word |
| A brace's own sub-plane frame is the right one for §6.4 (the basis is the hand-computed expectations in `BraceFrameTests`, not the python) | those expectations change, or the norm is read differently — then the identical CON12/CON13 force tables become a defect rather than a consequence |
| A page margin box can show only the `page`/`pages` counters, and a reset in `@page` re-applies per page — so no offset numbering (measured on WebView2 1.0.2903.40 = Chromium 131) | the pinned runtime changes, or the export leaves WebView2 — then re-measure before believing either way (the probe that measured it was removed; the figures are above) |
| The chord's eccentricity gives the evaluation plane its position, and `EccVec` is the way to read it (`Origin` is a distant axis point for a continuous chord) | the API changes how offsets or `origin` are expressed — the plane would then be placed from the wrong quantity and every out-of-plane verdict would shift |
| A continuous chord carries a Begin and an End loading, Begin being an action on the node, so the internal force is (End − Begin)/2; a missing end is stored as zeros (measured on 26.0.6 – 26.1.2) | the service stores one loading for a continuous member, or stops writing zeros for a missing end — then a one-sided chord would be averaged wrongly without any message |
| §6.4.2's ±15° is read as the angle between the brace planes, each plane through the chord axis and the brace axis | the clause is read as the angle of each brace to one common plane — then multiplanar joints the pairwise rule refuses would be assessed |
| D and t come from the cross-section geometry, f_y from the section's steel material; neither is parsed from a name nor defaulted, and the service is 26.1.0.5973 or a later 26.1.x | the geometry endpoint changes (single-precision outlines agree to ~2e-8 only), or a service older than 26.1.0.5973 is allowed, which lacks the geometry |

## Decisions recorded but NOT built

Round-3 §2 and §3.4–3.5, deliberately deferred: they describe structure that has nothing to display
while one method exists, so building it now means code no test can exercise on real output.

- **The overview becomes a matrix** — rows connections, columns methods, cells verdict plus
  utilisation. Readable to about four methods; beyond that transpose or split.
- **A cell needs three states, not two**: assessed / `N/A` the method does not cover this joint /
  `not run` the method was not enabled for this run. Today's single dash conflates them — the CON10
  problem in two dimensions.
- **A row where every method says `N/A` is the most important row and the least visible.** It needs
  a marker or a `covered by 0 of 3 methods` column, so the document states it rather than leaving
  the reader to notice a row of dashes.
- **Never aggregate a verdict across methods.** Different codes are not commensurable; collapsing
  `§6.4: N/A, §6.3: PASS 88 %, CIDECT: PASS 84 %` into "CON2: PASS" is `Total Checks: 55` again.
  Coverage may be stated; the verdict stays per method.
- **Verdicts and chapter numbers leave the contents** once it is printed at all: the overview says
  what the state is, the contents says where it is, and neither should answer the other's question.
  `CON1 / §6.4` is already a unique, stable key, whereas a `3.1` shifts whenever a connection is
  added.
- **A per-brace envelope** (min/max of each component across states) — optional, off by default.
- **The full state matrix leaves the PDF** as `<project>-load-effects.csv`. Second benefit: it is
  what `verify_report.py` needs in order to check that the governing state named in the report is
  the governing state in the data — a reconciliation that cannot be automated while the data never
  leaves the tool.
- **Left open deliberately:** if the matrix can carry a page reference inside each cell, it does both
  jobs and the contents is permanently redundant. Decide after the matrix exists, not before.

## Related

- Review correspondence is kept outside the repository — the round specs and the replies.
- Verification: `reference/verification_scripts/verify_report.py` — run it on an exported PDF before
  writing any claim about the output.
- The superseded python prototype: `reference/python_prototype/norsok/` — only the Table 6-3/6-4
  resistance formulas in `n64.py` still agree with the engine; `extract.py` is superseded (see
  `reference/README.md`). The C# is pinned by the hand-computed tests in `UT_NorsokChecker`, not by the python.
