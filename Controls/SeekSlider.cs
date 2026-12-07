using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using TNMediaPlayer.Models;

namespace TNMediaPlayer.Controls
{
    public class SeekSlider : Slider
    {
        public static readonly DependencyProperty HoverTimeTextProperty =
            DependencyProperty.Register(nameof(HoverTimeText), typeof(string), typeof(SeekSlider), new PropertyMetadata(string.Empty));

        public static readonly DependencyProperty IsHoveringProperty =
            DependencyProperty.Register(nameof(IsHovering), typeof(bool), typeof(SeekSlider), new PropertyMetadata(false));

        public static readonly DependencyProperty HoverPositionXProperty =
            DependencyProperty.Register(nameof(HoverPositionX), typeof(double), typeof(SeekSlider), new PropertyMetadata(0.0));

        public string HoverTimeText
        {
            get => (string)GetValue(HoverTimeTextProperty);
            set => SetValue(HoverTimeTextProperty, value);
        }

        public bool IsHovering
        {
            get => (bool)GetValue(IsHoveringProperty);
            set => SetValue(IsHoveringProperty, value);
        }

        public double HoverPositionX
        {
            get => (double)GetValue(HoverPositionXProperty);
            set => SetValue(HoverPositionXProperty, value);
        }

        public bool IsUserSeeking { get; private set; }

        public event EventHandler<double>? UserSeekChanged;
        public event EventHandler<double>? UserSeekCompleted;

        static SeekSlider()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SeekSlider), new FrameworkPropertyMetadata(typeof(SeekSlider)));
        }

        public SeekSlider()
        {
            Focusable = false; // Keep focus on main window so keyboard shortcuts work immediately
        }

        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseLeftButtonDown(e);

            IsUserSeeking = true;
            CaptureMouse();

            Point pos = e.GetPosition(this);
            UpdateValueFromPoint(pos);
            e.Handled = true;
        }

        protected override void OnPreviewMouseMove(MouseEventArgs e)
        {
            base.OnPreviewMouseMove(e);

            Point pos = e.GetPosition(this);

            // Update hover state
            if (ActualWidth > 0 && Maximum > Minimum)
            {
                IsHovering = true;
                HoverPositionX = Math.Clamp(pos.X, 0, ActualWidth);

                double ratio = Math.Clamp(pos.X / ActualWidth, 0.0, 1.0);
                double hoverSeconds = Minimum + ratio * (Maximum - Minimum);
                TimeSpan t = TimeSpan.FromSeconds(hoverSeconds);

                HoverTimeText = t.TotalHours >= 1
                    ? t.ToString(@"hh\:mm\:ss")
                    : t.ToString(@"mm\:ss");
            }

            if (IsUserSeeking && e.LeftButton == MouseButtonState.Pressed)
            {
                UpdateValueFromPoint(pos);
                e.Handled = true;
            }
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            IsHovering = false;
        }

        protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseLeftButtonUp(e);

            if (IsUserSeeking)
            {
                IsUserSeeking = false;
                ReleaseMouseCapture();

                Point pos = e.GetPosition(this);
                UpdateValueFromPoint(pos);
                UserSeekCompleted?.Invoke(this, Value);
                e.Handled = true;
            }
        }

        private void UpdateValueFromPoint(Point p)
        {
            if (ActualWidth <= 0 || Maximum <= Minimum) return;

            double ratio = Math.Clamp(p.X / ActualWidth, 0.0, 1.0);
            double newValue = Minimum + ratio * (Maximum - Minimum);
            Value = newValue;

            UserSeekChanged?.Invoke(this, newValue);
        }
    }
}
