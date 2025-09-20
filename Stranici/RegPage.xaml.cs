using MentorMatchWPF.Stranici;
using System.Windows.Controls;
using MentorMatchWPF.Stranici;

namespace MentorMatchWPF.Stranici
{
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }

        private void RegisterAsStudent_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegStudentPage());
        }

        private void RegisterAsMentor_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService?.Navigate(new MentorRegistrationPage());
        }
    }
}