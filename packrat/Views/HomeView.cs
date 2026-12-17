using Avalonia.Controls;
using System;

namespace packrat.Views;

public partial class HomeView : UserControl
{
    public HomeView()
    {
        InitializeComponent();
        var quotes = new (string Text, string Author)[]
        {
            ("Well begun is half done.", "Aristotle"),
            ("Well packed is half the trip.", "Anonymous"),
            ("The secret of getting ahead is getting started.", "Mark Twain"),
            ("Do what you can, with what you have, where you are.", "Theodore Roosevelt"),
            ("It always seems impossible until it's done.", "Nelson Mandela"),
            ("Small steps every day.", "Anonymous"),
            ("Action is the foundational key to all success.", "Pablo Picasso"),
        };

        var q = quotes[DateTime.Today.DayOfYear % quotes.Length];
        QuoteText.Text   = $"“{q.Text}”";
        QuoteAuthor.Text = $"— {q.Author}";
    }
    public void SetProgress(double percent)
    {
        percent = Math.Clamp(percent, 0, 100);
        ProgressArc.SweepAngle = percent * 1.8;  
        PercentText.Text = $"{percent:0}%";
    }
}