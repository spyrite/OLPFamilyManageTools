using Autodesk.Revit.DB;
using OLPFamilyManageTools.FamilyManageParameters.Properties;
using System;
using System.Collections.Generic;

namespace OLPFamilyManageTools.FamilyManageParameters.Resources
{
    public enum AddableParameterDataMode
    {
        ForPartialSchedulePars = 0,
        ForNegativeValueDim = 1,
    }

    public class Datas
    {
        public class AddableParameterData
        {
            private readonly string _replace1;
            private readonly string _replace2;

            public string PartName;
            public Guid AssociateGuid;
            public FamilyParameter FamParameter;

            public string DefName => FamParameter?.Definition.Name ?? string.Empty;
            public ParameterType ParType => FamParameter?.Definition.ParameterType ?? ParameterType.Invalid;
            public string FullName => (PartName.StartsWith("_") ? _replace1 : string.Empty) + (PartName.Replace("<...>", _replace2));

            public AddableParameterData()
            {
                _replace1 = AddPartialSchedulePars.Default.ParametersPrefix;
                _replace2 = AddPartialSchedulePars.Default.ParametersSuffix;
            }

            public AddableParameterData(AddableParameterDataMode mode)
            {
                switch (mode)
                {
                    case AddableParameterDataMode.ForPartialSchedulePars:
                        _replace1 = AddPartialSchedulePars.Default.ParametersPrefix;
                        _replace2 = AddPartialSchedulePars.Default.ParametersSuffix;
                        break;
                    case AddableParameterDataMode.ForNegativeValueDim:
                        _replace1 = string.Empty;
                        _replace2 = CreateNegativeValueDimensionAbility.Default.ParameterName;
                        break;
                }
                
            }
        }

        public struct FamilyParameterData
        {
            public FamilyParameter Parameter { get; set; }
            public string NewName { get; set; }
            public bool IsInstance { get; set; }
            public ExternalDefinition ExternalDefinition { get; set; }
            public string SourceName;
            public Guid Guid;
            public string GuidAsString;
#if R2023 || R2024 || R2025
        public ForgeTypeId GroupTypeId;
        public ForgeTypeId SpecTypeId;
#else
            public BuiltInParameterGroup GroupTypeId;
            public ParameterType SpecTypeId;
#endif
            public List<Parameter> AssociatedParameters;
        }
    }
}
