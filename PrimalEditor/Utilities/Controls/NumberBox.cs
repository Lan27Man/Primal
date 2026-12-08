// Copyright (c) Arash Khatami
// Distributed under the MIT License. See the LICENSE file in the project root for more information.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PrimalEditor.Utilities.Controls
{
    [TemplatePart(Name = "PART_textBlock", Type = typeof(TextBlock))]
    [TemplatePart(Name = "PART_textBox", Type = typeof(TextBox))]
    public class NumberBox : Control
    {
        #region Fields

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(string), typeof(NumberBox),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty MultiplierProperty =
            DependencyProperty.Register(nameof(Multiplier), typeof(double), typeof(NumberBox),
                new PropertyMetadata(1.0));

        private double _originalValue;

        private double _mouseXStart;

        private double _multiplier;

        private bool _captured;

        private bool _valueChanged;

        #endregion

        #region Properties

        public string Value
        {
            get { return (string)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public double Multiplier
        {
            get { return (double)GetValue(MultiplierProperty); }
            set { SetValue(MultiplierProperty, value); }
        }

        #endregion

        #region Constructor

        static NumberBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NumberBox),
                new FrameworkPropertyMetadata(typeof(NumberBox)));
        }

        #endregion

        #region Event Handlers

        private void TextBlock_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            double.TryParse(Value, out _originalValue);

            Mouse.Capture(sender as UIElement);

            _captured = true;
            _valueChanged = false;

            e.Handled = true;

            _mouseXStart = e.GetPosition(this).X;

            Focus();
        }

        private void TextBlock_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_captured)
            {
                Mouse.Capture(null);

                _captured = false;

                e.Handled = true;

                if (!_valueChanged && GetTemplateChild("PART_textBox") is TextBox textBox)
                {
                    textBox.Visibility = Visibility.Visible;
                    textBox.Focus();
                    textBox.SelectAll();
                }
            }
        }

        private void TextBlock_OnMouseMove(object sender, MouseEventArgs e)
        {
            if (_captured)
            {
                var mouseX = e.GetPosition(this).X;
                var delta = mouseX - _mouseXStart;

                if (Math.Abs(delta) > SystemParameters.MinimumHorizontalDragDistance)
                {
                    if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
                    {
                        _multiplier = 0.001;
                    }
                    else if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
                    {
                        _multiplier = 0.1;
                    }
                    else
                    {
                        _multiplier = 0.01;
                    }

                    var newValue = _originalValue + (delta * _multiplier * Multiplier);

                    Value = newValue.ToString("0.#####");
                    _valueChanged = true;
                }
            }
        }

        #endregion

        #region FrameworkElement Inherited Members

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (GetTemplateChild("PART_textBlock") is TextBlock textBlock)
            {
                textBlock.MouseLeftButtonDown += TextBlock_OnMouseLeftButtonDown;
                textBlock.MouseLeftButtonUp += TextBlock_OnMouseLeftButtonUp;
                textBlock.MouseMove += TextBlock_OnMouseMove;
            }
        }

        #endregion
    }
}
