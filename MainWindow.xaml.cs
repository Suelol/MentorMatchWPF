using MentorMatchWPF.Stranici;
using System.Windows;

namespace MentorMatchWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Загружаем стартовую страницу — WelcomePage
            MainFrame.Navigate(new WelcomePage());
        }
    }
}