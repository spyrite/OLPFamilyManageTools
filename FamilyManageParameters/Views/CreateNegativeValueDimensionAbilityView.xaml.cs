using MahApps.Metro.Controls;
using OLPFamilyManageTools.FamilyManageParameters.ViewModels;
using System.Windows;

namespace OLPFamilyManageTools.FamilyManageParameters.Views
{
    public partial class CreateNegativeValueDimensionAbilityView : MetroWindow
    {
        public CreateNegativeValueDimensionAbilityView()
        {
            InitializeComponent();
            DataContext = new CreateNegativeValueDimensionAbilityVM();
        }

        private void OK_Button_Click(object sender, RoutedEventArgs e)
        {
            Properties.CreateNegativeValueDimensionAbility.Default.Save();
            DialogResult = true;
            Close();
        }
    }
}
