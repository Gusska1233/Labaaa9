using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Laba9_with6laba
{
    public partial class MainWindow : Window
    {
        private QuadraticEquation _eq1;
        private QuadraticEquation _eq2;

        public MainWindow()
        {
            InitializeComponent();

            TitleText.Text = "Лабораторная работа №9";

        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double a1 = GetCoefficient(txtA1, "a₁");
                double b1 = GetCoefficient(txtB1, "b₁");
                double c1 = GetCoefficient(txtC1, "c₁");

                double a2 = GetCoefficient(txtA2, "a₂");
                double b2 = GetCoefficient(txtB2, "b₂");
                double c2 = GetCoefficient(txtC2, "c₂");

                _eq1 = new QuadraticEquation(a1, b1, c1);
                _eq2 = new QuadraticEquation(a2, b2, c2);

                txtResult1.Text = FormatEquationResult(_eq1, 1);
                txtResult2.Text = FormatEquationResult(_eq2, 2);
                txtOperations.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, 
                    "Ошибка ввода", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtA1.Clear();
            txtB1.Clear();
            txtC1.Clear();
            txtA2.Clear();
            txtB2.Clear();
            txtC2.Clear();
            txtResult1.Clear();
            txtResult2.Clear();
            txtOperations.Clear();
            _eq1 = null;
            _eq2 = null;
        }

        private void BtnIncrement_Click(object sender, RoutedEventArgs e)
        {

            if (!CheckEquationsCreated())
            {
                return;
            }
            _eq1++;
            _eq2++;

            txtOperations.Text = "УНАРНЫЕ ОПЕРАЦИИ (++)\n Уравнение 1++:\n";
            txtOperations.Text += FormatEquationShort(_eq1);
            txtOperations.Text += "Уравнение 2++:\n";
            txtOperations.Text += FormatEquationShort(_eq2);

            txtResult1.Text = FormatEquationResult(_eq1, 1);
            txtResult2.Text = FormatEquationResult(_eq2, 2);
        }

        
        private void BtnDecrement_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEquationsCreated())
            {
                return;
            }
            _eq1--;
            _eq2--;

            txtOperations.Text = "УНАРНЫЕ ОПЕРАЦИИ (--)\n Уравнение 1--:\n";
            txtOperations.Text += FormatEquationShort(_eq1);
            txtOperations.Text += "Уравнение 2--:\n";
            txtOperations.Text += FormatEquationShort(_eq2);

            
            txtResult1.Text = FormatEquationResult(_eq1, 1);
            txtResult2.Text = FormatEquationResult(_eq2, 2);
        }

        
        private void BtnCompare_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEquationsCreated()) return;

            txtOperations.Text = "СРАВНЕНИЕ УРАВНЕНИЙ\n";
            txtOperations.Text += $"Уравнение 1: {_eq1}\n";
            txtOperations.Text += $"Уравнение 2: {_eq2}\n";

            txtOperations.Text += $"eq1 == eq2? {(_eq1 == _eq2)}\n";
            txtOperations.Text += $"eq1 != eq2? {(_eq1 != _eq2)}\n";

           
            double disc1 = _eq1;           
            bool hasRoots1 = (bool)_eq1;   

            double disc2 = _eq2;
            bool hasRoots2 = (bool)_eq2;

            txtOperations.Text += "ОПЕРАЦИИ ПРИВЕДЕНИЯ\n";
            txtOperations.Text += $"eq1 - дискриминант: {disc1:F2}," +
                $" есть корни: {hasRoots1}\n";
            txtOperations.Text += $"eq2 - дискриминант: {disc2:F2}," +
                $" есть корни: {hasRoots2}\n";
        }

        private double GetCoefficient(TextBox textBox, string name)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                throw new Exception($"Коэффициент {name} не может быть пустым!");
            }

            if (!double.TryParse(textBox.Text, out double result))
            {
                throw new Exception($"Коэффициент {name} должен быть числом!");
            }

            return result;
        }

        private bool CheckEquationsCreated()
        {
            if (_eq1 == null || _eq2 == null)
            {
                MessageBox.Show("Сначала вычислите уравнения " +
                    "(нажмите 'Вычислить')!",
                    "Нет данных", MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private string FormatEquationResult(QuadraticEquation eq, int number)
        {
            string result = $"Уравнение {number}: {eq}\r\n";
            result += $"Дискриминант: D = {eq.GetDiscriminant():F2}\n";

            double[] roots = eq.GetRoots();

            if (roots.Length == 0)
            {
                result += "Корней нет (D < 0)";
            }
            else if (roots.Length == 1)
            {
                result += $"Один корень: x = {roots[0]:F3}";
            }
            else
            {
                result += $"Два корня: x1 = {roots[0]:F3}," +
                    $" x2 = {roots[1]:F3}";
            }

            return result;
        }

        private string FormatEquationShort(QuadraticEquation eq)
        {
            return $"{eq} - D = {eq.GetDiscriminant():F2}";
        }
    }
}