using Unity.NetCode;

namespace QuickReplace.Components
{
    public struct QuickReplaceModeRPC : IRpcCommand
    {
        public int Mode;
    }
}