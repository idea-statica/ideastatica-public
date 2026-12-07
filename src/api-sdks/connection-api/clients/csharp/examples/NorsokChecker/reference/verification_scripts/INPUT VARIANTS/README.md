# Input variants — `input_variants.ideaCon`

One joint entered in every way the model allows. BASE is CON1 of `../GATE COVERAGE/gate_coverage.ideaCon`
(a chord and five braces, each brace cut by the chord, 15 load effects in node equilibrium). Every
other connection is a copy of BASE with one thing entered differently; where the change turns a
member's local axes, its eccentricity and its loads are re-expressed, so the same global force and
moment act on the same stub. `UT_NorsokChecker/Recorded/build_input_variants.py` builds the file and
asserts that on reading it back; `RecordedInputVariantsTests` asserts that every variant checks
exactly as BASE does.

The last two columns are CBFEM in Connection 26.1.2.3799, every load effect calculated on its own,
compared with BASE: the largest difference in a plate's peak stress over 6 plates × 15 load
effects, and whether the drawn geometry is the same.

| connection | entered differently | the tool | CBFEM peak stress | geometry |
|---|---|---|---|---|
| DIRECTION_VECTOR | every member by direction vector instead of rotations | same | 0 | same |
| LCS | every member by `lcs`; three braces come out rolled 180° | same | 2.2 % | facets differ |
| BRACES_BY_END | every brace connected by the other end, axis reversed | same | 10.4 % | facets differ |
| CHORD_REVERSED | the chord's axis reversed; its Begin and End loads swap | same checks, M_ip and M_op with the opposite sign (below) | 8.7 % | facets differ |
| ROLL_90 | every member rolled 90° about its axis | same | 0.3 % | facets differ |
| ROLL_37 | every member rolled 37° | same | 13.7 % | facets differ |
| MIRROR_Y, MIRROR_Z | every section mirrored | same | 0 | same |
| BEARING_ON_CHORD | the chord is the bearing member instead of brace M1 | same | 21.1 % (M1) | same |
| LOADS_IN_PERCENTAGE | load settings: loads in percentage | same | 0 | same |
| EQUILIBRIUM_OFF | load settings: loads not in equilibrium | same | 0 | same |
| INACTIVE_EXTRA | one more load effect, switched off, three times LE9 | same | 0 | same |

**Where CBFEM differs.** A circular tube is drawn and meshed as facets, and the facets follow the
member's roll and direction, so the cut of a brace by the chord and the mesh around it change.
The median difference is 0.0–0.1 %; the peaks are single load effects in which a plate stays
below yield. Matching the roll removes it: see CON17 in `../GATE COVERAGE/README.md`.
BEARING_ON_CHORD has the same geometry and loads in exact equilibrium, yet M1, the bearing member
in BASE, differs by up to 21 %: the support at the bearing member's end restrains it. The tool
does not use the bearing member.

**CHORD_REVERSED.** The joint-plane normal is chord axis × first brace, so reversing the chord's
axis reverses the normal. Every check, utilisation and classification stays the same; the brace
moments M_ip and M_op are reported with the opposite sign and the two chord sides in the other
order.
