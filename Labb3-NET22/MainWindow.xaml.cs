using System.Windows;
using Labb3_NET22.Core;
using Labb3_NET22.ViewModels;
using Labb3_NET22.Views;

namespace Labb3_NET22
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var store = new QuizStore();

            var tc = (System.Windows.Controls.TabControl)Content;
            ((PlayView)  ((System.Windows.Controls.TabItem)tc.Items[0]).Content).DataContext = new PlayViewModel(store);
            ((EditView)  ((System.Windows.Controls.TabItem)tc.Items[1]).Content).DataContext = new EditViewModel(store);
            ((CreateView)((System.Windows.Controls.TabItem)tc.Items[2]).Content).DataContext = new CreateViewModel(store);
        }
    }
}