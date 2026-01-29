using OfficeAssetManagement.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

namespace OfficeAssetManagement.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddAssetsWindow.xaml
    /// </summary>
    public partial class AddAssetsWindow : Window
    {
        public AddAssetsWindow()
        {
            InitializeComponent();

            DepartamentCmb.ItemsSource = App.context.Departments.ToList();
            DepartamentCmb.DisplayMemberPath = "DepartmentName";
            DepartamentCmb.SelectedValuePath = "DepartmentID";
            DepartamentCmb.SelectedIndex = 0;


            CategoryCmb.ItemsSource = App.context.AssetCategories.ToList();
            CategoryCmb.DisplayMemberPath = "CategoryName";
            CategoryCmb.SelectedValuePath = "CategoryID";
            CategoryCmb.SelectedIndex = 0;

        }

        private void AddBtn1_Click(object sender, RoutedEventArgs e)
        {
            Assets newAssets = new Assets()
            {
                AssetName = NameTb.Text,
                SerialNumber = SerialNumberTb.Text,
                PurchaseDate = PurchaseDateDp.SelectedDate.Value,
                Cost = Convert.ToDecimal(PriceTb.Text),
                Status = StatusTb.Text,
                DepartmentID = (int)DepartamentCmb.SelectedValue,
                CategoryID = (int)CategoryCmb.SelectedValue,
            };
            App.context.Assets.Add(newAssets);
            App.context.SaveChanges();

            MessageBox.Show("Недвижимость успешно добавлена!", "Информация", MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
        }
    }
}
