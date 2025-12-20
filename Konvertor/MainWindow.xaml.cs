using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Konvertor
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Fmil.Visibility = Visibility.Collapsed;
            Fsan.Visibility = Visibility.Collapsed;
            Fmet.Visibility = Visibility.Collapsed;
            Fkil.Visibility = Visibility.Collapsed;
            Fdum.Visibility = Visibility.Collapsed;
            Ffut.Visibility = Visibility.Collapsed;

            Tmil.Visibility = Visibility.Collapsed;
            Tsan.Visibility = Visibility.Collapsed;
            Tmet.Visibility = Visibility.Collapsed;
            Tkil.Visibility = Visibility.Collapsed;
            Tdum.Visibility = Visibility.Collapsed;
            Tfut.Visibility = Visibility.Collapsed;

            Fcel.Visibility = Visibility.Collapsed;
            Ffar.Visibility = Visibility.Collapsed;
            Fkel.Visibility = Visibility.Collapsed;

            Tcel.Visibility = Visibility.Collapsed;
            Tfar.Visibility = Visibility.Collapsed;
            Tkel.Visibility = Visibility.Collapsed;
            resultnum.Text = "Выберите величину";
        }

        public void Button_Click(object sender, RoutedEventArgs e)
        {
            double toconv = 0;
            double result = 0;
            string restext;

            try { toconv = Convert.ToDouble(First.Text); }
            catch { resultnum.Text = "Введите число"; }

            if (From.SelectedItem == null || To.SelectedItem == null)
            {
                resultnum.Text = "Выберите единицу";
            }

            double inM = 0;
            if (From.SelectedItem == Fmil) inM = toconv / 1000;
            if (From.SelectedItem == Fsan) inM = toconv / 100;
            if (From.SelectedItem == Fmet) inM = toconv;
            if (From.SelectedItem == Fkil) inM = toconv * 1000;
            if (From.SelectedItem == Fdum) inM = toconv * 0.0254;
            if (From.SelectedItem == Ffut) inM = toconv * 0.3048;

            if (To.SelectedItem == Tmil) result = inM * 1000;
            if (To.SelectedItem == Tsan) result = inM * 100;
            if (To.SelectedItem == Tmet) result = inM;
            if (To.SelectedItem == Tkil) result = inM / 1000;
            if (To.SelectedItem == Tdum) result = inM / 0.0254;
            if (To.SelectedItem == Tfut) result = inM / 0.3048;


            double inC = 0;
            if (From.SelectedItem == Fcel) inC = toconv;
            if (From.SelectedItem == Ffar) inC = (toconv - 32) / 1.8;
            if (From.SelectedItem == Fkel) inC = toconv - 273.15;

            if (To.SelectedItem == Tcel) result = inC;
            if (To.SelectedItem == Tfar) result = inC * 1.8 + 32;
            if (To.SelectedItem == Tkel) result = inC + 273.15;

            restext = result.ToString("F2");
            resultnum.Text = restext;
        }

        private void SwToDis_Checked(object sender, RoutedEventArgs e)
        {
            Fmil.Visibility = Visibility.Visible;
            Fsan.Visibility = Visibility.Visible;
            Fmet.Visibility = Visibility.Visible;
            Fkil.Visibility = Visibility.Visible;
            Fdum.Visibility = Visibility.Visible;
            Ffut.Visibility = Visibility.Visible;

            Tmil.Visibility = Visibility.Visible;
            Tsan.Visibility = Visibility.Visible;
            Tmet.Visibility = Visibility.Visible;
            Tkil.Visibility = Visibility.Visible;
            Tdum.Visibility = Visibility.Visible;
            Tfut.Visibility = Visibility.Visible;

            Fcel.Visibility = Visibility.Collapsed;
            Ffar.Visibility = Visibility.Collapsed;
            Fkel.Visibility = Visibility.Collapsed;

            Tcel.Visibility = Visibility.Collapsed;
            Tfar.Visibility = Visibility.Collapsed;
            Tkel.Visibility = Visibility.Collapsed;
        }

        private void SwToTem_Checked(object sender, RoutedEventArgs e)
        {
            Fmil.Visibility = Visibility.Collapsed;
            Fsan.Visibility = Visibility.Collapsed;
            Fmet.Visibility = Visibility.Collapsed;
            Fkil.Visibility = Visibility.Collapsed;
            Fdum.Visibility = Visibility.Collapsed;
            Ffut.Visibility = Visibility.Collapsed;

            Tmil.Visibility = Visibility.Collapsed;
            Tsan.Visibility = Visibility.Collapsed;
            Tmet.Visibility = Visibility.Collapsed;
            Tkil.Visibility = Visibility.Collapsed;
            Tdum.Visibility = Visibility.Collapsed;
            Tfut.Visibility = Visibility.Collapsed;

            Fcel.Visibility = Visibility.Visible;
            Ffar.Visibility = Visibility.Visible;
            Fkel.Visibility = Visibility.Visible;

            Tcel.Visibility = Visibility.Visible;
            Tfar.Visibility = Visibility.Visible;
            Tkel.Visibility = Visibility.Visible;
        }
    }
}
