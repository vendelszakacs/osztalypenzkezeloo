using System.Collections.ObjectModel;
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

namespace osztalypenzkezeloo
{
	public class Befizetes
	{
		public string Nev { get; set; }
		public int Osszeg { get; set; }
		public override string ToString()
		{
			return $"{Nev} – {Osszeg} Ft";
		}
	}

	public partial class MainWindow : Window
	{
		private ObservableCollection<Befizetes> _befizetesek = new ObservableCollection<Befizetes>();

		public MainWindow()
		{
			InitializeComponent();
			BefizetesekListBox.ItemsSource = _befizetesek;
		}

		private void OsszesenSzamolas()
		{
			int osszesen = _befizetesek.Sum(b => b.Osszeg);

			OsszesenTextBlock.Text = $"Összesen: {osszesen} Ft";
		}

		private void Hozzaadas_Click(object sender, RoutedEventArgs e)
		{
			string nev = NevTextBox.Text.Trim();

			if (string.IsNullOrEmpty(nev))
			{
				MessageBox.Show("Kérlek adj meg egy diák nevet!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			if (!int.TryParse(OsszegTextBox.Text, out int osszeg) || osszeg <= 0)
			{
				MessageBox.Show("Kérlek adj meg egy érvényes pozitív összeget!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			_befizetesek.Add(new Befizetes { Nev = nev, Osszeg = osszeg });
			CETorles_Click(null, null);
			OsszesenSzamolas();
		}


		private void CETorles_Click(object sender, RoutedEventArgs e)
		{
			NevTextBox.Clear();
			OsszegTextBox.Clear();
			NevTextBox.Focus();
		}

		private void CTorles_Click(object sender, RoutedEventArgs e)
		{
			if (MessageBox.Show("Biztosan törölni szeretnéd az összes befizetést?", "Megerősítés",
								MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				_befizetesek.Clear();
				OsszesenSzamolas();
			}
		}
		private void KijeloltTorlese_Click(object sender, RoutedEventArgs e)
		{
			if (BefizetesekListBox.SelectedItem is Befizetes kijeloltBefizetes)
			{
				_befizetesek.Remove(kijeloltBefizetes);
				OsszesenSzamolas();
			}
			else
			{
				MessageBox.Show("Kérlek válassz ki egy diákot a listából a törléshez!");
			}
		}
	}
}
