using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BIMPlugins.Bars;
using OLPFamilyManageTools.FamilyManageParameters.Customs;
using OLPFamilyManageTools.FamilyManageParameters.Resources;
using OLPFamilyManageTools.FamilyManageParameters.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using static OLPFamilyManageTools.FamilyManageParameters.Properties.AddPartialSchedulePars;
using static OLPFamilyManageTools.FamilyManageParameters.Resources.RevitParameters;


namespace OLPFamilyManageTools.FamilyManageParameters.Revit
{
    [Transaction (TransactionMode.Manual)]
    public class AddPartialSchedulePars : IExternalCommand
    {
        //Список данных параметров (структур), добавляемых в родительское семейство.
        //Ключ - имя параметра/GUID в родительском семейства,
        //значение - GUID параметра экземпляра вложенного семейства, с которым будет связан параметр родительского семейства.
        //"Guid.Empty" - взаимосвязь параметров устанавливаться не будет.

        public static List<FamilyParameterData> AddableParameterDatas;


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
            FamilyStandardParameters.InitializeForShared(_doc, SharedParametersFilenames.OLP2019);
            _fm = _doc.FamilyManager;
            _existParameters = [.. _fm.GetParameters() ];
            _existParNames = [.. _existParameters.Select(p => p.Definition.Name)];
            _reorderedParameters = [.. _fm.GetParameters()];

