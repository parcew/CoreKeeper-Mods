using Unity.NetCode;

namespace BuffRemover.Components
{
    public struct RemoveConditionRpc : IRpcCommand
    {
        public ConditionID conditionId;
        public int networkId;
    }
}