using Autodesk.Revit.DB;
using System.Collections.Generic;

namespace OLPFamilyManageTools.FamilyManageParameters.Customs
{
    public static class ListExtensions
    {
        public static ReferenceArray ToReferenceArray(this List<Reference> list)
        {
            ReferenceArray refArray = new();
            list.ForEach(r => refArray.Append(r));
            return refArray;
        }
    }
}
