using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using static OLPFamilyManageTools.FamilyManageParameters.Resources.RevitParameters;


namespace OLPFamilyManageTools.FamilyManageParameters.Resources
{
    public static class FamilyStandardParameters
    {
        //Поля
        private static Dictionary<string, Definition> definitionsByGuid;

#if R2023 || R2024 || R2025
        private static readonly Dictionary<string, ForgeTypeId> definitionGroupTypeIds = new Dictionary<string, ForgeTypeId>
        {
            { p_Mark_Complicate_Length1, GroupTypeId.OverallLegend },
            { p_Mark_Complicate_Length2, GroupTypeId.OverallLegend },
            { p_Mark_Complicate_Length3, GroupTypeId.OverallLegend },
            { p_Mark_Complicate_Text1, GroupTypeId.OverallLegend },
            { p_Mark_Complicate_Text2, GroupTypeId.OverallLegend },
            { p_Identity_Zone, GroupTypeId.IdentityData },
            { p_Identity_Section, GroupTypeId.IdentityData },
            { p_Amount, GroupTypeId.Constraints },
            { p_Dims_InRunningMeters, GroupTypeId.Geometry },
            { p_Dims_Length, GroupTypeId.Geometry },
            { p_Mass, GroupTypeId.Data },
            { p_Mark_Construction, GroupTypeId.IdentityData },
            { p_Mark_Item, GroupTypeId.IdentityData },
            { p_Material, GroupTypeId.Materials },
            { p_Identity_Name, GroupTypeId.OverallLegend },
            { p_Identity_SheetReference, GroupTypeId.OverallLegend }
        };
#else
        private static readonly Dictionary<string, BuiltInParameterGroup> _groups = new()
            {
                { ADSK_Amount, BuiltInParameterGroup.PG_COUPLER_ARRAY },
                { ADSK_RowHeight, BuiltInParameterGroup.PG_GRAPHICS },

                { ADSK_Identity_SheetReference, BuiltInParameterGroup.PG_TEXT },
                { ADSK_Identity_Name, BuiltInParameterGroup.PG_TEXT },
                { OLP_Identity_SheetReferenceКМ, BuiltInParameterGroup.PG_TEXT },
                { OLP_Identity_NameKM, BuiltInParameterGroup.PG_TEXT },
                { ADSK_Identity_Name_Short, BuiltInParameterGroup.PG_TEXT },
                { ADSK_Identity_Name_StructureProfile, BuiltInParameterGroup.PG_TEXT },
                { ADSK_Identity_Name_Text1, BuiltInParameterGroup.PG_TEXT },
                { ADSK_Identity_Name_Prefix, BuiltInParameterGroup.PG_TEXT },
                { OLP_Identity_SheetReferenceItem, BuiltInParameterGroup.PG_TEXT },
                { OLP_Identity_NameItem, BuiltInParameterGroup.PG_TEXT },
                { OLP_Identity_SheetReferenceConstr, BuiltInParameterGroup.PG_TEXT },
                { OLP_Identity_NameConstr, BuiltInParameterGroup.PG_TEXT },

                { ADSK_Material_Reference, BuiltInParameterGroup.PG_MATERIALS },
                { ADSK_Material_CountType, BuiltInParameterGroup.PG_MATERIALS },
                { ADSK_Material_Units, BuiltInParameterGroup.PG_MATERIALS },
                { ADSK_Material, BuiltInParameterGroup.PG_MATERIALS },
                { OLP_Material_Code, BuiltInParameterGroup.PG_MATERIALS },

                { p_Dims_Diameter, BuiltInParameterGroup.PG_GEOMETRY },
                { p_Dims_Elevation, BuiltInParameterGroup.PG_GEOMETRY },
                { p_Dims_Height, BuiltInParameterGroup.PG_GEOMETRY },
                { p_Dims_Length, BuiltInParameterGroup.PG_GEOMETRY },
                { p_Dims_Thickness, BuiltInParameterGroup.PG_GEOMETRY },
                { p_Dims_Width, BuiltInParameterGroup.PG_GEOMETRY },

                { ADSK_Identity_SheetSet, BuiltInParameterGroup.PG_GENERAL },
                { OLP_Identity_Level, BuiltInParameterGroup.PG_GENERAL },
                { OLP_Identity_BuildingSection, BuiltInParameterGroup.PG_GENERAL },
                { ADSK_Identity_Building, BuiltInParameterGroup.PG_GENERAL },


                { ADSK_Dims_InRunningMeters, BuiltInParameterGroup.PG_DATA },
                { ADSK_Data_ElemTypeKM, BuiltInParameterGroup.PG_DATA },
                { ADSK_Data_StructureGrouping, BuiltInParameterGroup.PG_DATA },
                { ADSK_Data_MassCountType, BuiltInParameterGroup.PG_DATA },
                { ADSK_MassPerLength, BuiltInParameterGroup.PG_DATA },
                { OLP_MassPerSquare, BuiltInParameterGroup.PG_DATA },
                { ADSK_Mass, BuiltInParameterGroup.PG_DATA },
                { ADSK_Identity_MainItemElement, BuiltInParameterGroup.PG_DATA },
                { ADSK_Identity_MainConstrElement, BuiltInParameterGroup.PG_DATA },
                { OLP_FamVersion, BuiltInParameterGroup.PG_DATA },

                { ADSK_Mark_ElemTakeoff, BuiltInParameterGroup.PG_IDENTITY_DATA },
                { ADSK_Mark_Item, BuiltInParameterGroup.PG_IDENTITY_DATA },
                { ADSK_Mark_Construction, BuiltInParameterGroup.PG_IDENTITY_DATA },

            };
        public static Dictionary<string, BuiltInParameterGroup> Groups { get => _groups; }
#endif


