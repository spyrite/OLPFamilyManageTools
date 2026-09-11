using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using OLPFamilyManageTools.FamilyManageParameters.Customs;
using OLPFamilyManageTools.FamilyManageParameters.Resources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

using Application = Autodesk.Revit.ApplicationServices.Application;
using SaveOptions = Autodesk.Revit.DB.SaveOptions;

namespace OLPFamilyManageTools.FamilyManageParameters.Revit
{
    [Transaction(TransactionMode.Manual)]
    public class UpdateOLPSharedParametersFamily : IExternalCommand
    {
        private readonly string _targetFamilyPath = @"\\Diskstation\производство\Ревит\REVIT_SETUP\02_Семейства\02_ОСК\OLP_Общие параметры ОСК.rfa";
        private readonly string _spreadsheetId = "1HWJAeUqj0wW3_f4OnZuA-kiK1delH4Q33Pr-RUsy1r4";
        private UIApplication _uiapp;
        private Application _app;
        private string _rvtVersion;
        private string _famTemplatePath;
        private Document _doc;
        private FamilyManager _fm;
        private List<FamilyParameterData> _allParameterDatas;
        private List<FamilyParameterData> _existParameterDatas;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            #region Открытие/создание семейства, инициализация
            _uiapp = commandData.Application;
            _app = _uiapp.Application;
            _rvtVersion = _app.VersionNumber;
            _famTemplatePath = $@"C:\ProgramData\Autodesk\RVT {_rvtVersion}\Family Templates\English\Metric Generic Model.rft";
            
            if (File.Exists(_targetFamilyPath))
            {
                //Открываем существующее семейство
                _doc = _app.OpenDocumentFile(ModelPathUtils.ConvertUserVisiblePathToModelPath(_targetFamilyPath), new OpenOptions());
                if (_doc == null)
                {
                    message = "Не удалось открыть семейство по пути: " + _targetFamilyPath;
                    return Result.Failed;
                }
            }
            else
            {
                //Создаем новое семейство
                if (!File.Exists(_famTemplatePath))
                {
                    message = "Шаблон семейства не найден по пути: " + _famTemplatePath;
                    return Result.Failed;
                }

                _doc = _app.NewFamilyDocument(_famTemplatePath);
                if (_doc == null)
                {
                    message = "Не удалось создать новое семейство из шаблона: " + _famTemplatePath;
                    return Result.Failed;
                }

                SaveAsOptions saveAsOptions = new() { OverwriteExistingFile = true  };
                _doc.SaveAs(_targetFamilyPath, saveAsOptions);
            }

            if (!FamilyParameterData.InitializeForShared(_doc, SharedParametersFilenames.OLP2019))
            {
                message = "Не удалось прочитать ФОП. Команда отменена.";
                return Result.Cancelled;
            }
            _fm = _doc.FamilyManager;
            _existParameterDatas = [];
            #endregion

            #region Чтение данных из Google Таблицы
            try
            {
                _allParameterDatas = GoogleSheetParameterReader.GetOrderedParameterDatasAsync(_spreadsheetId).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                message = "Ошибка при чтении Google Таблицы: " + ex.Message;
                return Result.Failed;
            }

            if (_allParameterDatas == null || _allParameterDatas.Count == 0)
            {
                message = "В таблице не найдено параметров для добавления.";
                return Result.Failed;
            }
            #endregion

            using (Transaction tx = new(_doc, "OLP: Синхронизация параметров из таблицы"))
            {
                tx.Start();

                foreach (FamilyParameterData data in _allParameterDatas)
                {
                    _fm.GetOrCreateFamilyParameter(data, out bool isExist);
                    if (isExist) _existParameterDatas.Add(data);
                }

                //Корректировка групп и финальная сортировка
                _fm.RegroupParameters(_existParameterDatas.ToDictionary(d => d.Guid.ToString(), d => d.ParGroup));
                _fm.ReorderParametersByNameList([.. _allParameterDatas.Select(d => d.NameCreation)]);

                tx.Commit();
            }

            _doc.Save(new SaveOptions());
            _doc.Close();

            MessageBox.Show("Файл семейства успешно обновлен");

            return Result.Succeeded;
        }
    }
}