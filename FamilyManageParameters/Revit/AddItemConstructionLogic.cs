using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using OLPFamilyManageTools.FamilyManageParameters.Customs;
using OLPFamilyManageTools.FamilyManageParameters.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using static OLPFamilyManageTools.FamilyManageParameters.Resources.RevitParameters;

namespace OLPFamilyManageTools.FamilyManageParameters.Revit
{
    [Transaction(TransactionMode.Manual)]
    public class AddItemConstructionLogic : IExternalCommand
    {
        private readonly static FamilyParameterDataMode _dataMode = FamilyParameterDataMode.ForItemConstructionLogic;

        //Список данных параметров (структур), добавляемых в родительское семейство.
        //Ключ - имя параметра/GUID в родительском семейства,
        //значение - GUID параметра экземпляра вложенного семейства, с которым будет связан параметр родительского семейства.
        //"Guid.Empty" - взаимосвязь параметров устанавливаться не будет.
        private readonly static List<FamilyParameterData> AddableParameterDatas =
            [
                new FamilyParameterData(_dataMode) { NamePart = "Это ИЗДЕЛИЕ", AssociateGuid = Guid.Empty }, //0
                new FamilyParameterData(_dataMode) { NamePart = "Это КОНСТРУКЦИЯ", AssociateGuid = Guid.Empty }, //1
                new FamilyParameterData(_dataMode) { NamePart = ADSK_Identity_SheetReference, AssociateGuid = Guid.Empty }, //2 Обозначение
                new FamilyParameterData(_dataMode) { NamePart = ADSK_Identity_Name, AssociateGuid = Guid.Empty }, //3 Наименование
                new FamilyParameterData(_dataMode) { NamePart = "=== О/Н изделия ===", AssociateGuid = Guid.Empty }, //4 "Разделитель"
                new FamilyParameterData(_dataMode) { NamePart = OLP_Identity_SheetReferenceItem, AssociateGuid = Guid.Empty }, //5 Обозначение изделия
                new FamilyParameterData(_dataMode) { NamePart = OLP_Identity_NameItem, AssociateGuid = Guid.Empty }, //6 Наименование изделия
                new FamilyParameterData(_dataMode) { NamePart = "=== О/Н конструкции ===", AssociateGuid = Guid.Empty }, //7 "Разделитель"
                new FamilyParameterData(_dataMode) { NamePart = "Обозначение конструкции.Ручн", AssociateGuid = Guid.Empty }, //8
			    new FamilyParameterData(_dataMode) { NamePart = "Наименование конструкции.Ручн", AssociateGuid = Guid.Empty }, //9
                new FamilyParameterData(_dataMode) { NamePart = OLP_Identity_SheetReferenceConstr, AssociateGuid = Guid.Empty }, //10 Обозначение конструкции
                new FamilyParameterData(_dataMode) { NamePart = OLP_Identity_NameConstr, AssociateGuid = Guid.Empty }, //11 Наименование конструкции
            ];

        private FamilyManager _fm;
        private List<FamilyParameter> _existParameters;
        private List<string> _existParNames;
        private List<FamilyParameter> _reorderedParameters;

        private UIDocument _uidoc;
        private Document _doc;

#if R2023 || R2024 || R2025
        private ForgeTypeId parGroup = GroupTypeId.General;
        private specTypeId parType = SpecTypeId.String.Text;
#else
        private BuiltInParameterGroup parGroup = BuiltInParameterGroup.PG_GENERAL;
        private ParameterType parType = ParameterType.Text;
#endif

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            _uidoc = commandData.Application.ActiveUIDocument;
            _doc = _uidoc.Document;

            if (!_doc.IsFamilyDocument)
            {
                message = "Активный документ не является семейством. Команда отменена.";
                return Result.Cancelled;
            }

            //Инициализация
            FamilyStandardParameters.InitializeForShared(_doc, SharedParametersFilenames.OLP2019);
            _fm = _doc.FamilyManager;
            _existParameters = [.. _fm.GetParameters()];
            _existParNames = [.. _existParameters.Select(p => p.Definition.Name)];
            _reorderedParameters = [.. _fm.GetParameters()];

            int index = _existParameters.Count - 1;
            List<int> j =
                [
                    _existParameters.Any(par => par.Definition.ParameterGroup == BuiltInParameterGroup.PG_COUPLER_ARRAY) ? 0 : 1,
                    _existParameters.Any(par => par.Definition.ParameterGroup == BuiltInParameterGroup.PG_TEXT) ? 0 : 1,
                ];


