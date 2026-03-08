using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DitchCode.MudClient.Components
{
    /// <summary>
    /// Interaction logic for MudTextControl.xaml
    /// </summary>
    public partial class MudTextControl : UserControl
    {
        public MudTextControl()
        {
            InitializeComponent();
        }

        private void SetStyledText(RichTextBox richTextBox, params (string text, Color color, string fontFamily)[] spans)
        {
            richTextBox.Document.Blocks.Clear();
            var paragraph = new Paragraph();
            foreach (var span in spans)
            {
                paragraph.Inlines.Add(new Run(span.text) { Foreground = new SolidColorBrush(span.color), FontFamily = new FontFamily(span.fontFamily) });
            }
            richTextBox.Document.Blocks.Add(paragraph);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            SetStyledText(MudText,
                ("Hello ", Colors.Black, "Centaur"),
                ("World", Colors.Red, "Bauhaus 93"),
                ("!", Colors.Blue, "Goudy Stout"));
        }
    }
}
