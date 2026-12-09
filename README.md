# TimepickerUI.Blazor

A **native Blazor** time picker component — a C#/Razor port of
[timepicker-ui](https://github.com/pglejzer/timepicker-ui). Phase 1 delivers the
**analog clock** (12h/24h) with all 12 themes, no runtime JS dependency for the clock
logic (a tiny interop module handles only scroll-lock, ripple, pointer capture and
reduced-motion). Works in Blazor Server and WebAssembly.

<p align="center">
  <img src="docs/images/timepicker-12h.png" alt="12-hour analog clock picker, Basic theme" width="420" />
</p>

<p align="center"><b><a href="https://pamartinez.github.io/timepicker-ui/">Live demo →</a></b></p>

## Layout

```
blazor/
  src/TimepickerUI.Blazor/          ← the Razor Class Library (NuGet deliverable, net8.0)
    Components/TimePicker.razor(.cs) ← the <TimePicker /> component
    Clock/                          ← pure C# clock math (AngleMath, HourMath, MinuteMath, ClockEngine)
    Models/                         ← enums, labels, value + event payload records
    wwwroot/css/                    ← compiled timepicker-ui CSS themes (static web assets)
    wwwroot/timepicker-ui-blazor.js ← minimal interop module
  samples/TimepickerUI.Blazor.Sample/ ← Blazor WebAssembly examples site (net10.0), deployed to GitHub Pages
  scripts/sync-css.sh               ← re-copies compiled CSS from ../dist after an SCSS change
```

## Usage

1. Reference the CSS once (e.g. in `App.razor` / `index.html`):

   ```html
   <link rel="stylesheet" href="_content/TimepickerUI.Blazor/css/index.css" />
   ```

   (`index.css` bundles the core styles + all 12 themes. Alternatively load
   `css/main.css` plus a single `css/themes/theme-<name>.css`.)

2. Use the component:

   ```razor
   @using TimepickerUI.Blazor

   <TimePicker @bind-Value="_time"
               ClockType="TimePickerClockType.TwelveHour"
               Theme="TimePickerTheme.Dark"
               OnConfirm="OnConfirm" />

   @code {
       private string _time = "12:00 PM";
       private void OnConfirm(ConfirmEventData d) { /* ... */ }
   }
   ```

The component renders a read-only trigger `<input>`; clicking it opens the modal.

## Key parameters

| Parameter | Type | Default | Notes |
| --- | --- | --- | --- |
| `Value` / `ValueChanged` | `string` | – | Two-way bound time (`"HH:MM"` 24h or `"HH:MM AM/PM"` 12h) |
| `ClockType` | `TimePickerClockType` | `TwelveHour` | 12h or 24h (inner/outer ring) |
| `Theme` | `TimePickerTheme` | `Basic` | One of the 12 built-in themes (emitted as `data-theme`) |
| `Animation` | `bool` | `true` | Backdrop fade, clock scale-in, hand rotation |
| `Editable` | `bool` | `false` | Allow typing into the hour/minute inputs |
| `IncrementHours` / `IncrementMinutes` | `int` | `1` | Snap increments |
| `AutoSwitchToMinutes` | `bool` | `true` | Advance to minutes after picking the hour |
| `SmoothHourSnap` | `bool` | `true` | Hand follows the pointer, snaps on release |
| `Labels` | `TimePickerLabels` | English | All visible/AT strings |

Events: `OnOpen`, `OnConfirm`, `OnCancel`, `OnUpdate`, `OnSelectHour`, `OnSelectMinute`,
`OnSelectAm`, `OnSelectPm`, `OnError`. Public methods: `OpenAsync()`, `CloseAsync()`,
`GetValue()`.

## Build & run

```bash
# From repo root, generate the CSS the RCL ships (only needed once / after SCSS changes):
cd app && npm install && npm run build:rollup && cd ..
bash blazor/scripts/sync-css.sh

# Build + run the demo:
cd blazor
dotnet build TimepickerUI.Blazor.slnx
dotnet run --project samples/TimepickerUI.Blazor.Sample
```

## Not in Phase 1

Scroll-wheel / compact-wheel modes, the range / timezone / wheel plugins, mobile
landscape view, inline mode, and disabled-time — deferred to later phases.
