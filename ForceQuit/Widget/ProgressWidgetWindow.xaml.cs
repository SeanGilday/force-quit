using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace ForceQuit.Widget;

public partial class ProgressWidgetWindow : Window
{
    private const double RingRadius = 20;
    private const double RingCenter = 22;
    private const double IconSize = 52;
    private const double ExpandedWidth = 160;
    private const double ExpandedHeight = 172;
    private const double MarginFromEdge = 0;

    private readonly DispatcherTimer _countdownTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private int _countdownSecondsLeft;

    public event Action? IncrementRequested;
    public event Action? AbortClicked;
    public event Action? CountdownCompleted;

    public ProgressWidgetWindow()
    {
        InitializeComponent();
        _countdownTimer.Tick += CountdownTimer_Tick;
        Width = IconSize;
        Height = IconSize;
        Loaded += (_, _) => Reposition();
    }

    public void UpdateProgress(int completed, int limit)
    {
        FractionTextBlock.Text = $"{completed}/{limit}";
        var fraction = limit == 0 ? 0 : Math.Clamp((double)completed / limit, 0, 1);
        ProgressArcPath.Data = BuildArcGeometry(fraction);
    }

    public void ShowLimitReachedCountdown(int seconds)
    {
        _countdownSecondsLeft = seconds;
        CountdownTextBlock.Text = $"Closing game in {_countdownSecondsLeft}s...";
        LimitReachedPanel.Visibility = Visibility.Visible;
        Width = ExpandedWidth;
        Height = ExpandedHeight;
        Reposition();
        _countdownTimer.Start();
    }

    private void CountdownTimer_Tick(object? sender, EventArgs e)
    {
        _countdownSecondsLeft--;
        if (_countdownSecondsLeft <= 0)
        {
            _countdownTimer.Stop();
            CountdownCompleted?.Invoke();
            return;
        }

        CountdownTextBlock.Text = $"Closing game in {_countdownSecondsLeft}s...";
    }

    private void RingGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        IncrementRequested?.Invoke();
    }

    private void AbortButton_Click(object sender, RoutedEventArgs e)
    {
        _countdownTimer.Stop();
        AbortClicked?.Invoke();
    }

    private void Reposition()
    {
        var workArea = SystemParameters.WorkArea;
        Left = workArea.Right - Width - MarginFromEdge;
        Top = workArea.Bottom - Height - MarginFromEdge;
    }

    private static PathGeometry BuildArcGeometry(double fraction)
    {
        var geometry = new PathGeometry();
        if (fraction <= 0)
        {
            return geometry;
        }

        var sweepDegrees = Math.Min(fraction * 360.0, 359.999);
        var startPoint = PointOnRing(0);
        var endPoint = PointOnRing(sweepDegrees);

        var figure = new PathFigure { StartPoint = startPoint };
        figure.Segments.Add(new ArcSegment
        {
            Point = endPoint,
            Size = new Size(RingRadius, RingRadius),
            IsLargeArc = sweepDegrees > 180,
            SweepDirection = SweepDirection.Clockwise
        });

        geometry.Figures.Add(figure);
        return geometry;
    }

    private static Point PointOnRing(double angleDegrees)
    {
        var angleRadians = angleDegrees * Math.PI / 180.0;
        var x = RingCenter + RingRadius * Math.Sin(angleRadians);
        var y = RingCenter - RingRadius * Math.Cos(angleRadians);
        return new Point(x, y);
    }
}
