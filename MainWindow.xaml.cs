using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace Calculator
{
    public partial class MainWindow : Window
    {
        // Переменные для хранения чисел и операции
        private double firstNumber = 0;
        private double secondNumber = 0;
        private string operation = "";
        private bool isNewNumber = true;
        private bool isEngineeringMode = false;

        // Конструктор окна
        public MainWindow()
        {
            InitializeComponent();
            // Форма появляется в центре экрана
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        // Обработчик нажатия на цифры
        private void Number_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                string number = button.Content.ToString();
                
                // Если это новое число, заменяем текст
                if (isNewNumber)
                {
                    DisplayTextBox.Text = number;
                    isNewNumber = false;
                }
                else
                {
                    // Иначе добавляем цифру к существующему числу
                    if (DisplayTextBox.Text == "0")
                        DisplayTextBox.Text = number;
                    else
                        DisplayTextBox.Text += number;
                }
            }
        }

        // Обработчик нажатия на запятую
        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            if (isNewNumber)
            {
                DisplayTextBox.Text = "0,";
                isNewNumber = false;
            }
            else if (!DisplayTextBox.Text.Contains(","))
            {
                DisplayTextBox.Text += ",";
            }
        }

        // Обработчик нажатия на операцию (+, -, *, /)
        private void Operation_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                // Если уже была операция, вычисляем результат
                if (!isNewNumber && operation != "")
                {
                    Calculate();
                }

                // Сохраняем первое число и операцию
                firstNumber = ParseNumber(DisplayTextBox.Text);
                operation = button.Tag.ToString();
                isNewNumber = true;
            }
        }

        // Обработчик нажатия на инженерные операции
        private void EngineeringOperation_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, что мы в инженерном режиме
            if (!isEngineeringMode)
            {
                return;
            }

            Button button = sender as Button;
            if (button != null)
            {
                string operationType = button.Tag.ToString();
                double number = ParseNumber(DisplayTextBox.Text);
                double result = 0;

                try
                {
                    // Выполняем нужную операцию
                    if (operationType == "Square")
                    {
                        // Квадрат числа
                        result = number * number;
                    }
                    else if (operationType == "Sqrt")
                    {
                        // Квадратный корень
                        if (number < 0)
                        {
                            MessageBox.Show("Нельзя извлечь корень из отрицательного числа", "Ошибка");
                            return;
                        }
                        result = Math.Sqrt(number);
                    }
                    else if (operationType == "CubeRoot")
                    {
                        // Кубический корень
                        if (number < 0)
                        {
                            result = -Math.Pow(Math.Abs(number), 1.0 / 3.0);
                        }
                        else
                        {
                            result = Math.Pow(number, 1.0 / 3.0);
                        }
                    }
                    else if (operationType == "Reciprocal")
                    {
                        // Обратное значение (1/x)
                        if (number == 0)
                        {
                            MessageBox.Show("Деление на ноль невозможно", "Ошибка");
                            return;
                        }
                        result = 1.0 / number;
                    }
                    else if (operationType == "Power")
                    {
                        // Возведение в степень - нужно второе число
                        firstNumber = number;
                        operation = "Power";
                        isNewNumber = true;
                        return;
                    }
                    else if (operationType == "Factorial")
                    {
                        // Факториал - вычисляем в отдельном потоке
                        if (number < 0 || number != Math.Floor(number))
                        {
                            MessageBox.Show("Факториал можно вычислить только для целых неотрицательных чисел", "Ошибка");
                            return;
                        }
                        int n = (int)number;
                        if (n > 20)
                        {
                            MessageBox.Show("Число слишком большое для вычисления факториала", "Ошибка");
                            return;
                        }
                        
                        // Запускаем вычисление факториала в отдельном потоке
                        CalculateFactorialInThread(n);
                        return;
                    }

                    // Показываем результат
                    DisplayTextBox.Text = FormatNumber(result);
                    isNewNumber = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка");
                }
            }
        }

        // Вычисление факториала в отдельном потоке
        private void CalculateFactorialInThread(int n)
        {
            DisplayTextBox.Text = "Вычисление...";
            DisplayTextBox.IsEnabled = false;

            // Создаем новый поток для вычисления
            Thread thread = new Thread(() =>
            {
                try
                {
                    // Имитация длительной операции (2 секунды)
                    Thread.Sleep(2000);
                    
                    // Вычисляем факториал
                    long result = CalculateFactorial(n);
                    
                    // Обновляем интерфейс в главном потоке
                    Dispatcher.Invoke(() =>
                    {
                        DisplayTextBox.Text = FormatNumber(result);
                        FactorialTextBox.Text = "Факториал " + n + " = " + result;
                        FactorialTextBox.Visibility = Visibility.Visible;
                        DisplayTextBox.IsEnabled = true;
                        isNewNumber = true;
                    });
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() =>
                    {
                        MessageBox.Show(ex.Message, "Ошибка");
                        DisplayTextBox.Text = "0";
                        DisplayTextBox.IsEnabled = true;
                        isNewNumber = true;
                    });
                }
            });
            
            thread.IsBackground = true;
            thread.Start();
        }

        // Вычисление факториала
        private long CalculateFactorial(int n)
        {
            if (n == 0 || n == 1)
                return 1;
            
            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result = result * i;
            }
            return result;
        }

        // Обработчик нажатия на равно
        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            if (operation != "")
            {
                Calculate();
            }
        }

        // Вычисление результата операции
        private void Calculate()
        {
            try
            {
                secondNumber = ParseNumber(DisplayTextBox.Text);
                double result = 0;

                // Выполняем операцию в зависимости от типа
                if (operation == "Add")
                {
                    result = firstNumber + secondNumber;
                }
                else if (operation == "Subtract")
                {
                    result = firstNumber - secondNumber;
                }
                else if (operation == "Multiply")
                {
                    result = firstNumber * secondNumber;
                }
                else if (operation == "Divide")
                {
                    if (secondNumber == 0)
                    {
                        MessageBox.Show("Деление на ноль невозможно", "Ошибка");
                        Clear();
                        return;
                    }
                    result = firstNumber / secondNumber;
                }
                else if (operation == "Power")
                {
                    result = Math.Pow(firstNumber, secondNumber);
                }

                // Показываем результат
                DisplayTextBox.Text = FormatNumber(result);
                operation = "";
                isNewNumber = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
                Clear();
            }
        }

        // Очистка всего калькулятора
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Clear();
        }

        // Очистка только текущего ввода
        private void ClearEntry_Click(object sender, RoutedEventArgs e)
        {
            DisplayTextBox.Text = "0";
            isNewNumber = true;
        }

        // Удаление последнего символа
        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (DisplayTextBox.Text.Length > 1)
            {
                DisplayTextBox.Text = DisplayTextBox.Text.Substring(0, DisplayTextBox.Text.Length - 1);
            }
            else
            {
                DisplayTextBox.Text = "0";
                isNewNumber = true;
            }
        }

        // Изменение знака числа (+/-)
        private void ToggleSign_Click(object sender, RoutedEventArgs e)
        {
            string currentText = DisplayTextBox.Text;
            
            // Если текст пустой или равен "0", ничего не делаем
            if (string.IsNullOrEmpty(currentText) || currentText == "0" || currentText == "Ошибка")
            {
                return;
            }

            // Если число уже отрицательное (начинается с минуса), убираем минус
            if (currentText.StartsWith("-"))
            {
                DisplayTextBox.Text = currentText.Substring(1);
            }
            // Если число положительное, добавляем минус в начало
            else
            {
                DisplayTextBox.Text = "-" + currentText;
            }
        }

        // Полная очистка калькулятора
        private void Clear()
        {
            DisplayTextBox.Text = "0";
            firstNumber = 0;
            secondNumber = 0;
            operation = "";
            isNewNumber = true;
        }

        // Обработчик кнопки квадратного уравнения
        private void QuadraticEquation_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, что мы в инженерном режиме
            if (!isEngineeringMode)
            {
                return;
            }

            QuadraticEquationDialog dialog = new QuadraticEquationDialog();
            if (dialog.ShowDialog() == true)
            {
                string result = dialog.Result;
                DisplayTextBox.Text = result;
                isNewNumber = true;
            }
        }

        // Переключение на обычный режим
        private void MenuItemStandard_Click(object sender, RoutedEventArgs e)
        {
            isEngineeringMode = false;
            EngineeringPanel.Visibility = Visibility.Collapsed;
            FactorialTextBox.Visibility = Visibility.Collapsed;
            MenuItemStandard.IsChecked = true;
            MenuItemEngineering.IsChecked = false;
            Height = 326;
        }

        // Переключение на инженерный режим
        private void MenuItemEngineering_Click(object sender, RoutedEventArgs e)
        {
            isEngineeringMode = true;
            EngineeringPanel.Visibility = Visibility.Visible;
            MenuItemStandard.IsChecked = false;
            MenuItemEngineering.IsChecked = true;
            Height = 426;
        }

        // Выход из программы
        private void MenuItemExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Преобразование строки в число
        private double ParseNumber(string text)
        {
            // Заменяем запятую на точку для парсинга
            text = text.Replace(",", ".");
            double result;
            if (double.TryParse(text, System.Globalization.NumberStyles.Float, 
                System.Globalization.CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            return 0;
        }

        // Форматирование числа для отображения
        private string FormatNumber(double number)
        {
            if (double.IsInfinity(number) || double.IsNaN(number))
                return "Ошибка";
            
            // Форматируем число и заменяем точку на запятую
            string formatted = number.ToString("G15", System.Globalization.CultureInfo.InvariantCulture);
            return formatted.Replace(".", ",");
        }

        // Запрет ввода с клавиатуры
        private void DisplayTextBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            e.Handled = true;
        }

        // Запрет ввода с клавиатуры
        private void DisplayTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = true;
        }
    }
}
