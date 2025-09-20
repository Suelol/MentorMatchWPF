using MentorMatchWPF.Stranici;
using System.Windows.Controls;
using MentorMatchWPF.Stranici;

namespace MentorMatchWPF.Stranici
{
    public partial class WelcomePage : Page
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            // Переход на страницу регистрации (RegPage) — как временная заглушка
            NavigationService?.Navigate(new RegPage());
        }

        private void RegisterButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            // Переход на страницу регистрации
            NavigationService?.Navigate(new RegPage());
        }
    }
}