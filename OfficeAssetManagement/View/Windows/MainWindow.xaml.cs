using OfficeAssetManagement.View.Windows;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OfficeAssetManagement
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            LvNedviga.ItemsSource = App.context.Assets.ToList();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            AddAssetsWindow addAssetsWindows = new AddAssetsWindow();

            addAssetsWindows.ShowDialog(); 

        }
    }
}
