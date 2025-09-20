using MentorMatchWPF.Services;
using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace MentorMatchWPF.Stranici
{
    public partial class MentorRegistrationPage : Page
    {
        private readonly ApiService _apiService = new ApiService();

        public MentorRegistrationPage()
        {
            InitializeComponent();
        }

        private void PhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*",
                Title = "Выберите фото профиля"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(openFileDialog.FileName);
                    bitmap.EndInit();

                    ProfileImage.Source = bitmap;
                    PhotoBorder.Visibility = Visibility.Visible;
                    PhotoButton.Content = "Изменить фото";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация полей
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(BioTextBox.Text) ||
                string.IsNullOrWhiteSpace(EmailTextBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                string.IsNullOrWhiteSpace(YearTextBox.Text) ||
                string.IsNullOrWhiteSpace(GroupTextBox.Text) ||
                DirectionComboBox.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка года обучения
            if (!int.TryParse(YearTextBox.Text, out int year) || year < 1 || year > 6)
            {
                MessageBox.Show("Пожалуйста, введите корректный год обучения (1-6).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получение ID направления из ComboBox
            var directionItem = DirectionComboBox.SelectedItem as ComboBoxItem;
            if (directionItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите направление.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Извлекаем ID направления из текста (формат: "ID - Название")
            var directionText = directionItem.Content.ToString();
            if (!int.TryParse(directionText.Split('-')[0].Trim(), out int directionId))
            {
                MessageBox.Show("Ошибка определения направления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var request = new RegisterCoachRequest
                {
                    FirstName = FirstNameTextBox.Text.Trim(),
                    LastName = LastNameTextBox.Text.Trim(),
                    Email = EmailTextBox.Text.Trim(),
                    Password = PasswordBox.Password.Trim(),
                    Bio = BioTextBox.Text.Trim(),
                    Year = year,
                    Group = GroupTextBox.Text.Trim(),
                    DirectionId = directionId
                };

                var response = await _apiService.RegisterCoachAsync(request);

                if (response.IsSuccess && response.Data?.status == true)
                {
                    MessageBox.Show($"Регистрация успешна!\nID ментора: {response.Data.coachId}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Переход на страницу приветствия или личный кабинет
                    NavigationService?.Navigate(new Uri("/Stranici/WelcomePage.xaml", UriKind.Relative));
                }
                else
                {
                    string error = response.ErrorMessage ?? "Неизвестная ошибка сервера";
                    MessageBox.Show($"Ошибка регистрации:\n{error}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}