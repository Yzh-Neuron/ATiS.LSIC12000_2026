using System;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace ATiS.Sim.Wpf
{

    /// <summary>
    /// 拖拽线
    /// </summary>
    public sealed class DragInsertAdorner : Adorner
    {
        private readonly Pen _pen;
        private double _lineY;

        public DragInsertAdorner(UIElement adornedElement) : base(adornedElement)
        {
            IsHitTestVisible = false;
            _pen = CreatePen();
        }

        public double LineY
        {
            get => _lineY;
            set
            {
                if (Math.Abs(_lineY - value) > 0.01)
                {
                    _lineY = value;
                    InvalidateVisual();
                }
            }
        }

        private Pen CreatePen()
        {
            //ForegroundBrush PrimaryBrush
            Brush brush = (Application.Current.TryFindResource("ForegroundBrush") as Brush) ?? new SolidColorBrush(Colors.Black);
            var pen = new Pen(brush, 1);
            return pen;
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            double width = AdornedElement.RenderSize.Width;
            drawingContext.DrawLine(_pen, new Point(0, _lineY + 0.5), new Point(width, _lineY + 0.5));
        }
    }
}
