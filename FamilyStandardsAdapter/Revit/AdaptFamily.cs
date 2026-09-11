using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using OLPFamilyManageTools.FamilyStandardsAdapter.Caching;
using OLPFamilyManageTools.FamilyStandardsAdapter.Resources;
using OLPFamilyManageTools.FamilyStandardsAdapter.Utils;
using System.Collections.Generic;

namespace OLPFamilyManageTools.FamilyStandardsAdapter.Revit
{
    [Transaction(TransactionMode.Manual)]
    public class AdaptFamily : IExternalCommand
    {
        private Dictionary<string, string> renamedPars;
        private List<string> unsharedPars;
        private Dictionary<string, string> removedSPEs;
        private List<string> removedItems;
        private FamilyParametersData familyParametersData;
        private ElementId referencePlaneLinePatternElementId;

        private UIDocument _uidoc;
        private Document _doc;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            _uidoc = commandData.Application.ActiveUIDocument;
            _doc = _uidoc.Document;


            if (_doc.IsFamilyDocument)
            {
                FamilyDocumentCache mainFDocCache = new FamilyDocumentCache(_doc);

                /*mainFDocCache.GetSubComponentFamilyDocsCache();
                foreach (FamilyDocumentCache fDocCache in mainFDocCache.SubComponentFamilyDocsCache)
                {
                    AdaptUtils.UnshareFamilySharedParameters(fDocCache);
                    fDocCache.Doc.LoadFamily(fDocCache.OwnerFamilyDocs[0], new FamilyLoadOptions());
                }*/

                using (Transaction tx = new Transaction(_doc))
                {
                    FailureHandlingOptions failureHandlingOptions = tx.GetFailureHandlingOptions();
                    failureHandlingOptions.SetForcedModalHandling(false);
                    tx.SetFailureHandlingOptions(failureHandlingOptions);

                    tx.Start("RevitOSA: Адаптация активного файла-семейства");

                    //AdaptUtils.AdaptFamilySharedParameters(_doc, out renamedPars, out unsharedPars);
                    //AdaptUtils.AddFamilyStandardParameters(mainFDocCache);
                    AdaptUtils.ReplaceRefPlaneLinePatternElementByDash4(_doc, out referencePlaneLinePatternElementId);

                    _doc.Regenerate();

                    tx.Commit();

                    //Сбор данных для очистки семейства вместе с вложенными семействами на всех уровнях происходит вне транзакции
                    familyParametersData = new FamilyParametersData(_doc);
                    //Очистка общих параметров использует собственные транзакции (содержатся внутри метода)
                    CleaningUtils.CleanFamilySharedParameterElements(familyParametersData, out removedSPEs);

                    tx.Start("RevitOSA: Очистка активного файла-семейства");

                    CleaningUtils.DeleteFamilyContentAllItems(_doc, typeof(Material), null, out removedItems);
                    CleaningUtils.DeleteFamilyContentAllItems(_doc, typeof(FillPatternElement), null, out removedItems);
                    CleaningUtils.DeleteFamilyContentAllItems(_doc, typeof(LinePatternElement), new List<ElementId> { referencePlaneLinePatternElementId }, out removedItems);
                    CleaningUtils.DeleteAllUnused(_doc);

                    tx.Commit();
                }
                return Result.Succeeded;
            }
            else
            {
                message = "Активный документ не является семейством. Команда отменена";
                return Result.Failed;
            }
        }
    }
}
