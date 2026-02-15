using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Calculator
{
    public partial class QuadraticEquationDialog : Window
    {
        // Результат решения уравнения
        public string Result { get; private set; } = "";

        // Активное текстовое поле для ввода
        private TextBox activeTextBox;

        // Конструктор окна
        public QuadraticEquationDialog()
        {
            InitializeComponent();
            // По умолчанию активным является первое поле
            activeTextBox = TextBoxA;
            TextBoxA.Focus();
        }

        // Обработчик нажатия на кнопку "Решить"
        private void SolveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Получаем коэффициенты из текстовых полей
                double a = ParseDouble(TextBoxA.Text);
                double b = ParseDouble(TextBoxB.Text);
                double c = ParseDouble(TextBoxC.Text);

                // Проверяем, что коэффициент a не равен нулю
                if (a == 0)
                {
                    MessageBox.Show("Коэффициент 'a' не может быть равен нулю для квадратного уравнения.", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Решаем уравнение
                string solution = SolveQuadraticEquation(a, b, c);
                
                // Показываем результат
                ResultTextBox.Text = solution;
                Result = solution;
                
                // Меняем кнопку на "OK" после решения
                SolveButton.Content = "OK";
                SolveButton.Click -= SolveButton_Click;
                SolveButton.Click += OkButton_Click;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик нажатия на кнопку "OK"
        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        // Обработчик нажатия на кнопку "Отмена"
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Преобразование строки в число
        private double ParseDouble(string text)
        {
            // Заменяем запятую на точку
            text = text.Replace(",", ".");
            double result;
            if (double.TryParse(text, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            throw new ArgumentException("Неверное значение: " + text);
        }

        // Решение квадратного уравнения ax² + bx + c = 0
        private string SolveQuadraticEquation(double a, double b, double c)
        {
            // Вычисляем дискриминант
            double discriminant = b * b - 4 * a * c;
            
            // Формируем строку с уравнением
            string equation = "Уравнение: " + FormatNumber(a) + "x² + " + 
                             FormatNumber(b) + "x + " + FormatNumber(c) + " = 0\n\n";

            // Проверяем значение дискриминанта
            if (discriminant > 0)
            {
                // Два действительных корня
                double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                return equation + "Дискриминант: D = " + FormatNumber(discriminant) + " > 0\n" +
                       "Два корня:\n" +
                       "x₁ = " + FormatNumber(x1) + "\n" +
                       "x₂ = " + FormatNumber(x2);
            }
            else if (discriminant == 0)
            {
                // Один корень
                double x = -b / (2 * a);
                return equation + "Дискриминант: D = 0\n" +
                       "Один корень:\n" +
                       "x = " + FormatNumber(x);
            }
            else
            {
                // Два комплексных корня
                double realPart = -b / (2 * a);
                double imaginaryPart = Math.Sqrt(-discriminant) / (2 * a);
                return equation + "Дискриминант: D = " + FormatNumber(discriminant) + " < 0\n" +
                       "Два комплексных корня:\n" +
                       "x₁ = " + FormatNumber(realPart) + " + " + FormatNumber(imaginaryPart) + "i\n" +
                       "x₂ = " + FormatNumber(realPart) + " - " + FormatNumber(imaginaryPart) + "i";
            }
        }

        // Форматирование числа для отображения
        private string FormatNumber(double number)
        {
            if (double.IsInfinity(number) || double.IsNaN(number))
                return "Ошибка";
            
            // Форматируем число и заменяем точку на запятую
            string formatted = number.ToString("G10", System.Globalization.CultureInfo.InvariantCulture);
            return formatted.Replace(".", ",");
        }

        // Запрет ввода с клавиатуры
        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
        }

        // Запрет ввода с клавиатуры
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = true;
        }

        // Обработчик получения фокуса текстовым полем
        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            activeTextBox = sender as TextBox;
        }

        // Обработчик потери фокуса текстовым полем
        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            // Можно оставить пустым или добавить логику при необходимости
        }

        // Обработчик нажатия на цифровые кнопки
        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeTextBox == null) return;

            Button button = sender as Button;
            if (button != null)
            {
                string number = button.Content.ToString();
                
                if (string.IsNullOrEmpty(activeTextBox.Text) || activeTextBox.Text == "0")
                {
                    activeTextBox.Text = number;
                }
                else
                {
                    activeTextBox.Text += number;
                }
            }
        }

        // Обработчик нажатия на запятую
        private void DecimalButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeTextBox == null) return;

            if (string.IsNullOrEmpty(activeTextBox.Text))
            {
                activeTextBox.Text = "0,";
            }
            else if (!activeTextBox.Text.Contains(","))
            {
                activeTextBox.Text += ",";
            }
        }

        // Обработчик изменения знака
        private void ToggleSignButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeTextBox == null) return;

            string currentText = activeTextBox.Text;
            
            if (string.IsNullOrEmpty(currentText) || currentText == "0")
            {
                return;
            }

            if (currentText.StartsWith("-"))
            {
                activeTextBox.Text = currentText.Substring(1);
            }
            else
            {
                activeTextBox.Text = "-" + currentText;
            }
        }

        // Обработчик очистки активного поля
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeTextBox == null) return;
            activeTextBox.Text = "";
        }

        // Обработчик удаления последнего символа
        private void BackspaceButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeTextBox == null) return;

            if (activeTextBox.Text.Length > 0)
            {
                activeTextBox.Text = activeTextBox.Text.Substring(0, activeTextBox.Text.Length - 1);
            }
        }

        // Обработчик перехода к следующему полю
        private void NextFieldButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeTextBox == TextBoxA)
            {
                TextBoxB.Focus();
            }
            else if (activeTextBox == TextBoxB)
            {
                TextBoxC.Focus();
            }
            else if (activeTextBox == TextBoxC)
            {
                TextBoxA.Focus();
            }
        }
    }
}
