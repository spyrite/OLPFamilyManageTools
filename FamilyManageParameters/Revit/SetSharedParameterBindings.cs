using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using static OLPFamilyManageTools.FamilyManageParameters.Resources.RevitParameters;

namespace OLPFamilyManageTools.FamilyManageParameters.Revit
{
    [Transaction(TransactionMode.Manual)]
    public class SetSharedParameterBindings : IExternalCommand
    {
        private List<Guid> _parameterGuids = new List<Guid>
        {
            new Guid(ADSK_Data_StructureGrouping),
            new Guid(ADSK_Identity_SheetSet),
            new Guid(ADSK_Mark_Construction),
            new Guid(ADSK_Mark_Item),
            new Guid(OLP_Identity_Level),
            new Guid(ADSK_Identity_Building),
            new Guid(OLP_Identity_BuildingSection),
            new Guid(OLP_Identity_NameItem),
            new Guid(OLP_Identity_SheetReferenceItem),
            new Guid(OLP_Identity_NameConstr),
            new Guid(OLP_Identity_SheetReferenceConstr),
        };

        private List<string> _paramterStrKeys = new List<string>
        {
            "Группа конструкций",
            "НаименованиеИзделия",
            "ОбозначениеИзделия"
        };

        private UIDocument _uidoc;
        private Document _doc;
        private List<ElementId> _selectedIds;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            _uidoc = commandData.Application.ActiveUIDocument;
            _doc = _uidoc.Document;
            _selectedIds = [.. _uidoc.Selection.GetElementIds()];

            if (_doc.IsFamilyDocument)
            {
                if (_selectedIds.Any())
                {
                    FamilyManager fm = _doc.FamilyManager;
                    List<FamilyParameter> famPars = new List<FamilyParameter>();
                    foreach (string strKey in _paramterStrKeys)
                    {
                        FamilyParameter fPar = (from par in fm.Parameters.OfType<FamilyParameter>()
                                                where par.Definition.Name.Contains(strKey)
                                                select par).FirstOrDefault();
                        famPars.Add(fPar);
                    }

                    using (Transaction tx = new Transaction(_doc, "RevitOSA: Связь параметров в семействе"))
                    {
                        tx.Start();

                        foreach (ElementId id in _selectedIds)
                        {
                            Element elem = _doc.GetElement(id);
                            foreach (Guid guid in _parameterGuids)
                            {
                                Parameter elemSharedPar = elem.get_Parameter(guid);
                                if (elemSharedPar != null)
                                {
                                    FamilyParameter famSharedPar = fm.get_Parameter(guid);
                                    int i = _parameterGuids.IndexOf(guid);
                                    if (i < 2 && famPars[i] != null) fm.AssociateElementParameterToFamilyParameter(elemSharedPar, famPars[i]);
                                    else if (elemSharedPar != null && famSharedPar != null) fm.AssociateElementParameterToFamilyParameter(elemSharedPar, famSharedPar);
                                }    
                            }
                        }

                        tx.Commit();
                    }
                }
                return Result.Succeeded;
            }
            else
            {
                message = "Активный документ не является семейством";
                return Result.Failed;
            }
        }
    }
}
