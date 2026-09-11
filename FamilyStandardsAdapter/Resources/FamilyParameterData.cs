using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;

namespace OLPFamilyManageTools.FamilyStandardsAdapter.Resources
{
    public struct FamilyParameterData
    {
        public FamilyParameter Parameter { get; set; }
        public string NewName { get; set; }
        public bool IsInstance { get; set; }
        public ExternalDefinition ExternalDefinition { get; set; }
        public string SourceName;
        public Guid Guid;
        public string GuidAsString;
#if R2023 || R2024||R2025
        public ForgeTypeId GroupTypeId;
        public ForgeTypeId SpecTypeId;
#else
        public BuiltInParameterGroup GroupTypeId;
        public ParameterType SpecTypeId;
#endif
        public List<Parameter> AssociatedParameters;
    }
}
