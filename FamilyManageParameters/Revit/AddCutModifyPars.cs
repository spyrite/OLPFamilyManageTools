using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace OLPFamilyManageTools.FamilyManageParameters.Revit
{
    

    [Transaction(TransactionMode.Manual)]
    public class AddCutModifyPars : IExternalCommand
    {
        public static readonly List<string> CutAngleParameterNames = new List<string>
        {
            "Подрезка_Начало.Гор",
            "Подрезка_Начало.Верт",
            "Подрезка_Конец.Гор",
            "Подрезка_Конец.Верт",
        };

        public static readonly List<string> CutLengthParameterNames = new List<string>
        {
            "Подрезка_Начало.Верх.Слева",
            "Подрезка_Начало.Верх.Справа",
            "Подрезка_Начало.Низ.Слева",
            "Подрезка_Начало.Низ.Справа",
            "Подрезка_Конец.Верх.Слева",
            "Подрезка_Конец.Верх.Справа",
            "Подрезка_Конец.Низ.Слева",
            "Подрезка_Конец.Низ.Справа",
        };

        private List<string> _failedParNames;
        private UIDocument _uidoc;
        private Document _doc;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            _uidoc = commandData.Application.ActiveUIDocument;
            _doc = _uidoc.Document;

            if (!_doc.IsFamilyDocument)
            {
                message = "Активный документ не является семейством. Команда отменена.";
                return Result.Cancelled;
            }

            _failedParNames = [];
                        FamilyManager fm = _doc.FamilyManager;
            using (Transaction tx = new(_doc, "RevitOSA: Добавление параметров регулирования подрезки"))
            {
                tx.Start();

                foreach (string parName in CutAngleParameterNames)
                {
#if R2023 || R2024 || R2025
                    try { fm.AddParameter(parName, GroupTypeId.Geometry, SpecTypeId.Angle, true); }
#else
                    try { fm.AddParameter(parName, BuiltInParameterGroup.PG_GEOMETRY, ParameterType.Angle, true); }
#endif
                    catch { _failedParNames.Add(parName); }
                }

                foreach (string parName in CutLengthParameterNames)
                {
#if R2023 || R2024 || R2025
                    try { fm.AddParameter(parName, new ForgeTypeId(), SpecTypeId.Length, true); }
#else
                    try { fm.AddParameter(parName, BuiltInParameterGroup.INVALID, ParameterType.Length, true); }
#endif
                    catch { _failedParNames.Add(parName); }
                }

                tx.Commit();
            }

            if (_failedParNames.Any()) MessageBox.Show("Не удалось добавить следующие параметры:\n" + _failedParNames);

            return Result.Succeeded;
        }
    }
}
