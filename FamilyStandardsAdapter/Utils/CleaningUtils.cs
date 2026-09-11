using Autodesk.Revit.DB;
using OLPFamilyManageTools.FamilyStandardsAdapter.Resources;
using System;
using System.Collections.Generic;

namespace OLPFamilyManageTools.FamilyStandardsAdapter.Utils
{
    public static class CleaningUtils
    {
        //ВНИМАНИЕ! Данный метод использует собственные транзации!
        public static void CleanFamilySharedParameterElements(FamilyParametersData familyParametersData, out Dictionary<string, string> removedSPEs)
        {
            removedSPEs = new Dictionary<string, string>();

            foreach (Document doc in familyParametersData.Docs)
            {
                List<ElementId> speIdsToDelete = new List<ElementId>();
                foreach (SharedParameterElement spe in new FilteredElementCollector(doc).OfClass(typeof(SharedParameterElement)))
                    if (!familyParametersData.Names.Contains(spe.Name) && !familyParametersData.GuidsAsStrings.Contains(spe.GuidValue.ToString()))
                    {
                        speIdsToDelete.Add(spe.Id);
                        if (!removedSPEs.ContainsKey(spe.Name))
                            removedSPEs.Add(spe.Name, spe.GuidValue.ToString());
                    }

                using (Transaction tx = new Transaction(doc))
                {
                    FailureHandlingOptions failureHandlingOptions = tx.GetFailureHandlingOptions();
                    failureHandlingOptions.SetForcedModalHandling(false);
                    tx.SetFailureHandlingOptions(failureHandlingOptions);

                    tx.Start("Очистка общих параметров в документе: " + doc.Title);
                    doc.Delete(speIdsToDelete);
                    tx.Commit();
                }
            }
        }

        public static void DeleteAllUnused(Document doc)
        {
#if R2024
            ISet<ElementId> unusedElementIds = doc.GetUnusedElements(new HashSet<ElementId>());
            while (unusedElementIds.Any())
            {
                try 
                {
                    doc.Delete(unusedElementIds);
                    unusedElementIds = doc.GetUnusedElements(new HashSet<ElementId>());
                }
                catch { break; }
            }
#endif
        }

        public static void DeleteFamilyContentAllItems(Document doc, Type contentType, List<ElementId> excludionIds, out List<string> removedItems)
        {
            if (excludionIds == null) excludionIds = new List<ElementId>();
            removedItems = new List<string>();
            List<ElementId> itemIdToDelete = new List<ElementId>();
            if (doc.IsFamilyDocument)
            {
                foreach (Element elem in new FilteredElementCollector(doc).OfClass(contentType))
                {
                    if (!elem.Name.Contains("<") && !excludionIds.Contains(elem.Id))
                    {
                        removedItems.Add(elem.Name);
                        itemIdToDelete.Add(elem.Id);
                    }
                }
                doc.Delete(itemIdToDelete);
            }
        }
    }
}
