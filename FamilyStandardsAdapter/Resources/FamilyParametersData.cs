using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OLPFamilyManageTools.FamilyStandardsAdapter.Resources
{
    public class FamilyParametersData
    {
        public List<string> Names { get; set; }
        public List<string> GuidsAsStrings { get; set; }
        public List<Document> Docs { get; set; }

        public FamilyParametersData(Document doc)
        {
            if (doc.IsFamilyDocument)
            {
                Names = [];
                GuidsAsStrings = [];
                Docs = [doc];

                Document fDoc;
                FamilyManager fM;
                int i = 0;
                while (i < Docs.Count)
                {
                    fDoc = Docs[i];
                    fM = fDoc.FamilyManager;
                    Names.AddRange([.. (from par in fM.Parameters.Cast<FamilyParameter>()
                                    select par.Definition.Name)]);
                    GuidsAsStrings.AddRange([.. (from par in fM.Parameters.Cast<FamilyParameter>()
                                             where par.IsShared
                                             select par.GUID.ToString())]);
                    Docs.AddRange([.. (from fam in new FilteredElementCollector(fDoc).OfClass(typeof(Family)).Cast<Family>()
                                   where int.TryParse(fam.Name.Split('_').First(), out _)
                                   select Docs[i].EditFamily(fam))]);
                    i++;
                }
            }
        }
    }
}
