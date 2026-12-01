using System.Collections.Generic;

namespace TreasureNet.Menu
{
    public class MenuOptionEnableNormalLoot : CyclingOption<bool>
    {
        private static readonly List<bool> s_Options = new() { false, true };
        protected override List<bool> AvailableOptions => s_Options;

        protected override bool CurrentOption
        {
            get => Options.Instance.EnableNormalLoot;
            set => Options.Instance.EnableNormalLoot = value;
        }

        protected override void UpdateText()
        {
            valueText.Render(CurrentOption ? "on" : "off");
        }
    }
}