using System.Windows;
using Kanban.ViewModels;

namespace Kanban.Views
{
    /// <summary>
    /// LoginWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel LoginViewModel;
        public LoginWindow()
        {
            InitializeComponent();

            LoginViewModel = new LoginViewModel();
            LoginViewModel.LoginSuccess += OnLoginSuccess;
            LoginViewModel.RequestOpenRegister += OnRequestOpenRegister;

            DataContext = LoginViewModel;
        }

        private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
        {
            LoginViewModel.Password = PasswordInput.Password;
        }

        private void OnLoginSuccess()
        {
            MainWindow mainWindow = new MainWindow();
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            Close();
        }

        private void OnRequestOpenRegister()
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            registerWindow.ShowDialog();
        }
    }
}
