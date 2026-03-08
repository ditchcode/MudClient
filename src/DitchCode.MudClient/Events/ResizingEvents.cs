using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DitchCode.MudClient.Events
{
    /// <summary>
    /// Attached behavior to enable resizing and moving of UI elements via mouse drag on borders.
    /// </summary>
    public static class ResizableElementBehavior
    {
        #region Enums

        private enum ResizeEdge
        {
            None,
            Top,
            Bottom,
            Left,
            Right,
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight
        }

        #endregion

        #region Attached Properties

        /// <summary>
        /// Gets or sets whether the element can be resized by dragging its borders.
        /// </summary>
        public static readonly DependencyProperty IsResizableProperty =
            DependencyProperty.RegisterAttached(
                "IsResizable",
                typeof(bool),
                typeof(ResizableElementBehavior),
                new PropertyMetadata(false, OnIsResizableChanged));

        /// <summary>
        /// Gets or sets the border threshold (in pixels) from the edge to activate resize.
        /// </summary>
        public static readonly DependencyProperty BorderThresholdProperty =
            DependencyProperty.RegisterAttached(
                "BorderThreshold",
                typeof(double),
                typeof(ResizableElementBehavior),
                new PropertyMetadata(10.0));

        /// <summary>
        /// Gets or sets the minimum width for the resizable element.
        /// </summary>
        public static readonly DependencyProperty MinWidthProperty =
            DependencyProperty.RegisterAttached(
                "MinWidth",
                typeof(double),
                typeof(ResizableElementBehavior),
                new PropertyMetadata(50.0));

        /// <summary>
        /// Gets or sets the minimum height for the resizable element.
        /// </summary>
        public static readonly DependencyProperty MinHeightProperty =
            DependencyProperty.RegisterAttached(
                "MinHeight",
                typeof(double),
                typeof(ResizableElementBehavior),
                new PropertyMetadata(50.0));

        /// <summary>
        /// Gets or sets whether the element can be moved (dragged) when not clicking on a border.
        /// </summary>
        public static readonly DependencyProperty IsMovableProperty =
            DependencyProperty.RegisterAttached(
                "IsMovable",
                typeof(bool),
                typeof(ResizableElementBehavior),
                new PropertyMetadata(true));

        #endregion

        #region Attached Behavior State

        private static readonly DependencyProperty ResizeStateProperty =
            DependencyProperty.RegisterAttached(
                "ResizeState",
                typeof(ResizeState),
                typeof(ResizableElementBehavior),
                new PropertyMetadata(null));

        #endregion

        #region Public Methods

        public static bool GetIsResizable(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsResizableProperty);
        }

        public static void SetIsResizable(DependencyObject obj, bool value)
        {
            obj.SetValue(IsResizableProperty, value);
        }

        public static double GetBorderThreshold(DependencyObject obj)
        {
            return (double)obj.GetValue(BorderThresholdProperty);
        }

        public static void SetBorderThreshold(DependencyObject obj, double value)
        {
            obj.SetValue(BorderThresholdProperty, value);
        }

        public static double GetMinWidth(DependencyObject obj)
        {
            return (double)obj.GetValue(MinWidthProperty);
        }

        public static void SetMinWidth(DependencyObject obj, double value)
        {
            obj.SetValue(MinWidthProperty, value);
        }

        public static double GetMinHeight(DependencyObject obj)
        {
            return (double)obj.GetValue(MinHeightProperty);
        }

        public static void SetMinHeight(DependencyObject obj, double value)
        {
            obj.SetValue(MinHeightProperty, value);
        }

        public static bool GetIsMovable(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsMovableProperty);
        }

        public static void SetIsMovable(DependencyObject obj, bool value)
        {
            obj.SetValue(IsMovableProperty, value);
        }

        #endregion

        #region Event Handlers

        private static void OnIsResizableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UIElement element = d as UIElement;
            if (element == null) return;

            if ((bool)e.NewValue)
            {
                // Initialize behavior state
                var state = new ResizeState();
                element.SetValue(ResizeStateProperty, state);

                // Attach event handlers
                element.MouseDown += Element_MouseDown;
                element.MouseMove += Element_MouseMove;
                element.MouseUp += Element_MouseUp;
                element.MouseLeave += Element_MouseLeave;
            }
            else
            {
                // Detach event handlers
                element.MouseDown -= Element_MouseDown;
                element.MouseMove -= Element_MouseMove;
                element.MouseUp -= Element_MouseUp;
                element.MouseLeave -= Element_MouseLeave;

                element.SetValue(ResizeStateProperty, null);
            }
        }

        private static void Element_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;

            UIElement element = sender as UIElement;
            if (element == null) return;

            var state = (ResizeState)element.GetValue(ResizeStateProperty);
            if (state == null) return;

            Point mousePos = e.GetPosition(element);
            double threshold = GetBorderThreshold(element);
            state.ResizeEdge = GetResizeEdge(mousePos, element.RenderSize.Width, element.RenderSize.Height, threshold);

            if (state.ResizeEdge != ResizeEdge.None)
            {
                state.IsResizing = true;
            }
            else if (GetIsMovable(element))
            {
                state.IsDragging = true;
            }

            if (state.IsResizing || state.IsDragging)
            {
                state.DragStartPoint = e.GetPosition(GetParentPanel(element));
                element.CaptureMouse();
            }
        }

        private static void Element_MouseMove(object sender, MouseEventArgs e)
        {
            UIElement element = sender as UIElement;
            if (element == null) return;

            var state = (ResizeState)element.GetValue(ResizeStateProperty);
            if (state == null) return;

            Point mousePos = e.GetPosition(element);
            double threshold = GetBorderThreshold(element);

            // Update cursor based on position (only when not dragging)
            if (!state.IsResizing && !state.IsDragging)
            {
                ResizeEdge edge = GetResizeEdge(mousePos, element.RenderSize.Width, element.RenderSize.Height, threshold);
                if (element is FrameworkElement fe)
                {
                    fe.Cursor = GetCursorForEdge(edge);
                }
            }

            if (state.IsResizing)
            {
                HandleResize(element, state, e);
            }
            else if (state.IsDragging)
            {
                HandleMove(element, state, e);
            }
        }

        private static void Element_MouseUp(object sender, MouseButtonEventArgs e)
        {
            UIElement element = sender as UIElement;
            if (element == null) return;

            var state = (ResizeState)element.GetValue(ResizeStateProperty);
            if (state != null)
            {
                state.IsResizing = false;
                state.IsDragging = false;
                state.ResizeEdge = ResizeEdge.None;
                element.ReleaseMouseCapture();
                if (element is FrameworkElement fe)
                {
                    fe.Cursor = Cursors.Arrow;
                }
            }
        }

        private static void Element_MouseLeave(object sender, MouseEventArgs e)
        {
            UIElement element = sender as UIElement;
            if (element == null) return;

            var state = (ResizeState)element.GetValue(ResizeStateProperty);
            if (state != null && !state.IsResizing && !state.IsDragging)
            {
                if (element is FrameworkElement fe)
                {
                    fe.Cursor = Cursors.Arrow;
                }
            }
        }

        #endregion

        #region Helper Methods

        private static void HandleResize(UIElement element, ResizeState state, MouseEventArgs e)
        {
            Panel parentPanel = GetParentPanel(element);
            if (parentPanel == null) return;

            Point currentPoint = e.GetPosition(parentPanel);
            double offsetX = currentPoint.X - state.DragStartPoint.X;
            double offsetY = currentPoint.Y - state.DragStartPoint.Y;

            double minWidth = GetMinWidth(element);
            double minHeight = GetMinHeight(element);

            FrameworkElement fElement = element as FrameworkElement;
            if (fElement == null) return;

            double currentLeft = GetElementLeft(element);
            double currentTop = GetElementTop(element);
            double currentWidth = fElement.ActualWidth;
            double currentHeight = fElement.ActualHeight;

            switch (state.ResizeEdge)
            {
                case ResizeEdge.Right:
                    fElement.Width = Math.Max(minWidth, currentWidth + offsetX);
                    break;
                case ResizeEdge.Bottom:
                    fElement.Height = Math.Max(minHeight, currentHeight + offsetY);
                    break;
                case ResizeEdge.Left:
                    double newWidth = currentWidth - offsetX;
                    if (newWidth >= minWidth)
                    {
                        SetElementLeft(element, currentLeft + offsetX);
                        fElement.Width = newWidth;
                    }
                    break;
                case ResizeEdge.Top:
                    double newHeight = currentHeight - offsetY;
                    if (newHeight >= minHeight)
                    {
                        SetElementTop(element, currentTop + offsetY);
                        fElement.Height = newHeight;
                    }
                    break;
                case ResizeEdge.BottomRight:
                    fElement.Width = Math.Max(minWidth, currentWidth + offsetX);
                    fElement.Height = Math.Max(minHeight, currentHeight + offsetY);
                    break;
                case ResizeEdge.BottomLeft:
                    newWidth = currentWidth - offsetX;
                    if (newWidth >= minWidth)
                    {
                        SetElementLeft(element, currentLeft + offsetX);
                        fElement.Width = newWidth;
                    }
                    fElement.Height = Math.Max(minHeight, currentHeight + offsetY);
                    break;
                case ResizeEdge.TopRight:
                    fElement.Width = Math.Max(minWidth, currentWidth + offsetX);
                    newHeight = currentHeight - offsetY;
                    if (newHeight >= minHeight)
                    {
                        SetElementTop(element, currentTop + offsetY);
                        fElement.Height = newHeight;
                    }
                    break;
                case ResizeEdge.TopLeft:
                    newWidth = currentWidth - offsetX;
                    newHeight = currentHeight - offsetY;
                    if (newWidth >= minWidth)
                    {
                        SetElementLeft(element, currentLeft + offsetX);
                        fElement.Width = newWidth;
                    }
                    if (newHeight >= minHeight)
                    {
                        SetElementTop(element, currentTop + offsetY);
                        fElement.Height = newHeight;
                    }
                    break;
            }

            state.DragStartPoint = currentPoint;
        }

        private static void HandleMove(UIElement element, ResizeState state, MouseEventArgs e)
        {
            Panel parentPanel = GetParentPanel(element);
            if (parentPanel == null) return;

            Point currentPoint = e.GetPosition(parentPanel);
            double offsetX = currentPoint.X - state.DragStartPoint.X;
            double offsetY = currentPoint.Y - state.DragStartPoint.Y;

            double currentLeft = GetElementLeft(element);
            double currentTop = GetElementTop(element);

            SetElementLeft(element, currentLeft + offsetX);
            SetElementTop(element, currentTop + offsetY);

            state.DragStartPoint = currentPoint;
        }

        private static ResizeEdge GetResizeEdge(Point mousePos, double width, double height, double threshold)
        {
            bool onLeft = mousePos.X < threshold;
            bool onRight = mousePos.X > width - threshold;
            bool onTop = mousePos.Y < threshold;
            bool onBottom = mousePos.Y > height - threshold;

            if (onTop && onLeft) return ResizeEdge.TopLeft;
            if (onTop && onRight) return ResizeEdge.TopRight;
            if (onBottom && onLeft) return ResizeEdge.BottomLeft;
            if (onBottom && onRight) return ResizeEdge.BottomRight;
            if (onLeft) return ResizeEdge.Left;
            if (onRight) return ResizeEdge.Right;
            if (onTop) return ResizeEdge.Top;
            if (onBottom) return ResizeEdge.Bottom;

            return ResizeEdge.None;
        }

        private static Cursor GetCursorForEdge(ResizeEdge edge)
        {
            return edge switch
            {
                ResizeEdge.Left => Cursors.SizeWE,
                ResizeEdge.Right => Cursors.SizeWE,
                ResizeEdge.Top => Cursors.SizeNS,
                ResizeEdge.Bottom => Cursors.SizeNS,
                ResizeEdge.TopLeft => Cursors.SizeNWSE,
                ResizeEdge.TopRight => Cursors.SizeNESW,
                ResizeEdge.BottomLeft => Cursors.SizeNESW,
                ResizeEdge.BottomRight => Cursors.SizeNWSE,
                _ => Cursors.Arrow
            };
        }

        private static Panel GetParentPanel(UIElement element)
        {
            return LogicalTreeHelper.GetParent(element) as Panel;
        }

        private static double GetElementLeft(UIElement element)
        {
            Panel parent = GetParentPanel(element);
            if (parent is Canvas canvas)
            {
                return Canvas.GetLeft(element);
            }
            return 0;
        }

        private static void SetElementLeft(UIElement element, double value)
        {
            Panel parent = GetParentPanel(element);
            if (parent is Canvas canvas)
            {
                Canvas.SetLeft(element, value);
            }
        }

        private static double GetElementTop(UIElement element)
        {
            Panel parent = GetParentPanel(element);
            if (parent is Canvas canvas)
            {
                return Canvas.GetTop(element);
            }
            return 0;
        }

        private static void SetElementTop(UIElement element, double value)
        {
            Panel parent = GetParentPanel(element);
            if (parent is Canvas canvas)
            {
                Canvas.SetTop(element, value);
            }
        }

        #endregion

        #region Internal Helper Class

        private class ResizeState
        {
            public bool IsResizing { get; set; }
            public bool IsDragging { get; set; }
            public Point DragStartPoint { get; set; }
            public ResizeEdge ResizeEdge { get; set; } = ResizeEdge.None;
        }

        #endregion
    }
}
