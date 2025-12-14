using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace stamps
{
    public static class DataValidator
    {
        // Валидация данных марки
        public static ValidationResult ValidateStamp(Stamp stamp)
        {
            var result = new ValidationResult { IsValid = true };

            // Проверка каталожного номера
            if (string.IsNullOrWhiteSpace(stamp.CatalogNumber))
            {
                result.IsValid = false;
                result.Errors.Add("❌ Каталожный номер является обязательным полем");
            }
            else if (stamp.CatalogNumber.Length > 50)
            {
                result.IsValid = false;
                result.Errors.Add("❌ Каталожный номер не может превышать 50 символов");
            }

            // Проверка года выпуска
            if (stamp.YearOfIssue.HasValue)
            {
                if (stamp.YearOfIssue < 1800 || stamp.YearOfIssue > DateTime.Now.Year)
                {
                    result.IsValid = false;
                    result.Errors.Add($"❌ Год выпуска должен быть между 1800 и {DateTime.Now.Year}");
                }
            }

            // Проверка цены
            if (stamp.Price.HasValue && stamp.Price < 0)
            {
                result.IsValid = false;
                result.Errors.Add("❌ Цена не может быть отрицательной");
            }

            // Проверка размеров
            if (!string.IsNullOrEmpty(stamp.Width) && !IsValidDimension(stamp.Width))
            {
                result.IsValid = false;
                result.Errors.Add("❌ Некорректный формат ширины");
            }

            if (stamp.Height.HasValue && stamp.Height <= 0)
            {
                result.IsValid = false;
                result.Errors.Add("❌ Высота должна быть положительным числом");
            }

            return result;
        }

        // Валидация местоположения
        public static ValidationResult ValidateLocation(int pageNumber, string position)
        {
            var result = new ValidationResult { IsValid = true };

            if (pageNumber < 1 || pageNumber > 1000)
            {
                result.IsValid = false;
                result.Errors.Add("❌ Номер страницы должен быть от 1 до 1000");
            }

            if (!string.IsNullOrEmpty(position) && !Regex.IsMatch(position, @"^[A-Z][1-4]$"))
            {
                result.IsValid = false;
                result.Errors.Add("❌ Позиция должна быть в формате: A1, B2, C3, D4");
            }

            return result;
        }

        // Валидация темы
        public static ValidationResult ValidateTheme(string themeName)
        {
            var result = new ValidationResult { IsValid = true };

            if (string.IsNullOrWhiteSpace(themeName))
            {
                result.IsValid = false;
                result.Errors.Add("❌ Название темы не может быть пустым");
            }
            else if (themeName.Length > 100)
            {
                result.IsValid = false;
                result.Errors.Add("❌ Название темы не может превышать 100 символов");
            }

            return result;
        }

        // Валидация страны
        public static ValidationResult ValidateCountry(string countryName)
        {
            var result = new ValidationResult { IsValid = true };

            if (string.IsNullOrWhiteSpace(countryName))
            {
                result.IsValid = false;
                result.Errors.Add("❌ Название страны не может быть пустым");
            }
            else if (countryName.Length > 100)
            {
                result.IsValid = false;
                result.Errors.Add("❌ Название страны не может превышать 100 символов");
            }

            return result;
        }

        private static bool IsValidDimension(string dimension)
        {
            return decimal.TryParse(dimension, out decimal value) && value > 0;
        }

        // Валидация в реальном времени для TextBox
        public static void SetupRealTimeValidation(TextBox textBox, string fieldType)
        {
            textBox.TextChanged += (sender, e) =>
            {
                var textbox = sender as TextBox;
                if (textbox == null) return;

                string text = textbox.Text.Trim();
                bool isValid = true;

                switch (fieldType)
                {
                    case "catalog_number":
                        isValid = !string.IsNullOrEmpty(text) && text.Length <= 50;
                        break;
                    case "year":
                        if (!string.IsNullOrEmpty(text))
                        {
                            isValid = int.TryParse(text, out int year) &&
                                     year >= 1800 && year <= DateTime.Now.Year;
                        }
                        break;
                    case "price":
                        if (!string.IsNullOrEmpty(text))
                        {
                            isValid = decimal.TryParse(text, out decimal price) && price >= 0;
                        }
                        break;
                    case "page_number":
                        if (!string.IsNullOrEmpty(text))
                        {
                            isValid = int.TryParse(text, out int page) && page >= 1 && page <= 1000;
                        }
                        break;
                }

                textbox.BackColor = isValid ? Color.White : Color.LightPink;
            };
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public string GetErrorMessage()
        {
            return "Обнаружены ошибки:\n" + string.Join("\n", Errors);
        }
    }
}