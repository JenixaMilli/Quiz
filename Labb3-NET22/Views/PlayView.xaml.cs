using System.Windows;
using System.Windows.Controls;
using Labb3_NET22.ViewModels;

namespace Labb3_NET22.Views
{
    public partial class PlayView : UserControl
    {
        public PlayView()
        {
            InitializeComponent();
            Loaded += (_, __) =>
            {
                if (DataContext is PlayViewModel vm)
                    vm.RefreshFiles(); // ladda fil-listan automatiskt vid start
            };
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is PlayViewModel vm)
                vm.RefreshFiles();
        }

        private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is PlayViewModel vm && sender is ListBox lb)
                vm.SetSelectedCategories(lb.SelectedItems);
        }
    }
}Milibarner87