using MahApps.Metro.Controls;
using OLPFamilyManageTools.FamilyManageParameters.Resources;
using OLPFamilyManageTools.FamilyManageParameters.Revit;
using OLPFamilyManageTools.FamilyManageParameters.ViewModels;
using System;
using System.Windows;

using static OLPFamilyManageTools.FamilyManageParameters.Resources.Datas;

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


            CreateNegativeValueDimensionAbility.AddableParameterDatas =
            [
                new AddableParameterData(AddableParameterDataMode.ForNegativeValueDim) { PartName = "<...>", AssociateGuid = Guid.Empty }, //0
                new AddableParameterData(AddableParameterDataMode.ForNegativeValueDim) { PartName = "<...>.Расч", AssociateGuid = Guid.Empty }, //1
                new AddableParameterData(AddableParameterDataMode.ForNegativeValueDim) { PartName = "<...>.Расч'", AssociateGuid = Guid.Empty }, //2
            ];


            DialogResult = true;
            Close();
        }
    }
}
