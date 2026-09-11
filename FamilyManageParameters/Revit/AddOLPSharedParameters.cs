using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using OLPFamilyManageTools.FamilyManageParameters.Customs;
using OLPFamilyManageTools.FamilyManageParameters.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

using static OLPFamilyManageTools.FamilyManageParameters.Properties.AddOLPSharedParameters;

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
        
        private UIDocument _uidoc;
        private Document _doc;
        private FamilyManager _fm;
        private FamilyKind _familyKind;
        private List<FamilyParameterData> _addableParameterDatas;

        private List<string> _existParNames;
        private List<string> _orderedSharedParameters;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            #region Инициализация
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
            _existParNames = [];
            _familyKind = int.TryParse(_doc.Title.Split('_').First(), out int modeInt) 
                && modeInt >= 311 && modeInt <= 314
                ? (FamilyKind)modeInt 
                : FamilyKind.Unknow;

            // ИСПРАВЛЕНИЕ 1: Безопасный синхронный вызов HTTP-запроса с обработкой ошибок
            try
            {
                _orderedSharedParameters = GoogleSheetParameterReader
                    .GetOrderedParameterDatasAsync("1HWJAeUqj0wW3_f4OnZuA-kiK1delH4Q33Pr-RUsy1r4")
                    .GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                message = $"Ошибка при загрузке параметров из Google Таблицы: {ex.Message}";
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

            using(Transaction tx = new(_doc, "OLP: Добавление общих параметров"))
            {
                tx.Start();

                //Добавление параметров
                foreach (FamilyParameterData fpd in _addableParameterDatas)
                {
                    FamilyParameter fPar = _fm.GetOrCreateFamilyParameter(fpd, out bool isExist);
                    if (isExist) _existParNames.Add(fPar.Definition.Name);
                }

                //Перегруппировка параметров
                _fm.RegroupParameters();

                //Пересортировка параметров
                _fm.ReorderParametersByNameList(_orderedSharedParameters);

                tx.Commit();
            }          

            if (_existParNames.Any()) MessageBox.Show("Cледующие параметры уже существуют:\n\n" + string.Join("\n", _existParNames), "Предупреждение");

            return Result.Succeeded;
        }
    }
}
