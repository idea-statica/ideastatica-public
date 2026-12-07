# UT_NorsokChecker

Offline tests of the NorsokChecker app. None of them needs a running service or a licence.

## Three levels

| level | where | answers |
|---|---|---|
| Rules | the `*Tests.cs` files in this folder | does each rule (formulas, gates, K/Y/X classification, report) do what it says, on joints built in code |
| Reading real models | `Recorded/` | does the app read a real model right, and does the same joint entered another way check the same |
| Independent implementation | `Recorded/RecordedContractTests.cs` | does the app agree with a separate implementation of §6.4 on 25 joints |

**Reading real models.** Each test replays the responses a Connection REST API service gave for one
model (`TestData/recorded/<MODEL>/`; its `manifest.json` names the source file and the service
version) through the app's own reading code (`RecordedModel`). A request the recording does not
hold is answered 404 and listed in `RecordedApiServer.Misses`, which every test asserts empty.

- what is read: `RecordedModelFactsTests`, `RecordedPercentageLoadsTests`, `RecordedChordStressTests`;
- the same joint entered another way: `RecordedInputVariantsTests` (one joint entered in every way
  the model allows, `NorsokChecker/reference/verification_scripts/INPUT VARIANTS/`),
  `RecordedBeginEndTwinTests` (the K, X and TY models with their braces connected by the End),
  `RecordedGateCoverageTests` (a joint turned and moved in space);
- the verdict per input condition: `RecordedGateCoverageTests` over
  `NorsokChecker/reference/verification_scripts/GATE COVERAGE/gate_coverage.ideaCon`.
  `GateCoverageTests` checks the same gates on joints built in code.

**Independent implementation.** `TestData/contract/expected_results.json` holds, for every brace and
load case, what the other implementation gives. The expected values are never edited by hand; a
deliberate change of a rule needs a new verification of the affected cases, independent of this
app.

## Refreshing the recordings

`Recorded/record_api.py` records a model from a running service (its docstring has the usage). The
models that are derived rather than drawn are built by a script first, each asserting what it wrote
by reading it back:

- `Recorded/make_end_variant.py`: the `*_END` twins of the K, X and TY models;
- `Recorded/build_gate_coverage.py`: CON17 and CON19–CON21 of `gate_coverage.ideaCon`;
- `Recorded/build_input_variants.py`: `input_variants.ideaCon`, from CON1 of `gate_coverage.ideaCon`.
