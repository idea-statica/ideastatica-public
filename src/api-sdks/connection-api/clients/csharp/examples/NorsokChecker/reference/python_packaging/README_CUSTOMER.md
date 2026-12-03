# NORSOK Joint Calculator

> **Superseded.** This tool is a frozen stopgap built for IDEA StatiCa 26.0. Its results differ
> from the current NorsokChecker app in the chord load mean, the sign of σ_my, the common-plane
> check and the classification of X joints. Use the NorsokChecker app instead.

Checks steel tubular joints against **NORSOK N-004 Rev. 3, chapter 6.4** (simple tubular joints),
reading the joint geometry and load effects from an IDEA StatiCa Connection project.

Ships as a single `NorsokJointCalculator.exe`. Nothing to install.

## What you need

| | |
|---|---|
| **IDEA StatiCa 26.0 or newer** | The tool drives the IDEA StatiCa Connection REST API. Version 26.0 is the one it was verified against and is used in preference if you have several installed. Earlier versions (25.1 and below) do not provide the interface it needs and are refused with a message. |
| A licence covering the Connection REST API | Without an available seat the service starts but the calculation fails. |
| Microsoft Edge WebView2 runtime | Present on current Windows installations. It renders the tool's window. If the window stays blank, install the [WebView2 evergreen runtime](https://developer.microsoft.com/microsoft-edge/webview2/). |

## Running it

Double-click `NorsokJointCalculator.exe` and open an `.ideaCon` project. Allow a few seconds for
the window to appear.

The IDEA StatiCa service is handled for you:

- if one is already running, the tool uses it and leaves it running when you close the window;
- otherwise the tool starts its own on a free port and shuts it down on exit.

If IDEA StatiCa is installed somewhere unusual and the tool cannot find it, set the environment
variable `IDEA_CONNECTION_REST_EXE` to the full path of `IdeaStatiCa.ConnectionRestApi.exe`.

**One instance at a time.** Starting it again while it is running reports that it is already
running and exits — two copies would compete for the same IDEA StatiCa licence seat and write to
the same log file.

## Reading the result

Each brace is checked against chapter 6.4 per load effect, with the full derivation available for
every check — classification, resistances and the chord-action factor.

**"No check performed — this joint is outside the scope of NORSOK 6.4"** is a result, not a
failure. Chapter 6.4 applies to *simple tubular joints*, and the page lists the conditions that
are not met: a member that is not a circular hollow section, a brace off the joint plane,
overlapping brace feet, no through chord, a brace parallel to the chord.

The whole joint is withheld rather than the offending member alone, deliberately. The joint plane,
the chord stresses averaged across it and the K/Y/X force balance are properties of the joint as a
whole, so once any of those conditions fails, no individual brace can be assessed either — not
even one whose own geometry is sound.

Warnings do not stop the check. The validity ranges of 6.4.3.1 (β, γ, θ) are reported as warnings
because the standard's own rule there is to compute with the parameters clamped to the range and
keep the lower capacity.

## If something goes wrong

`norsok_app.log` records the normal flow as well as errors: which file was opened, which service
version, how many load effects, how many checks passed or were skipped and why.

It is written next to the `.exe`. If that folder is not writable — the exe is in `Program Files`,
on a read-only network drive, or still inside the ZIP it arrived in — the log goes to
`%LOCALAPPDATA%\NorsokJointCalculator\` instead, and the tool says so in a message box as it
starts. In the rare case that neither location can be written, it says that too and runs anyway,
just without a log. A missing log never stops the tool from starting.

| Message | Meaning |
|---|---|
| No usable IDEA StatiCa installation found | Nothing from 26.0 up was located. The message lists where it looked; use `IDEA_CONNECTION_REST_EXE` if your installation is elsewhere. |
| Service did not come up within 30 s | The service was found but failed to start — usually a licence or .NET runtime problem on its side. |
| This folder is not writable, so the log went to … | Informational. The tool works normally; only the log moved. |
| Could not create a log file | Informational. The tool works normally but writes no log, so there will be nothing to send if you hit a problem. |
| Blank window | The WebView2 runtime is missing (see above). |
| Opening a file fails | The project was saved by a newer version of IDEA StatiCa than the service being used. Open and re-save it in that version, or install it. |

## Disk space in your temp folder

Because the tool is a single self-contained exe, each launch unpacks itself into a `_MEI…` folder
in `%TEMP%` (about 50 MB) and removes it on exit; if the tool is killed instead of closed — Task
Manager, a power loss — that folder is left behind and can be deleted by hand at any time.
