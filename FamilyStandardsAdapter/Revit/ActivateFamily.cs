using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Linq;

namespace OLPFamilyManageTools.FamilyStandardsAdapter.Revit
{
    [Transaction(TransactionMode.Manual)]
    public class ActivateFamily : IExternalCommand
    {
        private List<ElementId> _activatedFams;
        private UIDocument _uidoc;
        private Document _doc;
        private List<ElementId> _selectedIds;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            _uidoc = commandData.Application.ActiveUIDocument;
            _doc = _uidoc.Document;
            _selectedIds = [.. _uidoc.Selection.GetElementIds()];

            if (_selectedIds.Any())
            {
                _activatedFams = [];
                foreach (ElementId id in _selectedIds)
                {
                    Element elem = _doc.GetElement(id);
                    if (elem is FamilyInstance)
                    {
                        Family fam = (_doc.GetElement(elem.GetTypeId()) as FamilySymbol).Family;
                        if (!_activatedFams.Contains(fam.Id))
                        {
                            foreach (ElementId symId in fam.GetFamilySymbolIds())
                            {
                                FamilySymbol sym = _doc.GetElement(symId) as FamilySymbol;
                                if (!sym.IsActive) sym.Activate();
                            }
                            _activatedFams.Add(fam.Id);
                        }
                    }
                }
            }

            return Result.Succeeded;
        }
    }
}
