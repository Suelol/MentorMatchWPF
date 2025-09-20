using System.Windows;
using System.Windows.Controls;

namespace MentorMatchWPF.Stranici
{
    public partial class TestPage : Page
    {
        private int currentQuestion = 3;
        private int totalQuestions = 10;

        public TestPage()
        {
            InitializeComponent();
            UpdateProgress();
        }

        private void UpdateProgress()
        {
            ProgressText.Text = $"{currentQuestion}/{totalQuestions}";
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuestion < totalQuestions)
            {
                currentQuestion++;
                UpdateProgress();
                // Здесь можно загрузить следующий вопрос
            }
            else
            {
                // Завершение теста - переход на страницу результатов
                NavigationService?.Navigate(new ResultsPage());
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuestion > 1)
            {
                currentQuestion--;
                UpdateProgress();
                // Здесь можно загрузить предыдущий вопрос
            }
        }
    }
}