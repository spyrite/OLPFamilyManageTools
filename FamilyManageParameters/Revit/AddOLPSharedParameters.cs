using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using OLPFamilyManageTools.FamilyManageParameters.Customs;
using OLPFamilyManageTools.FamilyManageParameters.Resources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using Application = Autodesk.Revit.ApplicationServices.Application;

using static Autodesk.Revit.DB.BuiltInParameterGroup;

namespace OLPFamilyManageTools.FamilyManageParameters.Revit
{
    public enum FamilyKind
    {
        Unknow = -1,
        Fasteners = 311,
        SteelDetails = 312,
        MultiSteelDetails = 313,
        MultiFasteners = 314
    }


    [Transaction(TransactionMode.Manual)]
    public class AddOLPSharedParameters : IExternalCommand
    {
        private readonly string _familyWithParametersPath = @"\\Diskstation\производство\Ревит\REVIT_SETUP\02_Семейства\02_ОСК\OLP_Общие параметры ОСК.rfa";
        private Document _famParDoc;
        private UIApplication _uiapp;
        private Application _app;
        private UIDocument _uidoc;
        private Document _doc;
        private FamilyManager _fm;
        private FamilyKind _familyKind;
        
        private List<FamilyParameterData> _allOrderedParameterDatas;
        private List<FamilyParameterData> _addableParameterDatas;
        private List<FamilyParameterData> _existParameterDatas;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            #region Инициализация
            _uiapp = commandData.Application;
            _app = _uiapp.Application;
            _uidoc = commandData.Application.ActiveUIDocument;
            _doc = _uidoc.Document;

            if (!_doc.IsFamilyDocument)
            {
                message = "Активный документ не является семейством. Команда отменена.";
                return Result.Cancelled;
            }

            if (!FamilyParameterData.InitializeForShared(_doc, SharedParametersFilenames.OLP2019))
            {
                message = "Не удалось прочитать ФОП. Команда отменена.";
                return Result.Cancelled;
            }

            _fm = _doc.FamilyManager;
            _existParameterDatas = [];
            _familyKind = int.TryParse(_doc.Title.Split('_').First(), out int modeInt) 
                && modeInt >= 311 && modeInt <= 314
                ? (FamilyKind)modeInt 
                : FamilyKind.Unknow;
            #endregion

            #region Чтение параметров из семейства
            if (File.Exists(_familyWithParametersPath))
            {
                _famParDoc = _app.OpenDocumentFile(ModelPathUtils.ConvertUserVisiblePathToModelPath(_familyWithParametersPath), 
                    new OpenOptions() { AllowOpeningLocalByWrongUser = true });
                if (_famParDoc == null)
                {
                    message = "Не удалось открыть семейство по пути: " + _familyWithParametersPath;
                    return Result.Failed;
                }
            }
            else 
            {
                message = "Не найден файл семейства по пути: " + _familyWithParametersPath;
                return Result.Failed;
            }

            try
            {
                _allOrderedParameterDatas = [.. _famParDoc.FamilyManager.GetParameters()
                    .Where(p => p.IsShared)
                    .Select(p => new FamilyParameterData(p))];
            }
            catch (Exception ex)
            {
                message = $"Ошибка при чтении параметров из семейства:\n\n{ex.Message}";
                return Result.Failed;
            }
            _famParDoc.Close();

            #endregion

