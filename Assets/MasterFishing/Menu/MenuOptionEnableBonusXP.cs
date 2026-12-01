using System.Collections.Generic;

namespace MasterFishing.Menu
{
    public class MenuOptionEnableBonusXP : CyclingOption<bool>
    {
        private static readonly List<bool> s_Options = new() { false, true };
        protected override List<bool> AvailableOptions => s_Options;

        protected override bool CurrentOption
        {
            get => Options.Instance.EnableBonusXP;
            set => Options.Instance.EnableBonusXP = value;
        }

        protected override void UpdateText()
        {
            valueText.Render(CurrentOption ? "on" : "off");
        }
    }
}