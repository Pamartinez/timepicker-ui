using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using TimepickerUI.Blazor.Clock;

namespace TimepickerUI.Blazor;

public partial class TimePicker : ComponentBase, IAsyncDisposable
{
    private const double FaceSize = 256;
    private const double Center = FaceSize / 2;
    private const double PointerRadius = FaceSize / 2;
    private const double OuterHalf = (FaceSize - 32) / 2;
    private const double OuterRadius = OuterHalf - 9;
    private const double InnerSize = 200;
    private const double InnerHalf = (InnerSize - 32) / 2;
    private const double InnerRadius = InnerHalf - 9;

    private static readonly string[] Hours12 = { "12", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11" };
    private static readonly string[] Hours24 = { "00", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23" };
    private static readonly string[] MinutesStep5 = { "00", "05", "10", "15", "20", "25", "30", "35", "40", "45", "50", "55" };

    [Inject] private IJSRuntime JS { get; set; } = default!;

    [Parameter] public string? Value { get; set; }
    [Parameter] public EventCallback<string> ValueChanged { get; set; }
    [Parameter] public TimePickerClockType ClockType { get; set; } = TimePickerClockType.TwelveHour;
    [Parameter] public TimePickerTheme Theme { get; set; } = TimePickerTheme.Basic;
    [Parameter] public bool Animation { get; set; } = true;
    [Parameter] public bool Editable { get; set; }
    [Parameter] public bool Disabled { get; set; }
    [Parameter] public int IncrementHours { get; set; } = 1;
    [Parameter] public int IncrementMinutes { get; set; } = 1;
    [Parameter] public bool AutoSwitchToMinutes { get; set; } = true;
    [Parameter] public bool SmoothHourSnap { get; set; } = true;
    [Parameter] public string? Placeholder { get; set; } = "Select time";
    [Parameter] public string? InputClass { get; set; }
    [Parameter] public TimePickerLabels Labels { get; set; } = new();

    [Parameter] public EventCallback<OpenEventData> OnOpen { get; set; }
    [Parameter] public EventCallback<ConfirmEventData> OnConfirm { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }
    [Parameter] public EventCallback<UpdateEventData> OnUpdate { get; set; }
    [Parameter] public EventCallback<SelectHourEventData> OnSelectHour { get; set; }
    [Parameter] public EventCallback<SelectMinuteEventData> OnSelectMinute { get; set; }
    [Parameter] public EventCallback OnSelectAm { get; set; }
    [Parameter] public EventCallback OnSelectPm { get; set; }
    [Parameter] public EventCallback<ErrorEventData> OnError { get; set; }

    private readonly string _instanceId = $"tp-ui-{Guid.NewGuid():N}";
    private IJSObjectReference? _module;
    private ElementReference _clockFaceRef;
    private ElementReference _wrapperRef;

    private bool _isMounted;
    private bool _isOpen;
    private bool _animOpacity;
    private bool _animShow;
    private bool _clockVisible;
    private bool _reducedMotion;

    private ClockMode _mode = ClockMode.Hours;
    private string _hour = "12";
    private string _minute = "00";
    private string _amPm = "AM";
    private double _handAngle;
    private bool _isInner;
    private bool _handAnimating;
    private bool _isDragging;
    private string _announcement = string.Empty;

    private readonly List<TipModel> _outerTips = new();
    private readonly List<TipModel> _innerTips = new();

    private bool Is24h => ClockType.Is24h();
    private string _hourMin => Is24h ? "0" : "1";
    private string _hourMax => Is24h ? "23" : "12";
    private bool _smallCircle => _mode == ClockMode.Minutes && !MinutesStep5.Contains(_minute);

    private string _inputCssClass => string.Join(' ', new[] { "tp-ui-input", InputClass }.Where(c => !string.IsNullOrWhiteSpace(c)));

    private string _modalCssClass =>
        $"tp-ui-modal normalize{(_animOpacity ? " opacity" : "")}{(_animShow ? " show" : "")}";

    public TimePickerValue GetValue() => new()
    {
        Hour = _hour,
        Minutes = _minute,
        Type = Is24h ? null : _amPm,
        Time = BuildTimeString(),
        DegreesHours = ParseNum(_hour) * 30,
        DegreesMinutes = ParseNum(_minute) * 6
    };

    public async Task OpenAsync()
    {
        if (_isOpen || Disabled) return;

        await EnsureModuleAsync();
        InitializeState();

        _isOpen = true;
        _isMounted = true;
        _animOpacity = Animation;
        _animShow = false;
        _clockVisible = false;
        StateHasChanged();

        _reducedMotion = _module is not null && await _module.InvokeAsync<bool>("prefersReducedMotion");

        if (_module is not null)
        {
            await _module.InvokeVoidAsync("lockScroll");
        }

        if (Animation && !_reducedMotion && _module is not null)
        {
            await _module.InvokeVoidAsync("nextFrames", 2);
            _clockVisible = true;
            StateHasChanged();
            await Task.Delay(Timings.ModalAnimation);
            _animShow = true;
            StateHasChanged();
        }
        else
        {
            _animOpacity = true;
            _animShow = true;
            _clockVisible = true;
            StateHasChanged();
        }

        if (_module is not null)
        {
            await _module.InvokeVoidAsync("initRipple", _wrapperRef);
            await _module.InvokeVoidAsync("focusElement", _wrapperRef);
        }

        await OnOpen.InvokeAsync(new OpenEventData
        {
            Hour = _hour,
            Minutes = _minute,
            Type = Is24h ? null : _amPm,
            DegreesHours = ParseNum(_hour) * 30,
            DegreesMinutes = ParseNum(_minute) * 6
        });
    }

    public async Task CloseAsync(bool update = true)
    {
        if (!_isOpen) return;
        _isOpen = false;

        if (Animation && !_reducedMotion)
        {
            _animShow = false;
            _clockVisible = false;
            StateHasChanged();
            await Task.Delay(Timings.ModalRemove);
        }

        _isMounted = false;
        _animOpacity = false;
        StateHasChanged();

        if (_module is not null)
        {
            await _module.InvokeVoidAsync("unlockScroll");
        }
    }

    private async Task ConfirmAsync()
    {
        var time = BuildTimeString();
        Value = time;
        await ValueChanged.InvokeAsync(time);
        await OnConfirm.InvokeAsync(new ConfirmEventData
        {
            Hour = _hour,
            Minutes = _minute,
            Type = Is24h ? null : _amPm
        });
        await CloseAsync();
    }

    private async Task CancelAsync()
    {
        await OnCancel.InvokeAsync();
        await CloseAsync(update: false);
    }

    private Task OnBackdropClick() => CancelAsync();

    private void InitializeState()
    {
        if (TryParseTime(Value, out var h, out var m, out var type))
        {
            _hour = h;
            _minute = m;
            _amPm = type;
        }
        else
        {
            _hour = Is24h ? "00" : "12";
            _minute = "00";
            _amPm = "AM";
        }

        _mode = ClockMode.Hours;
        _isInner = Is24h && (ParseNum(_hour) == 0 || ParseNum(_hour) > 12);
        _handAngle = ClockEngine.ValueToAngle(_hour, ClockMode.Hours, Is24h);
        _handAnimating = false;
        _isDragging = false;
        _announcement = string.Empty;
        RebuildTips();
    }

    private async Task OnPointerDown(PointerEventArgs e)
    {
        if (Disabled) return;
        _isDragging = true;
        if (_module is not null)
        {
            await _module.InvokeVoidAsync("capturePointer", _clockFaceRef, e.PointerId);
        }
        ProcessPointer(e.OffsetX, e.OffsetY);
    }

    private void OnPointerMove(PointerEventArgs e)
    {
        if (!_isDragging) return;
        ProcessPointer(e.OffsetX, e.OffsetY);
    }

    private async Task OnPointerUp(PointerEventArgs e)
    {
        if (!_isDragging) return;
        _isDragging = false;
        if (_module is not null)
        {
            await _module.InvokeVoidAsync("releasePointer", _clockFaceRef, e.PointerId);
        }

        if (_mode == ClockMode.Hours)
        {
            if (SmoothHourSnap)
            {
                var target = ClockEngine.ValueToAngle(_hour, ClockMode.Hours, Is24h);
                if (AutoSwitchToMinutes)
                {
                    _handAngle = AngleMath.CalculateShortestPath(_handAngle, target);
                }
                else
                {
                    await AnimateHandTo(target);
                }
            }

            if (AutoSwitchToMinutes)
            {
                await SwitchToMinutes();
            }
        }
    }

    private void ProcessPointer(double x, double y)
    {
        var input = new EngineInput(x, y, Center, Center, PointerRadius, _mode, Is24h,
            IncrementHours, IncrementMinutes, SmoothHourSnap);
        var output = ClockEngine.ProcessPointerInput(input);

        if (_mode == ClockMode.Hours)
        {
            var changed = _hour != output.Value;
            _hour = output.Value;
            _isInner = output.IsInnerCircle;
            SetHandAngleInstant(output.Angle);
            if (changed)
            {
                _announcement = $"{Labels.AnnounceHour} {_hour}";
                _ = OnSelectHour.InvokeAsync(new SelectHourEventData { Hour = _hour });
                _ = OnUpdate.InvokeAsync(new UpdateEventData { Hour = _hour, Minutes = _minute, Type = Is24h ? null : _amPm });
            }
        }
        else
        {
            var changed = _minute != output.Value;
            _minute = output.Value;
            _isInner = false;
            SetHandAngleInstant(output.Angle);
            if (changed)
            {
                _announcement = $"{Labels.AnnounceMinute} {_minute}";
                _ = OnSelectMinute.InvokeAsync(new SelectMinuteEventData { Minutes = _minute });
                _ = OnUpdate.InvokeAsync(new UpdateEventData { Hour = _hour, Minutes = _minute, Type = Is24h ? null : _amPm });
            }
        }

        RebuildTips();
        StateHasChanged();
    }

    private void SetHandAngleInstant(double angle) =>
        _handAngle = AngleMath.CalculateShortestPath(_handAngle, angle);

    private async Task AnimateHandTo(double angle)
    {
        if (_reducedMotion)
        {
            SetHandAngleInstant(angle);
            StateHasChanged();
            return;
        }

        _handAnimating = true;
        _handAngle = AngleMath.CalculateShortestPath(_handAngle, angle);
        StateHasChanged();
        await Task.Delay(Timings.TipsAnimation);
        _handAnimating = false;
        StateHasChanged();
    }

    private async Task SwitchToHours()
    {
        if (_mode == ClockMode.Hours) return;
        _mode = ClockMode.Hours;
        _isInner = Is24h && (ParseNum(_hour) == 0 || ParseNum(_hour) > 12);
        RebuildTips();
        await AnimateHandTo(ClockEngine.ValueToAngle(_hour, ClockMode.Hours, Is24h));
    }

    private async Task SwitchToMinutes()
    {
        if (_mode == ClockMode.Minutes)
        {
            RebuildTips();
            StateHasChanged();
            return;
        }
        _mode = ClockMode.Minutes;
        _isInner = false;
        RebuildTips();
        await AnimateHandTo(ClockEngine.ValueToAngle(_minute, ClockMode.Minutes, Is24h));
    }

    private async Task SelectAm()
    {
        if (Is24h || _amPm == "AM") return;
        _amPm = "AM";
        _announcement = Labels.AnnounceAmSelected;
        await OnSelectAm.InvokeAsync();
        StateHasChanged();
    }

    private async Task SelectPm()
    {
        if (Is24h || _amPm == "PM") return;
        _amPm = "PM";
        _announcement = Labels.AnnouncePmSelected;
        await OnSelectPm.InvokeAsync();
        StateHasChanged();
    }

    private async Task OnHourInputChanged(ChangeEventArgs e)
    {
        if (!int.TryParse(e.Value?.ToString(), out var raw)) return;
        var min = Is24h ? 0 : 1;
        var max = Is24h ? 23 : 12;
        var clamped = Math.Clamp(raw, min, max);
        _hour = clamped.ToString("D2");
        _isInner = Is24h && (clamped == 0 || clamped > 12);
        if (_mode == ClockMode.Hours)
        {
            await AnimateHandTo(ClockEngine.ValueToAngle(_hour, ClockMode.Hours, Is24h));
        }
        RebuildTips();
    }

    private async Task OnMinuteInputChanged(ChangeEventArgs e)
    {
        if (!int.TryParse(e.Value?.ToString(), out var raw)) return;
        var clamped = Math.Clamp(raw, 0, 59);
        _minute = clamped.ToString("D2");
        if (_mode == ClockMode.Minutes)
        {
            await AnimateHandTo(ClockEngine.ValueToAngle(_minute, ClockMode.Minutes, Is24h));
        }
        RebuildTips();
    }

    private void RebuildTips()
    {
        _outerTips.Clear();
        _innerTips.Clear();

        if (_mode == ClockMode.Hours)
        {
            BuildRing(Hours12, "tp-ui-hour-time-12", "tp-ui-value-tips", OuterHalf, OuterRadius, _outerTips, _hour);
            if (Is24h)
            {
                BuildRing(Hours24, "tp-ui-hour-time-24", "tp-ui-value-tips-24h", InnerHalf, InnerRadius, _innerTips, _hour);
            }
        }
        else
        {
            BuildRing(MinutesStep5, "tp-ui-minutes-time", "tp-ui-value-tips", OuterHalf, OuterRadius, _outerTips, _minute);
        }
    }

    private static void BuildRing(string[] values, string wrapperClass, string tipClass,
        double half, double radius, List<TipModel> target, string activeValue)
    {
        var activeNum = ParseNum(activeValue);
        for (var i = 0; i < values.Length; i++)
        {
            var angle = i * (360.0 / values.Length) * (Math.PI / 180);
            var left = half + Math.Sin(angle) * radius;
            var bottom = half + Math.Cos(angle) * radius;
            var active = ParseNum(values[i]) == activeNum;
            target.Add(new TipModel(
                wrapperClass,
                tipClass,
                values[i],
                $"{left.ToString(CultureInfo.InvariantCulture)}px",
                $"{bottom.ToString(CultureInfo.InvariantCulture)}px",
                active));
        }
    }

    private string BuildTimeString() => Is24h ? $"{_hour}:{_minute}" : $"{_hour}:{_minute} {_amPm}";

    private static int ParseNum(string value) => int.TryParse(value, out var n) ? n : 0;

    private static bool TryParseTime(string? input, out string hour, out string minute, out string type)
    {
        hour = "00";
        minute = "00";
        type = "AM";
        if (string.IsNullOrWhiteSpace(input)) return false;

        var trimmed = input.Trim();
        var upper = trimmed.ToUpperInvariant();
        var isPm = upper.Contains("PM");
        var isAm = upper.Contains("AM");
        var timePart = upper.Replace("AM", string.Empty).Replace("PM", string.Empty).Trim();

        var parts = timePart.Split(':');
        if (parts.Length != 2) return false;
        if (!int.TryParse(parts[0], out var h) || !int.TryParse(parts[1], out var m)) return false;
        if (m < 0 || m > 59) return false;

        if (isAm || isPm)
        {
            if (h < 1 || h > 12) return false;
            type = isPm ? "PM" : "AM";
            hour = h.ToString("D2");
        }
        else
        {
            if (h < 0 || h > 23) return false;
            hour = h.ToString("D2");
            type = "AM";
        }

        minute = m.ToString("D2");
        return true;
    }

    private async Task EnsureModuleAsync()
    {
        _module ??= await JS.InvokeAsync<IJSObjectReference>(
            "import", "./_content/TimepickerUI.Blazor/timepicker-ui-blazor.js");
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_module is not null)
            {
                await _module.InvokeVoidAsync("unlockScroll");
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            /* circuit gone during teardown */
        }
        catch (OperationCanceledException)
        {
            /* ignore */
        }
    }

    private readonly record struct TipModel(
        string WrapperClass,
        string TipClass,
        string Text,
        string Left,
        string Bottom,
        bool Active);
}
