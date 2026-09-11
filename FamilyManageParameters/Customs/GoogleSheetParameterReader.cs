using Autodesk.Revit.DB;
using OLPFamilyManageTools.FamilyManageParameters.Resources;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace OLPFamilyManageTools.FamilyManageParameters.Customs
{
    public static class GoogleSheetParameterReader
    {
        private static readonly HttpClient _httpClient = new();

        /// <summary>
        /// Возвращает список имён параметров в порядке из таблицы
        /// </summary>
        public static async Task<List<FamilyParameterData>> GetOrderedParameterDatasAsync(string spreadsheetId, int sheetId = 0)
        {
            string url = $"https://docs.google.com/spreadsheets/d/{spreadsheetId}/export?format=csv&gid={sheetId}";
            string csv = await _httpClient.GetStringAsync(url).ConfigureAwait(false);
            return ParseOrderedParameterDatasFromCsv(csv);
        }

        private static List<FamilyParameterData> ParseOrderedParameterDatasFromCsv(string csv)
        {
            List<FamilyParameterData> result = [];
            string currentParGroupName = string.Empty;

            using System.IO.StringReader reader = new(csv);
            string row;
            int rowN = 0;

            while ((row = reader.ReadLine()) != null)
            {
                rowN++;
                if (rowN == 1) continue;

                List<string> columns = ParseCsvLine(row);
                if (columns.Count < 1) continue;

                string columnA = columns[0].Trim();
                string columnB = columns.Count > 1 ? columns[1].Trim() : string.Empty;

                if (!string.IsNullOrEmpty(columnA) && string.IsNullOrEmpty(columnB))
                    currentParGroupName = columnA;
                else if (!string.IsNullOrEmpty(columnA) && !string.IsNullOrEmpty(columnB))
                    result.Add(new FamilyParameterData(columnA, currentParGroupName, false));
            }
            return result;
        }

        private static List<string> ParseCsvLine(string line)
        {
            List<string> result = [];
            bool inQuotes = false;
            System.Text.StringBuilder currentField = new();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }
            result.Add(currentField.ToString());
            return result;
        }
    }
}