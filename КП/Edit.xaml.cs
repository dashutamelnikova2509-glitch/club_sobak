using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace КП
{
    public partial class Edit : Window
    {
        public Dictionary<string, string> Values { get; private set; } = new Dictionary<string, string>();

        public Edit(string title, Dictionary<string, string> fields)
        {
            InitializeComponent();
            TbTitle.Text = title;

            foreach (var field in fields)
            {
                var label = new TextBlock { Text = field.Key, Margin = new Thickness(0, 5, 0, 2), FontWeight = FontWeights.SemiBold };
                var textBox = new TextBox { Text = field.Value, Tag = field.Key, Style = (Style)FindResource("InputBox") };

                if (field.Key.ToLower().Contains("kod"))
                {
                    label.Visibility = Visibility.Collapsed;
                    textBox.Visibility = Visibility.Collapsed;
                }

                FieldsPanel.Children.Add(label);
                FieldsPanel.Children.Add(textBox);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            Values.Clear();
            foreach (var child in FieldsPanel.Children)
            {
                if (child is TextBox tb)
                {
                    Values.Add(tb.Tag.ToString(), tb.Text.Trim());
                }
            }
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}