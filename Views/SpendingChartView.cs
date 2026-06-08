using CashTrackerMaui.Models;

namespace CashTrackerMaui.Views;

public sealed class SpendingChartView : GraphicsView
{
    readonly SpendingChartDrawable _drawable = new();

    public SpendingChartView()
    {
        Drawable = _drawable;
        HeightRequest = 190;
    }

    public void SetExpenses(IEnumerable<Expense> expenses)
    {
        _drawable.SetData(expenses);
        Invalidate();
    }

    sealed class SpendingChartDrawable : IDrawable
    {
        readonly Dictionary<string, decimal> _totals = [];

        public void SetData(IEnumerable<Expense> expenses)
        {
            _totals.Clear();

            foreach (var group in expenses.GroupBy(expense => expense.Category))
            {
                _totals[group.Key] = group.Sum(expense => expense.Amount);
            }
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Color.FromArgb("#FFFDF8");
            canvas.FillRoundedRectangle(dirtyRect, 18);

            canvas.StrokeColor = Color.FromArgb("#E6E1D6");
            canvas.StrokeSize = 1;
            canvas.DrawRoundedRectangle(dirtyRect.X + 0.5f, dirtyRect.Y + 0.5f, dirtyRect.Width - 1, dirtyRect.Height - 1, 18);

            var x = dirtyRect.X + 20;
            var y = dirtyRect.Y + 28;
            var width = dirtyRect.Width - 40;
            var height = dirtyRect.Height - 62;

            if (_totals.Count == 0)
            {
                canvas.FontColor = Color.FromArgb("#6B7280");
                canvas.FontSize = 15;
                canvas.DrawString("Add expenses to see category trends", x, y + 44, width, 24, HorizontalAlignment.Center, VerticalAlignment.Center);
                return;
            }

            var items = _totals
                .OrderByDescending(pair => pair.Value)
                .Take(6)
                .ToList();

            var max = Math.Max(1, items.Max(pair => pair.Value));
            var gap = 10f;
            var barWidth = (width - gap * (items.Count - 1)) / items.Count;
            var colors = new[] { "#126B5B", "#C47C2C", "#2F6F9F", "#A44343", "#5E548E", "#008891" };

            for (var i = 0; i < items.Count; i++)
            {
                var pair = items[i];
                var barHeight = (float)(pair.Value / max) * height;
                var barX = x + i * (barWidth + gap);
                var barY = y + height - barHeight;

                canvas.FillColor = Color.FromArgb(colors[i % colors.Length]);
                canvas.FillRoundedRectangle(barX, barY, barWidth, barHeight, 8);

                canvas.FontColor = Color.FromArgb("#374151");
                canvas.FontSize = 10;
                var label = pair.Key.Length > 9 ? pair.Key[..9] : pair.Key;
                canvas.DrawString(label, barX - 4, y + height + 8, barWidth + 8, 18, HorizontalAlignment.Center, VerticalAlignment.Top);
            }
        }
    }
}
