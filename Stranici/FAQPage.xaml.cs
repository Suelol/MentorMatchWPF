using System.Windows;
using System.Windows.Controls;

namespace MentorMatchWPF.Stranici
{
    public partial class FAQPage : Page
    {
        public FAQPage()
        {
            InitializeComponent();
        }

        private void ToggleButton1_Click(object sender, RoutedEventArgs e)
        {
            ToggleQuestion(Answer1, Question1, 300);
        }

        private void ToggleButton2_Click(object sender, RoutedEventArgs e)
        {
            ToggleQuestion(Answer2, Question2, 300);
        }

        private void ToggleButton3_Click(object sender, RoutedEventArgs e)
        {
            ToggleQuestion(Answer3, Question3, 300);
        }

        private void ToggleQuestion(Border answer, Border question, int expandedHeight)
        {
            if (answer.Visibility == Visibility.Collapsed)
            {
                // Открываем ответ
                answer.Visibility = Visibility.Visible;
                question.Height = expandedHeight;
            }
            else
            {
                // Закрываем ответ
                answer.Visibility = Visibility.Collapsed;
                question.Height = 122;
            }
        }
    }
}