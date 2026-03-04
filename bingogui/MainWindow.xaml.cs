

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
using System.IO;

namespace bingogui
{
   
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }

        private TextBox[,] mezok = new TextBox[5, 5];
        private Random rnd = new Random();

        private void btnGeneral_Click(object sender, RoutedEventArgs e)
        {
            GridBingo.Children.Clear();

            for (int oszlop = 0; oszlop < 5; oszlop++)
            {
                int min = oszlop * 15 + 1;
                List<int> sorsolhato = Enumerable.Range(min, 15).OrderBy(x => rnd.Next()).ToList();

                for (int sor = 0; sor < 5; sor++)
                {
                    TextBox tb = new TextBox
                    {
                        Width = 40,
                        Height = 40,
                        Margin = new Thickness(2),
                        HorizontalContentAlignment = HorizontalAlignment.Center,
                        VerticalContentAlignment = VerticalAlignment.Center
                    };

                    if (sor == 2 && oszlop == 2)
                    {
                        tb.Text = "X";
                        tb.IsReadOnly = true;
                    }
                    else
                    {
                        tb.Text = sorsolhato[sor].ToString();
                    }

                    mezok[sor, oszlop] = tb;
                    GridBingo.Children.Add(tb);
                }
            }
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<string> fajlTartalom = new List<string>();

                for (int i = 0; i < 5; i++)
                {
                    string[] sorTomb = new string[5];
                    for (int j = 0; j < 5; j++)
                    {
                        sorTomb[j] = mezok[i, j].Text;
                    }
                    fajlTartalom.Add(string.Join(";", sorTomb));
                }

                File.WriteAllLines(txtFajlnev.Text, fajlTartalom);
                MessageBox.Show($"A kártya mentve: {txtFajlnev.Text}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a mentés során: " + ex.Message);
            }
        }
    }
}