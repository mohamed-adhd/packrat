using Avalonia.Controls;
using System;

namespace packrat.Views;

public partial class HomeView : UserControl
{
    public HomeView()
    {
        InitializeComponent();
    }
    public void SetProgress(double percent)
    {
        percent = Math.Clamp(percent, 0, 100);
        ProgressArc.SweepAngle = percent * 1.8;  
        PercentText.Text = $"{percent:0}%";
    }
}