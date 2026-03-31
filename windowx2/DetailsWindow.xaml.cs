using System.Windows;

namespace windowx2
{
    public partial class DetailsWindow : Window
    {
        public DetailsWindow(string details)
        {
            InitializeComponent();
            DetailsTextBox.Text = details;
        }
    }
}