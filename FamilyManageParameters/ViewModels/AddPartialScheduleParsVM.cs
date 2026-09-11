using OLPFamilyManageTools.FamilyManageParameters.Resources;
using Prism.Mvvm;

using static OLPFamilyManageTools.FamilyManageParameters.Properties.AddPartialSchedulePars;

namespace OLPFamilyManageTools.FamilyManageParameters.ViewModels
{
    public class AddPartialScheduleParsVM : BindableBase
    {
        //Свойства для чтения
        public string ParametersPrefixToolTip { get => ToolTipMessages.PrefixInput;  }
        public string ParametersSuffixToolTip { get => ToolTipMessages.SuffixInput; }


        //Свойства для ввода данных
        private string _parametersPrefix;
        public string ParametersPrefix 
        { 
            get => _parametersPrefix; 
            set { SetProperty(ref _parametersPrefix, value); Default.ParametersPrefix = value; } 
        }

        private string _parametersSuffix;
        public string ParametersSuffix 
        { 
            get => _parametersSuffix;
            set { SetProperty(ref _parametersSuffix, value); Default.ParametersSuffix = value; } 
        }

        private string _defaultMarkItem;
        public string DefaultMarkItem 
        { 
            get => _defaultMarkItem;
            set { SetProperty(ref _defaultMarkItem, value); Default.MarkItem = value; } 
        }

        private string _defaultMarkConstruction;
        public string DefaultMarkConstruction
        {
            get => _defaultMarkConstruction;
            set { SetProperty(ref _defaultMarkConstruction, value); Default.MarkConstruction = value; }
        }

        private string _defaultMarkPart;
        public string DefaultMarkPart
        {
            get => _defaultMarkPart;
            set { SetProperty(ref _defaultMarkPart, value); Default.MarkPart = value; }
        }

        private string _defaultIdentName;
        public string DefaultIdentName
        {
            get => _defaultIdentName;
            set { SetProperty(ref _defaultIdentName, value); Default.IdentName = value; }
        }

        private string _defaultIdentNameConstruction;
        public string DefaultIdentNameConstruction
        {
            get => _defaultIdentNameConstruction;
            set { SetProperty(ref _defaultIdentNameConstruction, value); Default.IdentNameConstruction = value; }
        }

        private string _defaultIdentNamePart;
        public string DefaultIdentNamePart
        {
            get => _defaultIdentNamePart;
            set { SetProperty(ref _defaultIdentNamePart, value); Default.IdentNamePart = value; }
        }

        private bool _defaultAllowSetMainItemElementFormula;
        public bool DefaultAllowSetMainItemElementFormula
        {
            get => _defaultAllowSetMainItemElementFormula;
            set { SetProperty(ref _defaultAllowSetMainItemElementFormula, value); Default.AllowSetMainItemElementFormula = value; }
        }

        private bool _defaultAllowSetMainElementFormula;
        public bool DefaultAllowSetMainElementFormula
        {
            get => _defaultAllowSetMainElementFormula;
            set { SetProperty(ref _defaultAllowSetMainElementFormula, value); Default.AllowSetMainElementFormula = value; }
        }


        public AddPartialScheduleParsVM() 
        {
            _parametersPrefix = Default.ParametersPrefix;
            _parametersSuffix = Default.ParametersSuffix;
            _defaultMarkItem = Default.MarkItem;
            _defaultMarkConstruction = Default.MarkConstruction;
            _defaultMarkPart = Default.MarkPart;
            _defaultIdentName = Default.IdentName;
            _defaultIdentNameConstruction = Default.IdentNameConstruction;
            _defaultIdentNamePart = Default.IdentNamePart;
            _defaultAllowSetMainItemElementFormula = Default.AllowSetMainItemElementFormula;
            _defaultAllowSetMainElementFormula = Default.AllowSetMainElementFormula;
        }
    }
}