            using (Transaction tx = new(_doc, "OLP: Добавление параметров для отдельного специфицирования элемента"))
            using (var progressBar = new RevitProgressBar(true))
            {
                tx.Start();

#if R2023 || R2024 || R2025
                ForgeTypeId groupTypeId = GroupTypeId.General;
                ForgeTypeId specTypeId = SpecTypeId.String.Text;
#else 
                BuiltInParameterGroup parGroup = BuiltInParameterGroup.PG_GENERAL;
                ParameterType parType = ParameterType.Text;
#endif
                int index = _existParameters.Count - 1;
                List<int> j =
                    [
                        _existParameters.Any(par => par.Definition.ParameterGroup == BuiltInParameterGroup.PG_COUPLER_ARRAY) ? 0 : 1,
                        _existParameters.Any(par => par.Definition.ParameterGroup == BuiltInParameterGroup.PG_TEXT) ? 0 : 1,
                        _existParameters.Any(par => par.Definition.ParameterGroup == BuiltInParameterGroup.PG_DATA) ? 0 : 1,
                        _existParameters.Any(par => par.Definition.ParameterGroup == BuiltInParameterGroup.PG_IDENTITY_DATA) ? 0 : 1,
                    ];

                //Добавление параметров, если они ещё не добавлены + сортировка по индексам

                progressBar.Run($"Добавление параметров...", Enumerable.Range(0, AddableParameterDatas.Count()), (i) =>
                {
                    switch (i)
                    {
                        case int when i < 4:

#if R2023 || R2024 || R2025
                            groupTypeId = GroupTypeId.CouplerArray;
                            specTypeId = SpecTypeId.Boolean.YesNo;
#else
                            parGroup = BuiltInParameterGroup.PG_COUPLER_ARRAY;
                            parType = AddableParameterDatas[i].NameCreation.StartsWith("===") ? ParameterType.Text : ParameterType.YesNo;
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
                            parType = AddableParameterDatas[i].NameCreation.StartsWith("===") ? ParameterType.Text : ParameterType.YesNo;
#endif
                            index = _existParameters.FindIndex(par => par.IsShared && par.GUID.ToString() == ADSK_Mass) + 1;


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

                    AddableParameterDatas[i].FamParameter = _fm.GetOrCreateFamilyParameter(AddableParameterDatas[i].NameCreation, parGroup, parType, true, out _);
                    if (_existParNames.Contains(AddableParameterDatas[i].NameDef))
                        _reorderedParameters.RemoveAt(_reorderedParameters.FindIndex(p => p.Definition.Name == AddableParameterDatas[i].NameDef));
                    _reorderedParameters.Insert(index, AddableParameterDatas[i].FamParameter);
#endif
                });

                //Сортировка
                _fm.ReorderParameters(_reorderedParameters);

                string formula;
                string description;
                object value;
                bool next;

                //Редактирование формул, подсказок, значений по умолчанию основных параметров - ВНИМАНИЕ! - перезаписывает все существующие значения
                progressBar.Run($"Редактирование формул, подсказок, значений по умолчанию...", Enumerable.Range(0, AddableParameterDatas.Count()), (i) =>
                {
                    formula = null;
                    description = null;
                    value = null;
                    next = false;

                    switch (i)
                    {
                        case 0:
                            value = 1;
                            break;

                        case 1:
                            formula = $@"not({AddableParameterDatas[0].NameDef})";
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
                            formula = $@"if({AddableParameterDatas[0].NameDef}, {AddableParameterDatas[4].NameDef}, ""<Не используется>"")";
                            break;

                        case 8:
                            formula = $@"if(Это ИЗДЕЛИЕ, {AddableParameterDatas[5].NameDef}, """")";
                            break;

                        case 9:
                            break;

                        case 10:
                            value = Default.IdentNamePart;
                            break;

                        case 11:
                            formula = $@"if(and({AddableParameterDatas[0].NameDef}, {AddableParameterDatas[2].NameDef}), 
                                         if({AddableParameterDatas[3].NameDef}, """",{AddableParameterDatas[9].NameDef}), {AddableParameterDatas[7].NameDef})";
                            break;

                        case 12:
                            formula = $@"if(and({AddableParameterDatas[0].NameDef}, {AddableParameterDatas[2].NameDef}), 
                                         if({AddableParameterDatas[3].NameDef}, ""_"",{AddableParameterDatas[10].NameDef}), {AddableParameterDatas[8].NameDef})";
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
                            formula = $@"if({AddableParameterDatas[1].NameDef}, {AddableParameterDatas[4].NameDef}, {AddableParameterDatas[14].NameDef})";
                            break;

                        case 17:
                            formula = $@"if({AddableParameterDatas[1].NameDef}, {AddableParameterDatas[5].NameDef}, {AddableParameterDatas[15].NameDef})";
                            break;

                        case 18:
                            break;

                        case 19:
                            value = Default.IdentNamePart;
                            break;

                        case 20:
                            formula = $@"if(and({AddableParameterDatas[1].NameDef}, {AddableParameterDatas[2].NameDef}), 
                                         if({AddableParameterDatas[3].NameDef}, """", 
                                            {AddableParameterDatas[18].NameDef}), {AddableParameterDatas[16].NameDef})";
                            break;

                        case 21:
                            formula = $@"if(and({AddableParameterDatas[1].NameDef}, {AddableParameterDatas[2].NameDef}), 
                                         if({AddableParameterDatas[3].NameDef}, """", 
                                            {AddableParameterDatas[19].NameDef}), {AddableParameterDatas[17].NameDef})";
                            break;

                        case 22:
                            formula = "\"===\"";
                            break;

                        //Параметры, отвечающие за назначение главной детали изделия/конструкции - пропускаются,
                        //логика работы этих параметров определяется в каждом случае индивидуально.
                        case 23:
                            if (Default.AllowSetMainItemElementFormula)
                            {
                                formula = $@"and({AddableParameterDatas[0].NameDef}, {AddableParameterDatas[2].NameDef}, 
                                                    or({AddableParameterDatas[25].NameDef}, not({AddableParameterDatas[3].NameDef})))";
                                break;
                            }
                            else next = true; break;
                        case 24:
                            formula = "\"===\"";
                            break;
                        case 25:
                            next = true; break;
                        case 26:
                            if (Default.AllowSetMainElementFormula)
                            {
                                formula = $@"and({AddableParameterDatas[1].NameDef}, {AddableParameterDatas[2].NameDef}, 
                                                    or({AddableParameterDatas[25].NameDef}, not({AddableParameterDatas[3].NameDef})))";
                                break;
                            }
                            else next = true; break;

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
                            formula = $@"if({AddableParameterDatas[0].NameDef}, if({AddableParameterDatas[2].NameDef}, 
                                         if({AddableParameterDatas[3].NameDef}, """", {AddableParameterDatas[29].NameDef}), 
                                            {AddableParameterDatas[28].NameDef}), ""<Не используется>"")";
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
                            formula = $@"if(and({AddableParameterDatas[1].NameDef}, {AddableParameterDatas[2].NameDef}), 
                                            {AddableParameterDatas[33].NameDef}, {AddableParameterDatas[32].NameDef})";
                            break;
                    }

                    if (!next)
                    {
                        _fm.SetFormula(AddableParameterDatas[i].FamParameter, formula);
                        if (!string.IsNullOrEmpty(description)) _fm.SetDescription(AddableParameterDatas[i].FamParameter, description);
                        /*if (value != null)
                        {
                            switch (AddableParameterDatas[i].ParType)
                            {
                                case ParameterType.Text: _fm.Set(AddableParameterDatas[i].FamParameter, (string)value); break;
                                case ParameterType.YesNo: _fm.Set(AddableParameterDatas[i].FamParameter, (int)value); break;
                            }
                        }*/
                    }
                });

                //Взаимосвязь параметров с выбранным элементом (ассоциация)
                foreach (Element selectedElem in _selectedElems)

                    progressBar.Run($"Взаимосвязь параметров с выбранным элементом id={selectedElem.Id}...", AddableParameterDatas, (data) =>
                    {
                        try
                        {
                            Parameter elemPar = selectedElem.get_Parameter(data.AssociateGuid);
                            _fm.AssociateElementParameterToFamilyParameter(elemPar, data.FamParameter);
                        }
                        catch { }
                    });

                //Установление значения "Тим элемента КМ" 6

                progressBar.Run($"Установление значения \"Тим элемента КМ\" 6 для выбранных элементов...", _selectedElems, (selectedElem) =>
                {
                    Parameter typeKMPar = selectedElem.get_Parameter(Guid.Parse(ADSK_Data_ElemTypeKM));
                    if (typeKMPar != null && !typeKMPar.IsReadOnly) typeKMPar.Set(
                        selectedElem.get_Parameter(Guid.Parse(ADSK_Amount)) != null ? 60 : 6
                        );
                });
                
                tx.Commit();
            }

            return Result.Succeeded;
        }
    }
};