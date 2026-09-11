using Autodesk.Revit.DB;
using OLPFamilyManageTools.FamilyStandardsAdapter.Caching;
using OLPFamilyManageTools.FamilyStandardsAdapter.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OLPFamilyManageTools.FamilyStandardsAdapter.Utils
{
    public static class AdaptUtils
    {
        public enum Response
        {
            OK,
            FailedAdaptFamilySharedParameters,
            FailedReshareFamilyParameters
        }

        public struct LinePatternData
        {
            public LinePattern LP;
            public double Segment1Length;
            public double Segment2Length;
        }



        public static void ReplaceRefPlaneLinePatternElementByDash4(Document doc, out ElementId rpCatLPEId)
        {
            rpCatLPEId = Category.GetCategory(doc, BuiltInCategory.OST_CLines).GetLinePatternId(GraphicsStyleType.Projection);
            FilteredElementCollector collector = new FilteredElementCollector(doc).OfClass(typeof(LinePatternElement));
            foreach (LinePatternElement lpe in collector) lpe.Name += "_temp";
            foreach (LinePatternElement lpe in collector)
            {
                if (lpe.Id == rpCatLPEId)
                {
                    LinePattern lp = lpe.GetLinePattern();
                    List<LinePatternSegment> lpSegments = lp.GetSegments().ToList();
#if COMPANY_FP
                    lpSegments.First().Length = 3.5 / 304.8;
#else
                    lpSegments.First().Length = 3 / 304.8;
#endif
                    lpSegments.Last().Length = 2 / 304.8;
                    lp.SetSegments(lpSegments);
                    lpe.SetLinePattern(lp);
#if COMPANY_FP
                    lpe.Name = LinePatterns.dash4_Name;
#else
                    lpe.Name = LinePatterns.dash3_Name;
#endif
                }
            }
        }


    }
}