            #region Составление списка параметров
            //Параметры, которые добавляются всегда
            _addableParameterDatas = 
                [
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_RowHeight), PG_GRAPHICS, false),

                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name), PG_TEXT, true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_NameKM), PG_TEXT, true)
                    { Formula = $"if(0 = 1, \"\", {_fm.get_Parameter(Guid.Parse(RevitParameters.ADSK_Identity_Name))?.Definition.Name
                    ?? _allOrderedParameterDatas.Find(d => d.Guid.ToString() == RevitParameters.ADSK_Identity_Name).NameCreation })"},
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_SheetReference), PG_TEXT, true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_SheetReferenceКМ), PG_TEXT, true)
                    { Formula = $"if(0 = 1, \"\", {_fm.get_Parameter(Guid.Parse(RevitParameters.ADSK_Identity_SheetReference))?.Definition.Name
                    ?? _allOrderedParameterDatas.Find(d => d.Guid.ToString() == RevitParameters.ADSK_Identity_SheetReference).NameCreation })"},
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_SheetReferenceItem), PG_TEXT, true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_NameItem), PG_TEXT, true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_SheetReferenceConstr), PG_TEXT, true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_NameConstr), PG_TEXT, true),

                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_SheetSet), PG_GENERAL, true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_Level), PG_GENERAL, true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_BuildingSection), PG_GENERAL, true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Building), PG_GENERAL, true),

                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mass), PG_DATA, false),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_MainItemElement), PG_DATA, true)
                    { DefaultValue = "0" },
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_MainConstrElement), PG_DATA, true)
                    { DefaultValue = "0" },

                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mark_Item), PG_IDENTITY_DATA, true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mark_Construction), PG_IDENTITY_DATA, true),
                ];

            //Параметры, добавляемые по сущности семейства
            switch (_familyKind)
            {
                case FamilyKind.Fasteners:
                case FamilyKind.MultiFasteners:
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Amount), PG_COUPLER_ARRAY, false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Short), PG_TEXT, false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Dims_InRunningMeters), PG_DATA, true)
                    { Formula = "0 = 1" });
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_ElemTypeKM), PG_DATA, true)
                    { Formula = "70" });
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_MassCountType), PG_DATA, true)
                    { Formula = $"if({_fm.get_Parameter(Guid.Parse(RevitParameters.ADSK_Mass))?.Definition.Name
                    ?? _allOrderedParameterDatas.Find(d => d.Guid.ToString() == RevitParameters.ADSK_Mass).NameCreation } > 0, 4, 0)"});
                    break;

                case FamilyKind.SteelDetails:
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_StructureProfile), PG_TEXT, false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Prefix), PG_TEXT, false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Text1), PG_TEXT, false));

                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Material), PG_MATERIALS, true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Material_Reference), PG_MATERIALS, false));

                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Dims_InRunningMeters), PG_DATA, true)
                    { DefaultValue = _fm.get_Parameter(Guid.Parse(RevitParameters.ADSK_Dims_InRunningMeters)) == null ? "0" : null });
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_ElemTypeKM), PG_DATA, true)
                    { Formula = "4" });
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_StructureGrouping), PG_DATA, true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_MassCountType), PG_DATA, true)
                    { Formula = "4" });
                    
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_MassPerLength), PG_DATA, true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mark_ElemTakeoff), PG_IDENTITY_DATA, true));
                    break;

                case FamilyKind.MultiSteelDetails:
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Amount), PG_COUPLER_ARRAY, false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_StructureProfile), PG_TEXT, false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Prefix), PG_TEXT, false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Text1), PG_TEXT, false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Material), PG_MATERIALS, true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Material_Reference), PG_MATERIALS, false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Dims_InRunningMeters), PG_DATA, true)
                    { DefaultValue = _fm.get_Parameter(Guid.Parse(RevitParameters.ADSK_Dims_InRunningMeters)) == null ? "0" : null });
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_ElemTypeKM), PG_DATA, true)
                    { Formula = "40" });
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_StructureGrouping), PG_DATA, true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_MassCountType), PG_DATA, true)
                    { Formula = "4" });
                    
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_MassPerLength), PG_DATA, true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mark_ElemTakeoff), PG_IDENTITY_DATA, true));
                    break;
            }

            if (_doc.Title.Contains("Пластина"))
                _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.OLP_MassPerSquare), PG_DATA, true));

            #endregion

            Dictionary<string, BuiltInParameterGroup> regroupMap = _allOrderedParameterDatas.ToDictionary(d => d.Guid.ToString(), d => d.ParGroup);

            using (Transaction tx = new(_doc, "OLP: Добавление общих параметров"))
            {
                tx.Start();

                foreach (FamilyParameterData data in _addableParameterDatas)
                {
                    data.FamParameter = _fm.GetOrCreateFamilyParameter(data, out bool isExist);
                    if (isExist) _existParameterDatas.Add(data);
                    if (!string.IsNullOrEmpty(data.DefaultValue)) _fm.SetParameterDefaultValue(data.FamParameter, data.DefaultValue);
                    if (!string.IsNullOrEmpty(data.Formula))  _fm.SetFormula(data.FamParameter, data.Formula);
                }

                //Корректировка групп и финальная сортировка
                _fm.RegroupParameters(regroupMap);
                _fm.ReorderParametersByNameList([.. _allOrderedParameterDatas.Select(d => d.NameCreation)]);

                FamilyParameter tablePar = _fm.get_Parameter("ТВ");
                if (tablePar != null)
                {
                    tablePar = _fm.ReplaceParameter(tablePar, 
                        FamilyParameterData.GetExternalDefinition(Guid.Parse(RevitParameters.OLP_Sheet_Comment)), INVALID, false);
                    _fm.ReplaceParameter(tablePar, "LT", INVALID, false);
                    _doc.Delete(new FilteredElementCollector(_doc).OfClass(typeof(SharedParameterElement))
                        .Cast<SharedParameterElement>().First(s => s.GuidValue.ToString() == RevitParameters.OLP_Sheet_Comment).Id);
                }    

                tx.Commit();
            }

            if (_existParameterDatas.Any()) MessageBox.Show("Cледующие параметры уже существуют:\n\n" 
                + string.Join("\n", _existParameterDatas.Select(d => d.NameCreation).ToList()), "Предупреждение");

            return Result.Succeeded;
        }
    }
}
