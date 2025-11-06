using Autodesk.Revit.DB;

namespace OLPFamilyManageTools.FamilyManageParameters.Customs
{
    public static class ReferenceExtensions
    {
        public static Element GetElement(this Reference reference, Document doc) => doc.GetElement(reference);
    }
}
