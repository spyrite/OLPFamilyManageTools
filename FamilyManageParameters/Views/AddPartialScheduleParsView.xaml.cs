using MahApps.Metro.Controls;
using OLPFamilyManageTools.FamilyManageParameters.ViewModels;
using System.Windows;

namespace OLPFamilyManageTools.FamilyManageParameters.Views
{
    public partial class AddPartialScheduleParsView : MetroWindow
    {
        public AddPartialScheduleParsView()
        {
            InitializeComponent();
            DataContext = new AddPartialScheduleParsVM();
        }

        private void OK_Button_Click(object sender, RoutedEventArgs e)
        {
            Properties.AddPartialSchedulePars.Default.Save();
            DialogResult = true;
            Close();
        }
    }
}
