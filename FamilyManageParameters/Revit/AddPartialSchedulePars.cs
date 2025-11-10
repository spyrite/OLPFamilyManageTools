using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using OLPFamilyManageTools.FamilyManageParameters.Views;
using System;
using System.Collections.Generic;
using System.Linq;







using static OLPFamilyManageTools.FamilyManageParameters.Resources.RevitParameters;
using static OLPFamilyManageTools.FamilyManageParameters.Properties.AddPartialSchedulePars;
using static OLPFamilyManageTools.FamilyManageParameters.Resources.Datas;
using OLPFamilyManageTools.FamilyManageParameters.Resources;


namespace OLPFamilyManageTools.FamilyManageParameters.Revit
{
    [Transaction (TransactionMode.Manual)]
    public class AddPartialSchedulePars : IExternalCommand
    {
        //Список данных параметров (структур), добавляемых в родительское семейство.
        //Ключ - имя параметра/GUID в родительском семейства,
        //значение - GUID параметра экземпляра вложенного семейства, с которым будет связан параметр родительского семейства.
        //"Guid.Empty" - взаимосвязь параметров устанавливаться не будет.

        public static List<AddableParameterData> AddableParameterDatas;


        private FamilyManager _fm;
        private List<FamilyParameter> _existParameters;
        private List<string> _existParNames;
        private List<FamilyParameter> _reorderedParameters;
        private List<Element> _selectedElems;

        private UIDocument _uidoc;
        private Document _doc;
        private List<ElementId> _selectedIds;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            _uidoc = commandData.Application.ActiveUIDocument;
            _doc = _uidoc.Document;
            _selectedIds = [.. _uidoc.Selection.GetElementIds()];

            if (!_doc.IsFamilyDocument)
            {
                message = "Активный документ не является семейством. Команда отменена.";
                return Result.Cancelled;
            }

            try
            {
                _selectedElems = _selectedIds.Count == 0
                ? [.. _uidoc.Selection.PickObjects(Autodesk.Revit.UI.Selection.ObjectType.Element,
                "Выберете элементы, которые будут специфицироваться отдельно от основного состава").Select(r => _doc.GetElement(r))]
                : [.. _selectedIds.Select(id => _doc.GetElement(id))];
            }
            catch { return Result.Cancelled; }

            if (new AddPartialScheduleParsView().ShowDialog() != true) return Result.Cancelled;
            if (string.IsNullOrEmpty(Default.ParametersPrefix) || string.IsNullOrEmpty(Default.ParametersSuffix))
            {
                message = "Не определен префикс или суффикс параметров. Команда отменена.";
                return Result.Cancelled;
            }

            //Инициализация
            FamilyStandardParameters.InitializeForShared(_doc);
            _fm = _doc.FamilyManager;
            _existParameters = [.. _fm.GetParameters() ];
            _existParNames = [.. _existParameters.Select(p => p.Definition.Name)];
            _reorderedParameters = [.. _fm.GetParameters()];

