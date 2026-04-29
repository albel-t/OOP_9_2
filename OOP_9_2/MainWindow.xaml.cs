using System;
using System.Windows;

namespace OOP_9_2
{
    // Абстрактный класс Function
    public abstract class Function
    {
        public abstract double Calc(double x);
        public abstract string GetInfo();
    }

    // Класс Line: y = ax + b
    public class Line : Function
    {
        public double a, b;

        public Line(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        public override double Calc(double x)
        {
            return a * x + b;
        }

        public override string GetInfo()
        {
            return $"y = {a}x + {b}";
        }
    }

    // Класс Kv: y = ax² + bx + c
    public class Kv : Function
    {
        public double a, b, c;

        public Kv(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public override double Calc(double x)
        {
            return a * x * x + b * x + c;
        }

        public override string GetInfo()
        {
            return $"y = {a}x² + {b}x + {c}";
        }
    }

    // Класс Hyperbola: y = k/x
    public class Hyperbola : Function
    {
        public double k;

        public Hyperbola(double k)
        {
            this.k = k;
        }

        public override double Calc(double x)
        {
            if (x == 0) return 0;
            return k / x;
        }

        public override string GetInfo()
        {
            return $"y = {k}/x";
        }
    }

    // Главное окно
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnRun_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int n = int.Parse(txtN.Text);
                double x = double.Parse(txtX.Text);

                // Создаем массив функций
                Function[] functions = new Function[n];

                // Заполняем массив разными функциями
                functions[0] = new Line(2, 3);
                if (n > 1) functions[1] = new Kv(1, -2, 1);
                if (n > 2) functions[2] = new Hyperbola(5);

                // Для остальных функций создаем случайные
                Random rand = new Random();
                for (int i = 3; i < n; i++)
                {
                    int type = rand.Next(0, 3);
                    if (type == 0)
                        functions[i] = new Line(rand.Next(1, 10), rand.Next(1, 10));
                    else if (type == 1)
                        functions[i] = new Kv(rand.Next(1, 5), rand.Next(1, 10), rand.Next(1, 10));
                    else
                        functions[i] = new Hyperbola(rand.Next(1, 10));
                }

                // Очищаем списки
                listFunctions.Items.Clear();
                listResults.Items.Clear();

                // Выводим информацию о функциях и их значениях
                for (int i = 0; i < n; i++)
                {
                    listFunctions.Items.Add($"Функция {i + 1}: {functions[i].GetInfo()}");
                    double result = functions[i].Calc(x);
                    listResults.Items.Add($"f{i + 1}({x}) = {result}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}