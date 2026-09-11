using Autodesk.Revit.DB;
using OLPFamilyManageTools.FamilyManageParameters.Properties;
using System;
using System.Collections.Generic;
using System.Linq;


namespace OLPFamilyManageTools.FamilyManageParameters.Resources
{
    public enum FamilyParameterDataMode
    {
        ForPartialSchedulePars = 0,
        ForNegativeValueDim = 1,
        ForItemConstructionLogic = 2,
        NotDefined = 3
    }

    public class FamilyParameterData
    {
        //Константы
        private static readonly Dictionary<string, BuiltInParameterGroup> _groupNameGroupMapping = new()
        {
            { "Строительство", BuiltInParameterGroup.PG_CONSTRUCTION },
            { "Набор арматурных стержней", BuiltInParameterGroup.PG_REBAR_ARRAY },
            { "Набор", BuiltInParameterGroup.PG_COUPLER_ARRAY },
            { "Графика", BuiltInParameterGroup.PG_GRAPHICS },
            { "Текст", BuiltInParameterGroup.PG_TEXT },
            { "Материалы и отделка", BuiltInParameterGroup.PG_MATERIALS },
            { "Несущие конструкции", BuiltInParameterGroup.PG_STRUCTURAL },
            { "Размеры", BuiltInParameterGroup.PG_GEOMETRY },
            { "Расчет несущих конструкций", BuiltInParameterGroup.PG_STRUCTURAL_ANALYSIS },
            { "Идентификация", BuiltInParameterGroup.PG_IDENTITY_DATA },
            { "Результаты анализа", BuiltInParameterGroup.PG_ANALYSIS_RESULTS },
            { "Общие", BuiltInParameterGroup.PG_GENERAL },
            { "Данные", BuiltInParameterGroup.PG_DATA },
            { "Видимость", BuiltInParameterGroup.PG_VISIBILITY },
            { "Общая легенда", BuiltInParameterGroup.PG_OVERALL_LEGEND },
            { "Прочее", BuiltInParameterGroup.INVALID }
        };

        //Поля
        private static List<ExternalDefinition> _extDefinitions;
        private readonly FamilyParameterDataMode _dataMode;
        private readonly string _replace1;
        private readonly string _replace2;

        //Свойства
        public bool IsInitialized { get => _extDefinitions != null; }
        public ExternalDefinition ExternalDefinition { get; set; }
        public FamilyParameter FamParameter { get; set; }
        public Guid AssociateGuid { get; set; }
        public Guid Guid { get; set; }


        public string NamePart { get; set; }
        public string NameDef => FamParameter?.Definition.Name ?? string.Empty;
        public ParameterType ParTypeDef => FamParameter?.Definition.ParameterType ?? ParameterType.Invalid;

#if R2023 || R2024 || R2025
        public ForgeTypeId ParGroup;
        public ForgeTypeId ParType;
#else
        public BuiltInParameterGroup ParGroup;
        public ParameterType ParType;
        public bool IsInstance { get; set; }
#endif

        private string _nameCreation;
        public string NameCreation
        {
            get
            {
                return _dataMode switch
                {
                    FamilyParameterDataMode.ForPartialSchedulePars
                    or FamilyParameterDataMode.ForNegativeValueDim
                    or FamilyParameterDataMode.ForItemConstructionLogic
                        => (NamePart.StartsWith("_") ? _replace1 : string.Empty) + NamePart.Replace("<...>", _replace2),
                    _ => _nameCreation,
                };
            }
            set => _nameCreation = value;
        }
        public string DefaultValue { get; set; }
        public string Formula { get; set; }

        //Конструкторы
        public FamilyParameterData(FamilyParameterDataMode dataMode)
        {
            _dataMode = dataMode;
            switch (dataMode)
            {
                case FamilyParameterDataMode.ForPartialSchedulePars:
                case FamilyParameterDataMode.ForItemConstructionLogic:
                    _replace1 = AddPartialSchedulePars.Default.ParametersPrefix;
                    _replace2 = AddPartialSchedulePars.Default.ParametersSuffix;
                    break;
                case FamilyParameterDataMode.ForNegativeValueDim:
                    _replace1 = string.Empty;
                    _replace2 = CreateNegativeValueDimensionAbility.Default.ParameterName;
                    break;
                case FamilyParameterDataMode.NotDefined:
                    break;
            }
        }

        public FamilyParameterData(Guid guid, BuiltInParameterGroup parGroup, bool isInstance)
        {
            _dataMode = FamilyParameterDataMode.NotDefined;
            ExternalDefinition = GetExternalDefinition(guid);
            Guid = guid;
            NameCreation = ExternalDefinition?.Name ?? string.Empty;
            ParGroup = parGroup;
            ParType = ExternalDefinition?.ParameterType ?? ParameterType.Text;
            IsInstance = isInstance;
        }

        public FamilyParameterData(string name, string parGroupName, bool isInstance)
        {
            _dataMode = FamilyParameterDataMode.NotDefined;
            ExternalDefinition = GetExternalDefinition(name);
            Guid = ExternalDefinition?.GUID ?? Guid.Empty;
            NameCreation = name;
            ParGroup = GetBuiltInParameterGroup(parGroupName);
            ParType = ExternalDefinition?.ParameterType ?? ParameterType.Text;
            IsInstance = isInstance;
        }

        public FamilyParameterData(FamilyParameter famPar)
        {
            _dataMode = FamilyParameterDataMode.NotDefined;
            FamParameter = famPar;
            ExternalDefinition = famPar.IsShared ? GetExternalDefinition(famPar.GUID) : null;
            Guid = famPar.IsShared ? famPar.GUID : Guid.Empty;
            NameCreation = ExternalDefinition != null ? ExternalDefinition.Name : famPar.Definition.Name;
            ParGroup = famPar.Definition.ParameterGroup;
            ParType = famPar.Definition.ParameterType;
            IsInstance = famPar.IsInstance;
        }

        public static bool InitializeForShared(Document doc, string sharedParametersFilename)
        {
            string oldSPF = doc.Application.SharedParametersFilename;
            doc.Application.SharedParametersFilename = sharedParametersFilename;

            DefinitionFile definitionFile = doc.Application.OpenSharedParameterFile();
            _extDefinitions = definitionFile?.Groups.SelectMany(g => g.Definitions).OfType<ExternalDefinition>().ToList();

            doc.Application.SharedParametersFilename = oldSPF;
            return _extDefinitions != null;
        }

        public static ExternalDefinition GetExternalDefinition(Guid parameterGuid)
            => _extDefinitions?.Find(d => d.GUID == parameterGuid);

        public static ExternalDefinition GetExternalDefinition(string parameterName)
            => _extDefinitions?.Find(d => d.Name == parameterName);

        public static Guid GetGuidByName(string parameterName)
            => _extDefinitions?.Find(d => d.Name == parameterName)?.GUID ?? Guid.Empty;

        public static BuiltInParameterGroup GetBuiltInParameterGroup(string parGroupName)
            => _groupNameGroupMapping.TryGetValue(parGroupName, out BuiltInParameterGroup group) ? group : BuiltInParameterGroup.INVALID;
    }
}
