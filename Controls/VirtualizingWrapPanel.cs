using System;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace TNMediaPlayer.Controls
{
    /// <summary>
    /// Lightweight virtualized wrap panel for fixed-size thumbnail tiles inside a ListBox.
    /// Realizes only visible rows (+1 buffer row) so large albums open and scroll smoothly.
    /// </summary>
    public class VirtualizingWrapPanel : VirtualizingPanel, IScrollInfo
    {
        public static readonly DependencyProperty ItemWidthProperty =
            DependencyProperty.Register(nameof(ItemWidth), typeof(double), typeof(VirtualizingWrapPanel),
                new FrameworkPropertyMetadata(160.0, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty ItemHeightProperty =
            DependencyProperty.Register(nameof(ItemHeight), typeof(double), typeof(VirtualizingWrapPanel),
                new FrameworkPropertyMetadata(140.0, FrameworkPropertyMetadataOptions.AffectsMeasure));

        public double ItemWidth
        {
            get => (double)GetValue(ItemWidthProperty);
            set => SetValue(ItemWidthProperty, value);
        }

        public double ItemHeight
        {
            get => (double)GetValue(ItemHeightProperty);
            set => SetValue(ItemHeightProperty, value);
        }

        private Size _extent;
        private Size _viewport;
        private Point _offset;

        public bool CanVerticallyScroll { get; set; }
        public bool CanHorizontallyScroll { get; set; }
        public ScrollViewer? ScrollOwner { get; set; }

        public double ExtentWidth => _extent.Width;
        public double ExtentHeight => _extent.Height;
        public double ViewportWidth => _viewport.Width;
        public double ViewportHeight => _viewport.Height;
        public double HorizontalOffset => _offset.X;
        public double VerticalOffset => _offset.Y;

        protected override Size MeasureOverride(Size availableSize)
        {
            // Accessing InternalChildren before ItemContainerGenerator is required by WPF.
            UIElementCollection children = InternalChildren;
            IItemContainerGenerator generator = ItemContainerGenerator;

            var itemsControl = ItemsControl.GetItemsOwner(this);
            int itemCount = itemsControl?.Items.Count ?? 0;

            double itemW = Math.Max(32, ItemWidth);
            double itemH = Math.Max(32, ItemHeight);

            double viewportW = double.IsInfinity(availableSize.Width)
                ? Math.Max(itemW, _viewport.Width)
                : Math.Max(0, availableSize.Width);
            double viewportH = double.IsInfinity(availableSize.Height)
                ? Math.Max(itemH, _viewport.Height)
                : Math.Max(0, availableSize.Height);

            int columns = Math.Max(1, (int)Math.Floor(viewportW / itemW));
            int rows = itemCount == 0 ? 0 : (int)Math.Ceiling((double)itemCount / columns);

            var newExtent = new Size(columns * itemW, rows * itemH);
            var newViewport = new Size(viewportW, viewportH);

            double maxOffsetY = Math.Max(0, newExtent.Height - newViewport.Height);
            double clampedY = Math.Max(0, Math.Min(_offset.Y, maxOffsetY));

            bool scrollChanged = newExtent != _extent || newViewport != _viewport || Math.Abs(clampedY - _offset.Y) > 0.5;
            _extent = newExtent;
            _viewport = newViewport;
            _offset = new Point(0, clampedY);

            int firstRow = rows == 0 ? 0 : Math.Max(0, (int)Math.Floor(_offset.Y / itemH) - 1);
            int lastRow = rows == 0 ? -1 : Math.Min(rows - 1, (int)Math.Floor((_offset.Y + _viewport.Height) / itemH) + 1);

            int firstVisibleIndex = itemCount == 0 ? 0 : Math.Min(itemCount - 1, firstRow * columns);
            int lastVisibleIndex = itemCount == 0 || lastRow < 0 ? -1 : Math.Min(itemCount - 1, (lastRow + 1) * columns - 1);

            for (int i = children.Count - 1; i >= 0; i--)
            {
                var childPos = new GeneratorPosition(i, 0);
                int itemIndex = generator.IndexFromGeneratorPosition(childPos);
                if (itemIndex < 0 || itemIndex < firstVisibleIndex || itemIndex > lastVisibleIndex)
                {
                    if (itemIndex >= 0)
                        generator.Remove(childPos, 1);
                    RemoveInternalChildRange(i, 1);
                }
            }

            if (itemCount > 0 && lastVisibleIndex >= firstVisibleIndex)
            {
                GeneratorPosition startPos = generator.GeneratorPositionFromIndex(firstVisibleIndex);
                int childIndex = startPos.Offset == 0 ? startPos.Index : startPos.Index + 1;

                using (generator.StartAt(startPos, GeneratorDirection.Forward, true))
                {
                    for (int itemIndex = firstVisibleIndex; itemIndex <= lastVisibleIndex; itemIndex++, childIndex++)
                    {
                        if (generator.GenerateNext(out bool newlyRealized) is not UIElement child)
                            continue;

                        if (newlyRealized)
                        {
                            if (childIndex >= children.Count)
                                AddInternalChild(child);
                            else
                                InsertInternalChild(childIndex, child);

                            generator.PrepareItemContainer(child);
                        }

                        child.Measure(new Size(itemW, itemH));
                    }
                }
            }

            if (scrollChanged)
                ScrollOwner?.InvalidateScrollInfo();

            return new Size(
                double.IsInfinity(availableSize.Width) ? _extent.Width : viewportW,
                double.IsInfinity(availableSize.Height) ? _extent.Height : viewportH);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            double itemW = Math.Max(32, ItemWidth);
            double itemH = Math.Max(32, ItemHeight);
            int columns = Math.Max(1, (int)Math.Floor(finalSize.Width / itemW));

            UIElementCollection children = InternalChildren;
            IItemContainerGenerator generator = ItemContainerGenerator;

            for (int i = 0; i < children.Count; i++)
            {
                UIElement child = children[i];
                int itemIndex = generator.IndexFromGeneratorPosition(new GeneratorPosition(i, 0));
                if (itemIndex < 0) continue;

                int row = itemIndex / columns;
                int col = itemIndex % columns;
                double x = col * itemW - _offset.X;
                double y = row * itemH - _offset.Y;
                child.Arrange(new Rect(x, y, itemW, itemH));
            }

            return finalSize;
        }

        protected override void OnItemsChanged(object sender, ItemsChangedEventArgs args)
        {
            if (args.Action == NotifyCollectionChangedAction.Reset)
            {
                _offset = new Point(0, 0);
                ScrollOwner?.InvalidateScrollInfo();
            }
            base.OnItemsChanged(sender, args);
            InvalidateMeasure();
        }

        protected override void BringIndexIntoView(int index)
        {
            if (index < 0) return;
            double itemW = Math.Max(32, ItemWidth);
            double itemH = Math.Max(32, ItemHeight);
            int columns = Math.Max(1, (int)Math.Floor(Math.Max(itemW, _viewport.Width) / itemW));
            int row = index / columns;
            double top = row * itemH;
            double bottom = top + itemH;

            if (top < _offset.Y)
                SetVerticalOffset(top);
            else if (bottom > _offset.Y + _viewport.Height)
                SetVerticalOffset(bottom - _viewport.Height);
        }

        public void LineUp() => SetVerticalOffset(_offset.Y - 40);
        public void LineDown() => SetVerticalOffset(_offset.Y + 40);
        public void LineLeft() { }
        public void LineRight() { }
        public void PageUp() => SetVerticalOffset(_offset.Y - Math.Max(40, _viewport.Height));
        public void PageDown() => SetVerticalOffset(_offset.Y + Math.Max(40, _viewport.Height));
        public void PageLeft() { }
        public void PageRight() { }
        public void MouseWheelUp() => SetVerticalOffset(_offset.Y - Math.Max(48, ItemHeight * 0.75));
        public void MouseWheelDown() => SetVerticalOffset(_offset.Y + Math.Max(48, ItemHeight * 0.75));
        public void MouseWheelLeft() { }
        public void MouseWheelRight() { }

        public void SetHorizontalOffset(double offset) { }

        public void SetVerticalOffset(double offset)
        {
            double maxOffset = Math.Max(0, _extent.Height - _viewport.Height);
            double clamped = Math.Max(0, Math.Min(offset, maxOffset));
            if (Math.Abs(clamped - _offset.Y) < 0.5) return;

            _offset = new Point(0, clamped);
            ScrollOwner?.InvalidateScrollInfo();
            InvalidateMeasure();
        }

        public Rect MakeVisible(Visual visual, Rect rectangle)
        {
            int childIdx = InternalChildren.IndexOf(visual as UIElement);
            if (childIdx >= 0)
            {
                int itemIndex = ItemContainerGenerator.IndexFromGeneratorPosition(new GeneratorPosition(childIdx, 0));
                if (itemIndex >= 0)
                    BringIndexIntoView(itemIndex);
            }
            return rectangle;
        }
    }
}