            using (Transaction tx = new(_doc, "OLP: Добавление логики Это ИЗДЕЛИЕ-КОНСТРУКЦИЯ"))
            {
                tx.Start();

                //Добавление параметров, если они ещё не добавлены + сортировка по индексам
                for (int i = 0; i < AddableParameterDatas.Count(); i++)
                {
                    switch (i)
                    {
                        case int when i < 2:
#if R2023 || R2024 || R2025
                            groupTypeId = GroupTypeId.CouplerArray;
                            specTypeId = SpecTypeId.Boolean.YesNo;
#else
                            parGroup = BuiltInParameterGroup.PG_COUPLER_ARRAY;
                            parType = ParameterType.YesNo;
                            index = _existParameters.FindIndex(par => par.Definition.ParameterGroup == parGroup) + j[0];
#endif
                            j[0]++;
                            break;
                        case int when i > 1:

#if R2023 || R2024 || R2025
                            groupTypeId = GroupTypeId.Text;
                            specTypeId = SpecTypeId.String.Text;
#else
                            parGroup = BuiltInParameterGroup.PG_TEXT;
                            parType = ParameterType.Text;
                            index = _existParameters.FindIndex(par => par.Definition.ParameterGroup == parGroup) + j[1];
#endif
                            j[1]++;
                            break;
                    }
#if R2023 || R2024 || R2025
                    AddableParameterDatas.Add(GetOrCreateFamilyParameter(_addableParNames[i], groupTypeId, specTypeId, true));
#else
                    AddableParameterDatas[i].FamParameter = _fm.GetOrCreateFamilyParameter(AddableParameterDatas[i].NameCreation, parGroup, parType, true, out _);
                    if (_existParNames.Contains(AddableParameterDatas[i].NameDef))
                        _reorderedParameters.RemoveAt(_reorderedParameters.FindIndex(p => p.Definition.Name == AddableParameterDatas[i].NameDef));
                    _reorderedParameters.Insert(index, AddableParameterDatas[i].FamParameter);
#endif

                    //Сортировка
                    _fm.ReorderParameters(_reorderedParameters);

                    //Редактирование формул, подсказок, значений по умолчанию основных параметров - ВНИМАНИЕ! - перезаписывает все существующие значения
                    string formula = null;
                    string description = null;
                    object value = null;
                    switch (i)
                    {
                        case 0:
                            value = 1;
                            break;

                        case 1:
                            formula = $@"not({AddableParameterDatas[0].NameDef})";
                            break;

                        case 2:
                        case 3:
                            break;

                        case 4:
                            formula = "\"===\"";
                            break;

                        case 5:
                            formula = $@"if({AddableParameterDatas[0].NameDef}, {AddableParameterDatas[2].NameDef}, ""<Не используется>"")";
                            break;

                        case 6:
                            formula = $@"if(Это ИЗДЕЛИЕ, {AddableParameterDatas[3].NameDef}, """")";
                            break;

                        case 7:
                            formula = "\"===\"";
                            break;

                        case 8:
                        case 9:
                            break;

                        case 10:
                            formula = $@"if({AddableParameterDatas[1].NameDef}, {AddableParameterDatas[2].NameDef}, {AddableParameterDatas[8].NameDef})";
                            break;

                        case 11:
                            formula = $@"if({AddableParameterDatas[1].NameDef}, {AddableParameterDatas[3].NameDef}, {AddableParameterDatas[9].NameDef})";
                            break;
                    }

                    if (!string.IsNullOrEmpty(description)) _fm.SetDescription(AddableParameterDatas[i].FamParameter, description);
                    if (value != null)
                    {
                        switch (AddableParameterDatas[i].ParTypeDef)
                        {
                            case ParameterType.Text: _fm.Set(AddableParameterDatas[i].FamParameter, (string)value); break;
                            case ParameterType.YesNo: _fm.Set(AddableParameterDatas[i].FamParameter, (int)value); break;
                        }
                    }
                    _fm.SetFormula(AddableParameterDatas[i].FamParameter, formula);
                }

                //Взаимосвязь параметров с выбранным элементом (ассоциация)
                /*foreach (Element elem in new FilteredElementCollector(_doc).OfClass(typeof(FamilyInstance)))
                {
                    foreach (AddableParameterData data in AddableParameterDatas)
                    {
                        try
                        {
                            Parameter elemPar = elem.get_Parameter(data.AssociateGuid);
                            _fm.AssociateElementParameterToFamilyParameter(elemPar, data.FamParameter);
                        }
                        catch { }
                    }
                }*/
                
                tx.Commit();
            }
            return Result.Succeeded;
        }
    }
}
