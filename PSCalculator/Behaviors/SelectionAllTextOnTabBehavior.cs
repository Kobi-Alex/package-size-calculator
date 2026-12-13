using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PSCalculator.Behaviors
{
    /// <summary>
    /// Provides an attached behavior for TextBox controls 
    /// that selects all text when the TextBox gains keyboard focus via the Tab key.
    /// </summary>
    internal class SelectionAllTextOnTabBehavior
    {
        public static readonly DependencyProperty SelectAllOnTabProperty = 
            DependencyProperty.RegisterAttached("SelectAllOnTab",typeof(bool), typeof(SelectionAllTextOnTabBehavior),
                new UIPropertyMetadata(false, OnSelectAllOnTabChanged));

        public static void SetSelectAllOnTab(DependencyObject d, bool v)
            => d.SetValue(SelectAllOnTabProperty, v);

        public static bool GetSelectAllOnTab(DependencyObject d)
            => (bool)d.GetValue(SelectAllOnTabProperty);

        private static void OnSelectAllOnTabChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not TextBox tb)
            {
                return;
            }

            if ((bool)e.NewValue)
            { 
                tb.GotKeyboardFocus += OnGotKeyboardFocus;           
            }
            else
            {
                tb.GotKeyboardFocus -= OnGotKeyboardFocus;
            }
        }

        private static void OnGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.Tab) &&
                sender is TextBox tb && !tb.IsReadOnly)
                tb.SelectAll();
        }
    }
}