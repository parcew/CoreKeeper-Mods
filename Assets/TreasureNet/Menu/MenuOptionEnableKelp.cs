using System.Collections.Generic;

namespace TreasureNet.Menu
{
    public class MenuOptionEnableKelp : CyclingOption<bool>
    {
        private static readonly List<bool> s_Options = new() { false, true };
        protected override List<bool> AvailableOptions => s_Options;

        protected override bool CurrentOption
        {
            get => Options.Instance.EnableKelp;
            set => Options.Instance.EnableKelp = value;
        }

        protected override void UpdateText()
        {
            valueText.Render(CurrentOption ? "on" : "off");
        }
    }
}