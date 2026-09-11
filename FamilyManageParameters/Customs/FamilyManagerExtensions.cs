using Autodesk.Revit.DB;
using OLPFamilyManageTools.FamilyManageParameters.Resources;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OLPFamilyManageTools.FamilyManageParameters.Customs
{
    public static class FamilyManagerExtensions
    {
#if R2023 || R2024 || R2025
        private FamilyParameter GetOrCreateFamilyParameter(string parName, ForgeTypeId groupTypeId, ForgeTypeId specTypeId, bool isIntance)
        {
            if (_existParNames.Contains(parName)) return _fm.get_Parameter(parName);
            else return _fm.AddParameter(parName, groupTypeId, specTypeId, true);
        }
#else

        /// <summary>
        /// Получает или создаёт параметр семейства по GUID (shared) или имени.
        /// </summary>
        /// <param name="fm">Менеджер семейства.</param>
        /// <param name="inputStr">GUID для ExternalDefinition или имя параметра.</param>
        /// <param name="parGroup">Группа параметров (BuiltInParameterGroup).</param>
        /// <param name="parType">Тип параметра (ParameterType).</param>
        /// <param name="isInstance">True — экземпляр, false — тип.</param>
        /// <param name="isExist">True — параметр существовал, false — создан заново.</param>
        /// <returns>Объект FamilyParameter.</returns>
        public static FamilyParameter GetOrCreateFamilyParameter(this FamilyManager fm, string inputStr, BuiltInParameterGroup parGroup, ParameterType parType, bool isInstance, out bool isExist)
        {
            /*if (Guid.TryParse(inputStr, out Guid guid))
            {
                ExternalDefinition extDef = FamilyParameterData.GetExternalDefinition(guid);
                List<Guid> existParGuids = [.. fm.GetParameters().Where(p => p.IsShared).Select(p => p.GUID)];
                isExist = existParGuids.Contains(guid);
                return isExist ? fm.get_Parameter(extDef) 
                    : fm.AddParameter(extDef, parGroup, isInstance);
            }
            else
            {
                List<string> existParNames = [.. fm.GetParameters().Select(p => p.Definition.Name)];
                isExist = existParNames.Contains(inputStr);
                return isExist ? fm.get_Parameter(inputStr) 
                    : fm.AddParameter(inputStr, parGroup, parType, isInstance);
            }*/

            // Оптимизация: получаем все параметры один раз перед циклом
            List<FamilyParameter> allParameters = [.. fm.GetParameters()];
            List<Guid> existParGuids = [.. allParameters.Where(p => p.IsShared).Select(p => p.GUID)];
            List<string> existParNames = [.. allParameters.Select(p => p.Definition.Name)];

            if (Guid.TryParse(inputStr, out Guid guid))
            {
                isExist = existParGuids.Contains(guid);
                return isExist ? fm.get_Parameter(guid)
                    : fm.AddParameter(FamilyParameterData.GetExternalDefinition(guid), parGroup, isInstance);
            }
            else
            {
                isExist = existParNames.Contains(inputStr);
                return isExist ? fm.get_Parameter(inputStr)
                    : fm.AddParameter(inputStr, parGroup, parType, isInstance);
            }
        }

        /// <summary>
        /// Получает или создаёт параметр семейства на основе FamilyParameterData.
        /// Автоматически определяет shared-параметр или обычный.
        /// </summary>
        /// <param name="fm">Менеджер семейства.</param>
        /// <param name="fpd">Экземпляр класса данных параметра (ExternalDefinition, NameCreation, ParGroup и т.д.).</param>
        /// <param name="isExist">True — параметр существовал, false — создан заново.</param>
        /// <returns>Объект FamilyParameter.</returns>
        public static FamilyParameter GetOrCreateFamilyParameter(this FamilyManager fm, FamilyParameterData fpd, out bool isExist)
        {
            /*if (fpd.ExternalDefinition != null)
            {
                List<Guid> existParGuids = [.. fm.GetParameters().Where(p => p.IsShared).Select(p => p.GUID)];
                isExist = existParGuids.Contains(fpd.ExternalDefinition.GUID);
                return isExist ? fm.get_Parameter(fpd.ExternalDefinition)
                    : fm.AddParameter(fpd.ExternalDefinition, fpd.ParGroup, fpd.IsInstance);
            }
            else
            {
                List<string> existParNames = [.. fm.GetParameters().Select(p => p.Definition.Name)];
                isExist = existParNames.Contains(fpd.NameCreation);
                return isExist ? fm.get_Parameter(fpd.NameCreation) 
                    : fm.AddParameter(fpd.NameCreation, fpd.ParGroup, fpd.ParType, fpd.IsInstance);
            }*/

            // Оптимизация: получаем все параметры один раз и кэшируем в словари для быстрого поиска O(1)
            List<FamilyParameter> allParameters = [.. fm.GetParameters()];
            Dictionary<Guid, FamilyParameter> sharedParamsByGuid = [];
            Dictionary<string, FamilyParameter> paramsByName = [];

            foreach (FamilyParameter par in allParameters)
            {
                if (par.IsShared && par.GUID != Guid.Empty) sharedParamsByGuid[par.GUID] = par;
                paramsByName[par.Definition.Name] = par;
            }

            if (fpd.ExternalDefinition != null)
            {
                isExist = sharedParamsByGuid.ContainsKey(fpd.ExternalDefinition.GUID);
                return isExist ? sharedParamsByGuid[fpd.ExternalDefinition.GUID]
                    : fm.AddParameter(fpd.ExternalDefinition, fpd.ParGroup, fpd.IsInstance);
            }
            else
            {
                isExist = paramsByName.ContainsKey(fpd.NameCreation);
                return isExist ? paramsByName[fpd.NameCreation]
                    : fm.AddParameter(fpd.NameCreation, fpd.ParGroup, fpd.ParType, fpd.IsInstance);
            }
        }

        /// <summary>
        /// Корректирует группы параметров семейства согласно словарю Groups из FamilyStandardParameters
        /// </summary>      
        /// <param name="parNameGuidGroupMapping">Словарь - маппинг BuiltInParameterGroup по имени параметра или его GUID в строчном представлении</param>
        public static void RegroupParameters(this FamilyManager fm, Dictionary<string, BuiltInParameterGroup> parNameGuidGroupMapping)
        {
            List<FamilyParameter> regroupingParameters = [.. fm.GetParameters()
                .Where(p => parNameGuidGroupMapping.Keys
                .Contains(p.IsShared ? p.GUID.ToString() : p.Definition.Name)) ];

            foreach (FamilyParameter par in regroupingParameters)
            {
                FamilyParameter tempPar;
                if (par.IsShared)
                {
                    tempPar = fm.ReplaceParameter(par, "__temp__", BuiltInParameterGroup.INVALID, par.IsInstance);
                    fm.ReplaceParameter(tempPar, FamilyParameterData.GetExternalDefinition(par.GUID),
                        parNameGuidGroupMapping[par.GUID.ToString()], tempPar.IsInstance);
                }
                else
                {
                    tempPar = fm.ReplaceParameter(par, "__temp__", BuiltInParameterGroup.INVALID, par.IsInstance);
                    fm.ReplaceParameter(tempPar, par.Definition.Name,
                        parNameGuidGroupMapping[par.Definition.Name], tempPar.IsInstance);
                }
            }
        }

        public static void SetParameterDefaultValue(this FamilyManager fm, FamilyParameter par, string value)
        {
            switch (par.Definition.ParameterType)
            {
                case ParameterType.YesNo when int.TryParse(value, out int intValue):
                    fm.Set(par, intValue);
                    break;
                default:
                    fm.SetValueString(par, value);
                    break;
            }
            
        }

#endif
        /// <summary>
        /// Сортирует параметры согласно порядку из списка имен
        /// </summary>
        /// <param name="allOrderedParameterNames">Список имен параметров в желаемом порядке</param>
        public static void ReorderParametersByNameList(this FamilyManager fm, List<string> allOrderedParameterNames)
        {
            if (allOrderedParameterNames == null) return;

            // Подготавливаем словари для мгновенного поиска индексов за O(1)
            Dictionary<string, int> nameIndexMap = [];
            Dictionary<Guid, int> guidIndexMap = [];

            int currentIndex = 0;
            foreach (string name in allOrderedParameterNames)
            {
                if (!nameIndexMap.ContainsKey(name)) nameIndexMap.Add(name, currentIndex);
                Guid guid = FamilyParameterData.GetGuidByName(name);
                if (guid != Guid.Empty && !guidIndexMap.ContainsKey(guid)) guidIndexMap.Add(guid, currentIndex);
                currentIndex++;
            }

            List<FamilyParameter> allParameters = [.. fm.GetParameters()];

            List<FamilyParameter> sortedParameters = [.. allParameters
                .OrderBy(p => nameIndexMap.TryGetValue(p.Definition.Name, out int nameIndex) ? nameIndex : int.MaxValue)
                .ThenBy(p =>
                {
                    if (p.IsShared && p.GUID != Guid.Empty && guidIndexMap.TryGetValue(p.GUID, out int guidIndex)) return guidIndex;
                    return int.MaxValue;
                })
                .ThenBy(p => allParameters.IndexOf(p))];

            fm.ReorderParameters(sortedParameters);
        }
    }
}
