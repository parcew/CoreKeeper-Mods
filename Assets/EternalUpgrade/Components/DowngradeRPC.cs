using Unity.Collections;
using Unity.NetCode;

namespace EternalUpgrade.Components
{
    public struct DowngradeRPC : IRpcCommand
    {
        public FixedString32Bytes Message;
    }
}