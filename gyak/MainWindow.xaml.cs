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

namespace gyak
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

		private void slider1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			if (sliderValueText != null)
			{
                sliderValueText.Text = $"Érték: {(int)e.NewValue}";
			}
		}

		private void button1_Click(object sender, RoutedEventArgs e)
		{
			if(progressBar1.Value < progressBar1.Maximum)
			{
				progressBar1.Value += 1;
			}
		}

		private void datePicker1_SelectedDateChange(object sender, SelectionChangedEventArgs e)
		{
			if (datePicker1.SelectedDate.HasValue)
			{
				selectDateText.Text = $"Kiválasztott dátum: {datePicker1.SelectedDate.Value.ToShortDateString()}";
			}
		}

		private void treeView1_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
		{
			if (treeView1.SelectedItem is TreeViewItem item)
			{
				MessageBox.Show($"Kiválasztott elem: {item.Header}");
			}
		}
	}
}