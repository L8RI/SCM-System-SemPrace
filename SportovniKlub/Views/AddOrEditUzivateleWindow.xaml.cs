using SportovniKlub.ViewModels;
using SportovniKlub.ViewModels.AddViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SportovniKlub.Views
{
    public partial class AddOrEditUzivateleWindow : Window
    {
        public AddOrEditUzivateleWindow()
        {
            InitializeComponent();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is AddOrEditUzivateleViewModel vm)
            {
                vm.Heslo = ((PasswordBox)sender).Password;
            }
        }
    }
}
