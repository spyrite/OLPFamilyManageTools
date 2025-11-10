using MahApps.Metro.Controls;
using OLPFamilyManageTools.FamilyManageParameters.Revit;
using OLPFamilyManageTools.FamilyManageParameters.ViewModels;
using System;
using System.Windows;

using static OLPFamilyManageTools.FamilyManageParameters.Resources.Datas;
using static OLPFamilyManageTools.FamilyManageParameters.Resources.RevitParameters;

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

            AddPartialSchedulePars.AddableParameterDatas = 
            [
                new AddableParameterData { PartName = "Это ИЗДЕЛИЕ", AssociateGuid = Guid.Empty }, //0
                new AddableParameterData { PartName = "Это КОНСТРУКЦИЯ", AssociateGuid = Guid.Empty }, //1
                new AddableParameterData { PartName = "_НЕ в составе <...>", AssociateGuid = Guid.Empty }, //2
                new AddableParameterData { PartName = "_НЕ в составе <...>_Примитив", AssociateGuid = Guid.Empty }, //3
                new AddableParameterData { PartName = p_Identity_SheetReference, AssociateGuid = Guid.Empty }, //4 Обозначение
                new AddableParameterData { PartName = p_Identity_Name, AssociateGuid = Guid.Empty }, //5 Наименование
                new AddableParameterData { PartName = "=== О/Н изделия ===", AssociateGuid = Guid.Empty }, //6 "Разделитель"
                new AddableParameterData { PartName = OLP_Identity_SheetReferenceItem, AssociateGuid = Guid.Empty }, //7 Обозначение изделия
                new AddableParameterData { PartName = OLP_Identity_NameItem, AssociateGuid = Guid.Empty }, //8 Наименование изделия
                new AddableParameterData { PartName = "_Обозначение изделия.Ручн", AssociateGuid = Guid.Empty }, //9
                new AddableParameterData { PartName = "_Наименование изделия.Ручн", AssociateGuid = Guid.Empty }, //10
                new AddableParameterData { PartName = "_Обозначение изделия", AssociateGuid = Guid.Parse(OLP_Identity_SheetReferenceItem) }, //11
			    new AddableParameterData { PartName = "_Наименование изделия", AssociateGuid = Guid.Parse(OLP_Identity_NameItem) }, //12
                new AddableParameterData { PartName = "=== О/Н конструкции ===", AssociateGuid = Guid.Empty }, //13 "Разделитель"
                new AddableParameterData { PartName = "Обозначение конструкции.Ручн", AssociateGuid = Guid.Empty }, //14
			    new AddableParameterData { PartName = "Наименование конструкции.Ручн", AssociateGuid = Guid.Empty }, //15
                new AddableParameterData { PartName = OLP_Identity_SheetReferenceConstr, AssociateGuid = Guid.Empty }, //16 Обозначение конструкции
                new AddableParameterData { PartName = OLP_Identity_NameConstr, AssociateGuid = Guid.Empty }, //17 Наименование конструкции
                new AddableParameterData { PartName = "_Обозначение конструкции.Ручн", AssociateGuid = Guid.Empty }, //18
                new AddableParameterData { PartName = "_Наименование конструкции.Ручн", AssociateGuid = Guid.Empty }, //19
                new AddableParameterData { PartName = "_Обозначение конструкции", AssociateGuid = Guid.Parse(OLP_Identity_SheetReferenceConstr) }, //20
                new AddableParameterData { PartName = "_Наименование конструкции", AssociateGuid = Guid.Parse(OLP_Identity_NameConstr) }, //21
                new AddableParameterData { PartName = "=== Главная деталь изделия ===", AssociateGuid = Guid.Empty }, //22
                new AddableParameterData { PartName = "_Главная деталь изделия", AssociateGuid = Guid.Parse(ADSK_Identity_MainItemElement) }, //23
                new AddableParameterData { PartName = "=== Главная деталь конструкции ===", AssociateGuid = Guid.Empty }, //24 "Разделитель"
                new AddableParameterData { PartName = p_Identity_MainElement, AssociateGuid = Guid.Empty }, //25 Главная деталь конструкции
                new AddableParameterData { PartName = "_Главная деталь конструкции", AssociateGuid = Guid.Parse(p_Identity_MainElement) }, //26
                new AddableParameterData { PartName = "=== Марка изделия ===", AssociateGuid = Guid.Empty }, //27 "Разделитель"
                new AddableParameterData { PartName = p_Mark_Item, AssociateGuid = Guid.Empty }, //28 Марка изделия
                new AddableParameterData { PartName = "_Марка изделия.Ручн", AssociateGuid = Guid.Empty }, //29
                new AddableParameterData { PartName = "_Марка изделия", AssociateGuid = Guid.Parse(p_Mark_Item) }, //30
                new AddableParameterData { PartName = "=== Марка конструкции ===", AssociateGuid = Guid.Empty }, //31 "Разделитель"
                new AddableParameterData { PartName = p_Mark_Construction, AssociateGuid = Guid.Empty }, //32 Марка конструкции
                new AddableParameterData { PartName = "_Марка конструкции.Ручн", AssociateGuid = Guid.Empty }, //33
                new AddableParameterData { PartName = "_Марка конструкции", AssociateGuid = Guid.Parse(p_Mark_Construction) }, //34
            ];

            DialogResult = true;
            Close();
        }
    }
}
