using System.Collections.Generic;

namespace MasterFishing.Menu
{
    public class MenuOptionEnableExtraLoot : CyclingOption<bool>
    {
        private static readonly List<bool> s_Options = new() { false, true };
        protected override List<bool> AvailableOptions => s_Options;

        protected override bool CurrentOption
        {
            get => Options.Instance.EnableExtraLoot;
            set => Options.Instance.EnableExtraLoot = value;
        }

        protected override void UpdateText()
        {
            valueText.Render(CurrentOption ? "on" : "off");
        }
    }
}