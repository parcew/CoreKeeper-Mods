using System.Collections.Generic;

namespace TreasureNet.Menu
{
    public class MenuOptionEnableTreasure : CyclingOption<bool>
    {
        private static readonly List<bool> s_Options = new() { false, true };
        protected override List<bool> AvailableOptions => s_Options;

        protected override bool CurrentOption
        {
            get => Options.Instance.EnableTreasure;
            set => Options.Instance.EnableTreasure = value;
        }

        protected override void UpdateText()
        {
            valueText.Render(CurrentOption ? "on" : "off");
        }
    }
}