using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MSSS_Galileo_Satelite_Data_Processor.UserControls
{
	/// <summary>
	/// Interaction logic for NumericControl.xaml
	/// </summary>
	public partial class NumericControl : UserControl, INotifyPropertyChanged
    {
		public NumericControl()
		{
			InitializeComponent();
			Value = 0;
			DataContext = this;
		}
		public string Text
		{
			get => Value.ToString();
			set
			{
				if (value == null) 
					return;

				if (int.TryParse(value, out var result))
				{
					Value = result;
					OnPropertyChanged();
				}
			}
		}
		private int _value;
		public int Value
		{
			get => _value;
			set { _value = value; OnPropertyChanged("Text"); }
		}
		private void Up_Click(object sender, RoutedEventArgs e)
		{
			Value++;
		}

		private void Down_Click(object sender, RoutedEventArgs e)
		{
			Value--;
		}

		public event PropertyChangedEventHandler? PropertyChanged;
		protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}