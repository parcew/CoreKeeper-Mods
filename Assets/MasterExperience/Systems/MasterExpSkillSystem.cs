using Unity.Entities;
using MasterExp.Config;

namespace MasterExp.Systems
{
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateBefore(typeof(AddSkillValueSystem))]
    public partial class MasterExpSkillSystem : PugSimulationSystemBase
    {
        protected override void OnUpdate()
        {
            if (!MasterExpConfig.IsInitialized) return;
            if (!MasterExpConfig.GlobalToggle && !AnyIndividualToggleEnabled()) return;

            var job = Entities
                .ForEach((ref AddSkillValueCD skillValue) =>
                {
                    if (MasterExpConfig.IsSkillEnabled(skillValue.skillID))
                    {
                        float mult = MasterExpConfig.GetMultiplierForSkill(skillValue.skillID);
                        skillValue.amount = (int)(skillValue.amount * mult);
                    }
                })
                .WithoutBurst()
                .ScheduleParallel(Dependency);

            Dependency = job;
        }

        private bool AnyIndividualToggleEnabled()
        {
            foreach (var enabled in MasterExpConfig.IndividualToggles.Values)
                if (enabled) return true;
            return false;
        }
    }
}