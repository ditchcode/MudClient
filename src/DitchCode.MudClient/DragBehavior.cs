using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DitchCode.MudClient
{
    public static class DragBehavior
    {
        public static readonly DependencyProperty EnableCanvasDraggingProperty =
            DependencyProperty.RegisterAttached(
                "EnableCanvasDragging",
                typeof(bool),
                typeof(DragBehavior),
                new PropertyMetadata(false, OnEnableCanvasDraggingChanged));

        public static bool GetEnableCanvasDragging(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableCanvasDraggingProperty);
        }

        public static void SetEnableCanvasDragging(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableCanvasDraggingProperty, value);
        }

        private static void OnEnableCanvasDraggingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Canvas canvas && (bool)e.NewValue)
            {
                canvas.MouseDown += Canvas_MouseDown;
                canvas.MouseMove += Canvas_MouseMove;
                canvas.MouseUp += Canvas_MouseUp;
            }
        }

        private static Point _dragStart;
        private static UIElement _draggingElement;

        private static void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Canvas canvas = sender as Canvas;
            UIElement element = e.Source as UIElement;

            // Only drag direct children of the canvas
            if (element != null && canvas.Children.Contains(element))
            {
                _draggingElement = element;
                _dragStart = e.GetPosition(canvas);
                _draggingElement.CaptureMouse();
                e.Handled = true;
            }
        }

        private static void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_draggingElement != null && e.LeftButton == MouseButtonState.Pressed)
            {
                Canvas canvas = sender as Canvas;
                Point currentPos = e.GetPosition(canvas);
                
                double deltaX = currentPos.X - _dragStart.X;
                double deltaY = currentPos.Y - _dragStart.Y;

                double newLeft = Canvas.GetLeft(_draggingElement) + deltaX;
                double newTop = Canvas.GetTop(_draggingElement) + deltaY;

                Canvas.SetLeft(_draggingElement, newLeft);
                Canvas.SetTop(_draggingElement, newTop);

                _dragStart = currentPos;
                e.Handled = true;
            }
        }

        private static void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (_draggingElement != null)
            {
                _draggingElement.ReleaseMouseCapture();
                _draggingElement = null;
                e.Handled = true;
            }
        }
    }
}
