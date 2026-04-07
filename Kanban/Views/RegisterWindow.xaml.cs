using System.Windows;
using Kanban.ViewModels;

namespace Kanban.Views
{
    /// <summary>
    /// RegiserWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class RegisterWindow : Window
    {
        private readonly RegisterViewModel RegisterViewModel;
        public RegisterWindow()
        {
            InitializeComponent();

            RegisterViewModel = new RegisterViewModel();
            RegisterViewModel.RegisterSuccess += OnRegisterSuccess;

            DataContext = RegisterViewModel;
        }

        private void OnRegisterSuccess()
        {
            Close();
        }
    }
}
