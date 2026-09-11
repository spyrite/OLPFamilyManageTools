using Autodesk.Revit.ApplicationServices;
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
                _famParDoc = _app.OpenDocumentFile(ModelPathUtils.ConvertUserVisiblePathToModelPath(_familyWithParametersPath), new OpenOptions());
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

            #endregion

            #region Составление списка параметров
            //Параметры, которые добавляются всегда
            _addableParameterDatas = 
                [
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_RowHeight), false),

                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_NameKM), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_SheetReference), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_SheetReferenceКМ), true),

                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_SheetReferenceItem), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_NameItem), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_SheetReferenceConstr), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_NameConstr), true),

                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_SheetSet), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_Level), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.OLP_Identity_BuildingSection), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Building), true),

                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Dims_InRunningMeters), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_ElemTypeKM), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_MassCountType), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_MainItemElement), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_MainConstrElement), true),

                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mark_Item), true),
                    new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mark_Construction), true),
                ];

            //Параметры, добавляемые по сущности семейства
            switch (_familyKind)
            {
                case FamilyKind.Fasteners:
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Amount), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Short), false));
                    break;

                case FamilyKind.SteelDetails:
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_StructureProfile), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Prefix), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Text1), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Material), true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Material_Reference), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_StructureGrouping), true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.OLP_MassPerSquare), true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_MassPerLength), true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mass), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mark_ElemTakeoff), true));
                    break;

                case FamilyKind.MultiSteelDetails:
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Amount), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_StructureProfile), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Prefix), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Text1), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Material), true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Material_Reference), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Data_StructureGrouping), true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.OLP_MassPerSquare), true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_MassPerLength), true));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mass), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Mark_ElemTakeoff), true));
                    break;

                case FamilyKind.MultiFasteners:
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Amount), false));
                    _addableParameterDatas.Add(new FamilyParameterData(Guid.Parse(RevitParameters.ADSK_Identity_Name_Short), false));
                    break;
            }

            #endregion

            using (Transaction tx = new(_doc, "OLP: Добавление общих параметров"))
            {
                tx.Start();

                foreach (FamilyParameterData data in _addableParameterDatas)
                {
                    _fm.GetOrCreateFamilyParameter(data, out bool isExist);
                    if (isExist) _existParameterDatas.Add(data);
                }

                //Корректировка групп и финальная сортировка
                _fm.RegroupParameters(_existParameterDatas.ToDictionary(d => d.Guid.ToString(), d => d.ParGroup));
                _fm.ReorderParametersByNameList([.. _allOrderedParameterDatas.Select(d => d.NameCreation)]);

                tx.Commit();
            }

            if (_existParameterDatas.Any()) MessageBox.Show("Cледующие параметры уже существуют:\n\n" + string.Join("\n", _addableParameterDatas.Select(d => d.NameCreation)), "Предупреждение");

            return Result.Succeeded;
        }
    }
}
