using MahApps.Metro.Controls;
using OLPFamilyManageTools.FamilyManageParameters.Resources;
using OLPFamilyManageTools.FamilyManageParameters.Revit;
using OLPFamilyManageTools.FamilyManageParameters.ViewModels;
using System;
using System.Windows;

using static OLPFamilyManageTools.FamilyManageParameters.Resources.RevitParameters;

namespace OLPFamilyManageTools.FamilyManageParameters.Views
{
    public partial class AddPartialScheduleParsView : MetroWindow
    {
        private readonly FamilyParameterDataMode _dataMode;

        public AddPartialScheduleParsView()
        {
            InitializeComponent();
            DataContext = new AddPartialScheduleParsVM();
            _dataMode = FamilyParameterDataMode.ForPartialSchedulePars;
        }

        private void OK_Button_Click(object sender, RoutedEventArgs e)
        {
            Properties.AddPartialSchedulePars.Default.Save();

            AddPartialSchedulePars.AddableParameterDatas = 
            [
                new FamilyParameterData(_dataMode) { NamePart = "Это ИЗДЕЛИЕ", AssociateGuid = Guid.Empty }, //0
                new FamilyParameterData(_dataMode) { NamePart = "Это КОНСТРУКЦИЯ", AssociateGuid = Guid.Empty }, //1
                new FamilyParameterData(_dataMode) { NamePart = "_НЕ в составе <...>", AssociateGuid = Guid.Empty }, //2
                new FamilyParameterData(_dataMode) { NamePart = "_НЕ в составе <...>_Примитив", AssociateGuid = Guid.Empty }, //3
                new FamilyParameterData(_dataMode) { NamePart = ADSK_Identity_SheetReference, AssociateGuid = Guid.Empty }, //4 Обозначение
                new FamilyParameterData(_dataMode) { NamePart = ADSK_Identity_Name, AssociateGuid = Guid.Empty }, //5 Наименование
                new FamilyParameterData(_dataMode) { NamePart = "=== О/Н изделия ===", AssociateGuid = Guid.Empty }, //6 "Разделитель"
                new FamilyParameterData(_dataMode) { NamePart = OLP_Identity_SheetReferenceItem, AssociateGuid = Guid.Empty }, //7 Обозначение изделия
                new FamilyParameterData(_dataMode) { NamePart = OLP_Identity_NameItem, AssociateGuid = Guid.Empty }, //8 Наименование изделия
                new FamilyParameterData(_dataMode) { NamePart = "_Обозначение изделия.Ручн", AssociateGuid = Guid.Empty }, //9
                new FamilyParameterData(_dataMode) { NamePart = "_Наименование изделия.Ручн", AssociateGuid = Guid.Empty }, //10
                new FamilyParameterData(_dataMode) { NamePart = "_Обозначение изделия", AssociateGuid = Guid.Parse(OLP_Identity_SheetReferenceItem) }, //11
			    new FamilyParameterData(_dataMode) { NamePart = "_Наименование изделия", AssociateGuid = Guid.Parse(OLP_Identity_NameItem) }, //12
                new FamilyParameterData(_dataMode) { NamePart = "=== О/Н конструкции ===", AssociateGuid = Guid.Empty }, //13 "Разделитель"
                new FamilyParameterData(_dataMode) { NamePart = "Обозначение конструкции.Ручн", AssociateGuid = Guid.Empty }, //14
			    new FamilyParameterData(_dataMode) { NamePart = "Наименование конструкции.Ручн", AssociateGuid = Guid.Empty }, //15
                new FamilyParameterData(_dataMode) { NamePart = OLP_Identity_SheetReferenceConstr, AssociateGuid = Guid.Empty }, //16 Обозначение конструкции
                new FamilyParameterData(_dataMode) { NamePart = OLP_Identity_NameConstr, AssociateGuid = Guid.Empty }, //17 Наименование конструкции
                new FamilyParameterData(_dataMode) { NamePart = "_Обозначение конструкции.Ручн", AssociateGuid = Guid.Empty }, //18
                new FamilyParameterData(_dataMode) { NamePart = "_Наименование конструкции.Ручн", AssociateGuid = Guid.Empty }, //19
                new FamilyParameterData(_dataMode) { NamePart = "_Обозначение конструкции", AssociateGuid = Guid.Parse(OLP_Identity_SheetReferenceConstr) }, //20
                new FamilyParameterData(_dataMode) { NamePart = "_Наименование конструкции", AssociateGuid = Guid.Parse(OLP_Identity_NameConstr) }, //21
                new FamilyParameterData(_dataMode) { NamePart = "=== Главная деталь изделия ===", AssociateGuid = Guid.Empty }, //22
                new FamilyParameterData(_dataMode) { NamePart = "_Главная деталь изделия", AssociateGuid = Guid.Parse(ADSK_Identity_MainItemElement) }, //23
                new FamilyParameterData(_dataMode) { NamePart = "=== Главная деталь конструкции ===", AssociateGuid = Guid.Empty }, //24 "Разделитель"
                new FamilyParameterData(_dataMode) { NamePart = ADSK_Identity_MainConstrElement, AssociateGuid = Guid.Empty }, //25 Главная деталь конструкции
                new FamilyParameterData(_dataMode) { NamePart = "_Главная деталь конструкции", AssociateGuid = Guid.Parse(ADSK_Identity_MainConstrElement) }, //26
                new FamilyParameterData(_dataMode) { NamePart = "=== Марка изделия ===", AssociateGuid = Guid.Empty }, //27 "Разделитель"
                new FamilyParameterData(_dataMode) { NamePart = ADSK_Mark_Item, AssociateGuid = Guid.Empty }, //28 Марка изделия
                new FamilyParameterData(_dataMode) { NamePart = "_Марка изделия.Ручн", AssociateGuid = Guid.Empty }, //29
                new FamilyParameterData(_dataMode) { NamePart = "_Марка изделия", AssociateGuid = Guid.Parse(ADSK_Mark_Item) }, //30
                new FamilyParameterData(_dataMode) { NamePart = "=== Марка конструкции ===", AssociateGuid = Guid.Empty }, //31 "Разделитель"
                new FamilyParameterData(_dataMode) { NamePart = ADSK_Mark_Construction, AssociateGuid = Guid.Empty }, //32 Марка конструкции
                new FamilyParameterData(_dataMode) { NamePart = "_Марка конструкции.Ручн", AssociateGuid = Guid.Empty }, //33
                new FamilyParameterData(_dataMode) { NamePart = "_Марка конструкции", AssociateGuid = Guid.Parse(ADSK_Mark_Construction) }, //34
            ];

            DialogResult = true;
            Close();
        }
    }
}