            using (Transaction tx = new(_doc, "RevitOSA: Добавление параметров для отдельного специфицирования элемента"))
            {
                tx.Start();

#if R2023 || R2024 || R2025
                ForgeTypeId groupTypeId = GroupTypeId.General;
                ForgeTypeId specTypeId = SpecTypeId.String.Text;
#else 
                BuiltInParameterGroup parGroup = BuiltInParameterGroup.PG_GENERAL;
                ParameterType parType = ParameterType.Text;
                int index = _existParameters.Count - 1;
                List<int> j = [0, 0, 0, 0];
#endif

                //Добавление параметров, если они ещё не добавлены + сортировка по индексам
                for (int i = 0; i < AddableParameterDatas.Count(); i++)
                {
                    switch (i)
                    {
                        case int when i < 4:

#if R2023 || R2024 || R2025
                            groupTypeId = GroupTypeId.CouplerArray;
                            specTypeId = SpecTypeId.Boolean.YesNo;
#else
                            parGroup = BuiltInParameterGroup.PG_COUPLER_ARRAY;
                            parType = AddableParameterDatas[i].FullName.StartsWith("===") ? ParameterType.Text : ParameterType.YesNo;
#endif
                            index = _existParameters.FindIndex(par => par.Definition.ParameterGroup == parGroup) + j[0];
                            j[0]++;
                            break;
                        case int when i > 3 & i < 22:

#if R2023 || R2024 || R2025
                            groupTypeId = GroupTypeId.Text;
                            specTypeId = SpecTypeId.String.Text;
#else
                            parGroup = BuiltInParameterGroup.PG_TEXT;
                            parType = ParameterType.Text;
#endif
                            index = _existParameters.FindIndex(par => par.Definition.ParameterGroup == parGroup) + j[1];
                            j[1]++;
                            break;
                        case int when i > 21 & i < 27:
#if R2023 || R2024 || R2025
                            groupTypeId = GroupTypeId.Data;
                            specTypeId = SpecTypeId.Boolean.YesNo;
#else
                            parGroup = BuiltInParameterGroup.PG_DATA;
                            parType = AddableParameterDatas[i].FullName.StartsWith("===") ? ParameterType.Text : ParameterType.YesNo;
#endif
                            index = _existParameters.FindIndex(par => par.IsShared && par.GUID.ToString() == p_Mass) + 1;
                            if (index == -1) index = _existParameters.FindIndex(par => par.Definition.ParameterGroup == parGroup) + 4;
                            index += j[2];
                            j[2]++;
                            break;
                        case int when i > 26:
#if R2023 || R2024 || R2025
                            groupTypeId = GroupTypeId.IdentityData;
                            specTypeId = SpecTypeId.String.Text;
#else
                            parGroup = BuiltInParameterGroup.PG_IDENTITY_DATA;
                            parType = ParameterType.Text;
#endif
                            index = _existParameters.FindIndex(par => par.Definition.ParameterGroup == parGroup) + j[3];
                            j[3]++;
                            break;
                    }

#if R2023 || R2024 || R2025
                    AddableParameterDatas.Add(GetOrCreateFamilyParameter(_addableParNames[i], groupTypeId, specTypeId, true));
#else

                    AddableParameterDatas[i].FamParameter = GetOrCreateFamilyParameter(AddableParameterDatas[i].FullName, parGroup, parType, true);
                    if (_existParNames.Contains(AddableParameterDatas[i].DefName))
                        _reorderedParameters.RemoveAt(_reorderedParameters.FindIndex(p => p.Definition.Name == AddableParameterDatas[i].DefName));
                    _reorderedParameters.Insert(index, AddableParameterDatas[i].FamParameter);
#endif
                }

                //Сортировка
                _fm.ReorderParameters(_reorderedParameters);

                string formula;
                string description;
                object value;

                //Редактирование формул, подсказок, значений по умолчанию основных параметров - ВНИМАНИЕ! - перезаписывает все существующие значения
                for (int i = 0; i < AddableParameterDatas.Count(); i++)
                {
                    formula = null;
                    description = null;
                    value = null;

                    switch (i)
                    {
                        case 0:
                            value = 1;
                            break;

                        case 1:
                            formula = $@"not({AddableParameterDatas[0].DefName})";
                            break;

                        case 2:
                            value = 1;
                            description = FamilyParameterDescriptions.OutOfItem //...НЕ в состве...
                                .Replace(".1.", Default.ParametersPrefix.Substring(0,1).ToLower() + Default.ParametersPrefix.Substring(1))
                                .Replace(".2.", Default.ParametersSuffix)
                                .Replace(".3.", $@"""{Default.ParametersPrefix}""");
                            break;

                        case 3:
                            value = 0;
                            break;
                        case 4:
                            break;
                        case 5:
                            value = Default.IdentName;
                            break;

                        case 6:
                            formula = "\"===\"";
                            break;

                        case 7:
                            formula = $@"if({AddableParameterDatas[0].DefName}, {AddableParameterDatas[4].DefName}, ""<Не используется>"")";
                            break;

                        case 8:
                            formula = $@"if(Это ИЗДЕЛИЕ, {AddableParameterDatas[5].DefName}, """")";
                            break;

                        case 9:
                            break;

                        case 10:
                            value = Default.IdentNamePart;
                            break;

                        case 11:
                            formula = $@"if(and({AddableParameterDatas[0].DefName}, {AddableParameterDatas[2].DefName}), 
                                         if({AddableParameterDatas[3].DefName}, """",{AddableParameterDatas[9].DefName}), {AddableParameterDatas[7].DefName})";
                            break;

                        case 12:
                            formula = $@"if(and({AddableParameterDatas[0].DefName}, {AddableParameterDatas[2].DefName}), 
                                         if({AddableParameterDatas[3].DefName}, ""_"",{AddableParameterDatas[10].DefName}), {AddableParameterDatas[8].DefName})";
                            break;

                        case 13:
                            formula = "\"===\"";
                            break;

                        case 14:
                            break;

                        case 15:
                            value = Default.IdentNameConstruction;
                            break;

                        case 16:
                            formula = $@"if({AddableParameterDatas[1].DefName}, {AddableParameterDatas[4].DefName}, {AddableParameterDatas[14].DefName})";
                            break;

                        case 17:
                            formula = $@"if({AddableParameterDatas[1].DefName}, {AddableParameterDatas[5].DefName}, {AddableParameterDatas[15].DefName})";
                            break;

                        case 18:
                            break;

                        case 19:
                            value = Default.IdentNamePart;
                            break;

                        case 20:
                            formula = $@"if(and({AddableParameterDatas[1].DefName}, {AddableParameterDatas[2].DefName}), 
                                         if({AddableParameterDatas[3].DefName}, """", 
                                            {AddableParameterDatas[18].DefName}), {AddableParameterDatas[16].DefName})";
                            break;

                        case 21:
                            formula = $@"if(and({AddableParameterDatas[1].DefName}, {AddableParameterDatas[2].DefName}), 
                                         if({AddableParameterDatas[3].DefName}, """", 
                                            {AddableParameterDatas[19].DefName}), {AddableParameterDatas[17].DefName})";
                            break;

                        case 22:
                            formula = "\"===\"";
                            break;

                        //Параметры, отвечающие за назначение главной детали изделия/конструкции - пропускаются,
                        //логика работы этих параметров определяется в каждом случае индивидуально.
                        case 23:
                            continue;
                        case 24:
                            formula = "\"===\"";
                            break;
                        case 25:
                        case 26:
                            continue;

                        case 27:
                            formula = "\"===\"";
                            break;

                        case 28:
                            value = Default.MarkItem;
                            break;

                        case 29:
                            value = Default.MarkPart;
                            break;

                        case 30:
                            formula = $@"if({AddableParameterDatas[0].DefName}, if({AddableParameterDatas[2].DefName}, 
                                         if({AddableParameterDatas[3].DefName}, """", {AddableParameterDatas[29].DefName}), 
                                            {AddableParameterDatas[28].DefName}), ""<Не используется>"")";
                            break;

                        case 31:
                            formula = "\"===\"";
                            break;

                        case 32:
                            value = Default.MarkConstruction;
                            break;

                        case 33:
                            value = Default.MarkPart;
                            break;

                        case 34:
                            formula = $@"if(and({AddableParameterDatas[1].DefName}, {AddableParameterDatas[2].DefName}), 
                                            {AddableParameterDatas[33].DefName}, {AddableParameterDatas[32].DefName})";
                            break;
                    }

                    _fm.SetFormula(AddableParameterDatas[i].FamParameter, formula);
                    if (!string.IsNullOrEmpty(description)) _fm.SetDescription(AddableParameterDatas[i].FamParameter, description);
                    if (value != null)
                    {
                        switch (AddableParameterDatas[i].ParType)
                        {
                            case ParameterType.Text: _fm.Set(AddableParameterDatas[i].FamParameter, (string)value); break;
                            case ParameterType.YesNo: _fm.Set(AddableParameterDatas[i].FamParameter, (int)value); break;
                        }
                    }
                }

                //Взаимосвязь параметров с выбранным элементом (ассоциация)
                foreach (Element selectedElem in _selectedElems)
                    foreach (AddableParameterData data in AddableParameterDatas)
                    {
                        try 
                        { 
                            Parameter elemPar = selectedElem.get_Parameter(data.AssociateGuid); 
                            _fm.AssociateElementParameterToFamilyParameter(elemPar, data.FamParameter);
                        }
                        catch { continue; }
                    }

                //Установление значения "Тим элемента КМ" 6
                foreach (Element selectedElem in _selectedElems)
                {
                    Parameter typeKMPar = selectedElem.get_Parameter(Guid.Parse(ADSK_Data_ElemTypeKM));
                    if (typeKMPar != null && !typeKMPar.IsReadOnly) typeKMPar.Set(
                        selectedElem.get_Parameter(Guid.Parse(p_Amount)) != null ? 60 : 6
                        );
                }
                
                tx.Commit();
            }

            return Result.Succeeded;
        }

#if R2023 || R2024 || R2025
        private FamilyParameter GetOrCreateFamilyParameter(string parName, ForgeTypeId groupTypeId, ForgeTypeId specTypeId, bool isIntance)
        {
            if (_existParNames.Contains(parName)) return _fm.get_Parameter(parName);
            else return _fm.AddParameter(parName, groupTypeId, specTypeId, true);
        }
#else
        private FamilyParameter GetOrCreateFamilyParameter(string inputStr, BuiltInParameterGroup parGroup, ParameterType parType, bool isIntance)
        {
            if (Guid.TryParse(inputStr, out _))
            {
                FamilyParameterData fpd = FamilyStandardParameters.GetFPDOfGuid(inputStr, isIntance);
                if (_existParNames.Contains(fpd.ExternalDefinition.Name)) return _fm.get_Parameter(fpd.ExternalDefinition);
                else return _fm.AddParameter(fpd.ExternalDefinition, parGroup, isIntance);
            }
            else
            {
                if (_existParNames.Contains(inputStr)) return _fm.get_Parameter(inputStr);
                else return _fm.AddParameter(inputStr, parGroup, parType, isIntance);
            }
            
        }
#endif

    }
};


