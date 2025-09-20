using MentorMatchWPF.Services;
using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace MentorMatchWPF.Stranici
{
    public partial class RegStudentPage : Page
    {
        private readonly ApiService _apiService = new ApiService();

        public RegStudentPage()
        {
            InitializeComponent();
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(LoginTextBox.Text) ||
                string.IsNullOrWhiteSpace(PasswordBox.Password) ||
                GroupComboBox.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var request = new RegisterStudentRequest
                {
                    FirstName = FirstNameTextBox.Text.Trim(),
                    LastName = LastNameTextBox.Text.Trim(),
                    Email = LoginTextBox.Text.Trim(),
                    Password = PasswordBox.Password.Trim(),
                    Group = (GroupComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "",
                    Year = 1
                };

                var response = await _apiService.RegisterStudentAsync(request);

                if (response.IsSuccess && response.Data?.status == true)
                {
                    MessageBox.Show($"Регистрация успешна!\nID студента: {response.Data.studentId}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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

        private void PhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*",
                Title = "Выберите фото профиля"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                // Загружаем изображение
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(openFileDialog.FileName);
                bitmap.EndInit();

                ProfileImage.Source = bitmap;
                PhotoBorder.Visibility = Visibility.Visible;

                // Меняем текст кнопки
                PhotoButton.Content = "Изменить фото";
            }
        }
    }
}