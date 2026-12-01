using HarmonyLib;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;
using BuffRemover.Extensions;

namespace BuffRemover.Patches
{
    [HarmonyPatch(typeof(ConditionUI), "OnRightClicked")]
    public static class ConditionUIRightClickPatch
    {
        static void Prefix(ConditionUI __instance)
        {
            if (Manager.main.player == null || !Manager.main.player.entityExist) return;

            Condition condition = __instance.GetValue<Condition>("activeCondition");
            if (condition.conditionData.conditionID == ConditionID.None) return;

            ConditionInfo conditionInfo = Manager.ui.conditionsIconsTable.GetConditionInfo(condition.conditionData.conditionID);

            if (conditionInfo.isNegative || conditionInfo.isPermanent) return;
            if (condition.conditionData.duration <= 0f || float.IsPositiveInfinity(condition.conditionData.duration)) return;

            World clientWorld = __instance.world;
            EntityManager entityManager = clientWorld.EntityManager;

            Entity playerEntity = Manager.main.player.entity;
            int networkId = 0;
            if (entityManager.HasComponent<GhostOwner>(playerEntity))
            {
                networkId = entityManager.GetComponentData<GhostOwner>(playerEntity).NetworkId;
            }

            Entity rpcEntity = entityManager.CreateEntity();
            entityManager.AddComponentData(rpcEntity, new BuffRemover.Components.RemoveConditionRpc
            {
                conditionId = condition.conditionData.conditionID,
                networkId = networkId
            });
            entityManager.AddComponent<SendRpcCommandRequest>(rpcEntity);

            BuffRemoverMod.BlockInteractionUntil = Time.unscaledTime + 0.5f;
        }
    }
}