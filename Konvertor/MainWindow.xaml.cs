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
        }

        public void Button_Click(object sender, RoutedEventArgs e)
        {
            double toconv = 0;
            double result = 0;
            string restext;

            try { toconv = Convert.ToDouble(First.Text); }
            catch { restext = "Введите число"; }

            if (From.SelectedItem == null || To.SelectedItem == null)
            {
                restext = "Выберите единицу"; ;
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

            restext = result.ToString("F2");
            resultnum.Text = restext;
        }
    }
}