        #region VERY OLD
        /*
        public static readonly List<string> LintelElementTypeParameterNames = new List<string>
        {
            "Перемычка 1",
            "Перемычка 2",
            "Перемычка 3",
            "Перемычка 4",
            "Перемычка 5",
            "Перемычка 6",
            "Перемычка 7",
            "Перемычка 8",
            "Перемычка 9"
        };

        public static readonly List<string> LintelElementPositionParameterNames = new List<string>
        {
            "Перемычка 1_Привязка снаружи",
            "от 1й до 2й",
            "от 2й до 3й",
            "от 3й до 4й",
            "от 4й до 5й",
            "от 5й до 6й",
            "от 6й до 7й",
            "от 7й до 8й",
            "от 8й до 9й",
            "Перемычка 1_Смещение вниз"
        };

        public static FamilyParameterData MassDensity = new FamilyParameterData
        {
#if COMPANY_FP
            SourceName = "Плотность материала",
#else
            NameCreation = "Материал_Плотность",
#endif
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.Materials,
            SpecTypeId = SpecTypeId.MassDensity
#else
            ParGroup = BuiltInParameterGroup.PG_MATERIALS,
            ParType = ParameterType.MassDensity
#endif
        };
        public static FamilyParameterData SectionArea = new FamilyParameterData
        {
            NameCreation = "Площадь сечения",
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.AnalysisResults,
            SpecTypeId = SpecTypeId.Area,
#else
            ParGroup = BuiltInParameterGroup.PG_ANALYSIS_RESULTS,
            ParType = ParameterType.Area
#endif
        };
        public static FamilyParameterData SubComponentVisibility = new FamilyParameterData
        {
            NameCreation = "Видимость деталей",
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.Visibility,
            SpecTypeId = SpecTypeId.Boolean.YesNo,
#else
            ParGroup = BuiltInParameterGroup.PG_VISIBILITY,
            ParType = ParameterType.YesNo
#endif
        };
        public static FamilyParameterData SubComponentMaterial = new FamilyParameterData
        {
            NameCreation = "Материал деталей",
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.Materials,
            SpecTypeId = SpecTypeId.Reference.Material,
#else
            ParGroup = BuiltInParameterGroup.PG_MATERIALS,
            ParType = ParameterType.Material
#endif
        };
        public static FamilyParameterData Material = new FamilyParameterData
        {
            NameCreation = "Материал",
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.Materials,
            SpecTypeId = SpecTypeId.Reference.Material
#else
            ParGroup = BuiltInParameterGroup.PG_MATERIALS,
            ParType = ParameterType.Material
#endif
        };
        public static FamilyParameterData Length_Nominal = new FamilyParameterData
        {
            NameCreation = "Длина_Номинальная",
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.Geometry,
            SpecTypeId = SpecTypeId.Length,
#else
            ParGroup = BuiltInParameterGroup.PG_GEOMETRY,
            ParType = ParameterType.Length
#endif
        };
        public static FamilyParameterData Length_Model = new FamilyParameterData
        {
            NameCreation = "Длина_Конструктивная",
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.Geometry,
            SpecTypeId = SpecTypeId.Length,
#else
            ParGroup = BuiltInParameterGroup.PG_GEOMETRY,
            ParType = ParameterType.Length
#endif
        };
        public static FamilyParameterData Width_Nominal = new FamilyParameterData
        {
            NameCreation = "Ширина_Номинальная",
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.Geometry,
            SpecTypeId = SpecTypeId.Length,
#else
            ParGroup = BuiltInParameterGroup.PG_GEOMETRY,
            ParType = ParameterType.Length
#endif
        };
        public static FamilyParameterData Width_Model = new FamilyParameterData
        {
            NameCreation = "Ширина_Конструктивная",
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.Geometry,
            SpecTypeId = SpecTypeId.Length,
#else
            ParGroup = BuiltInParameterGroup.PG_GEOMETRY,
            ParType = ParameterType.Length
#endif
        };
        public static FamilyParameterData Height = new FamilyParameterData
        {
            NameCreation = "Высота",
#if R2023 || R2024 || R2025
            GroupTypeId = GroupTypeId.Geometry,
            SpecTypeId = SpecTypeId.Length,
#else
            ParGroup = BuiltInParameterGroup.PG_GEOMETRY,
            ParType = ParameterType.Length
#endif
        };
        */
        #endregion

        /// <summary>
        /// Открывает указанный файл общих параметров (ФОП) и считывает его ExternalDefinitions.
        /// </summary>
        /// <param name="doc">Активный документ Revit.</param>
        /// <param name="sharedParametersFilename">Полный путь к файлу общих параметров, включая его имя.</param>
        /// <returns>Коллекция считанных ExternalDefinitions или null, если файл не удалось открыть.</returns>
        /// <exception cref="System.IO.FileNotFoundException">Выбрасывается, если указанный файл не существует.</exception>
        public static void InitializeForShared(Document doc, string sharedParametersFilename)
        {
            string oldSPF = doc.Application.SharedParametersFilename;
            doc.Application.SharedParametersFilename = sharedParametersFilename;

            DefinitionFile definitionFile = doc.Application.OpenSharedParameterFile();

            definitionsByGuid = definitionFile?.Groups.SelectMany(g => g.Definitions).OfType<ExternalDefinition>()
                .ToDictionary(ed => ed.GUID.ToString(), ed => ed as Definition);

            doc.Application.SharedParametersFilename = oldSPF;
        }
    }
}
