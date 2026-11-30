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

namespace Treygolnik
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

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
             double a = double.Parse(txtA.Text);
             double b = double.Parse(txtB.Text);
             double c = double.Parse(txtC.Text);

                if (a <= 0 || b <= 0 || c < 0)
                {
                    MessageBox.Show("Проверьте введённые данные");
                    return;
                }

                if (a > 0 && b > 0 && c > 0 && a + b > c && a + c > b && b + c > a)
            {
                txtResult.Text = "Результат: Существует";
            }
            else
            {
                double K = (a + b) * c;
                txtResult.Text = "Результат: K = " + K;
            }

                if (c == 0)
                {
                    MessageBox.Show(
                        "Невозможно вычислить K: c равно нулю!");
                    return;
                }



            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные числовые значения!");
            }
        }
    }
}
