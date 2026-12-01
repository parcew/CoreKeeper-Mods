using System.Collections.Generic;

namespace TreasureNet.Menu
{
    public class MenuOptionEnableFish : CyclingOption<bool>
    {
        private static readonly List<bool> s_Options = new() { false, true };
        protected override List<bool> AvailableOptions => s_Options;

        protected override bool CurrentOption
        {
            get => Options.Instance.EnableFish;
            set => Options.Instance.EnableFish = value;
        }

        protected override void UpdateText()
        {
            valueText.Render(CurrentOption ? "on" : "off");
        }
    }
}