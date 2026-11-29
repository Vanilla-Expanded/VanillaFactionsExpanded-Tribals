
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace VFETribals
{
    public class RitualObligationTrigger_TargetTechlevel : RitualObligationTrigger
    {
        public TechLevel targetTechLevel;

        public override void Init(RitualObligationTriggerProperties props)
        {
            this.targetTechLevel = (props as RitualObligationTrigger_TargetTechlevel_Props).targetTechLevel;
            base.Init(props);
        }

        public override void CopyTo(RitualObligationTrigger other)
        {
            base.CopyTo(other);
            (other as RitualObligationTrigger_TargetTechlevel).targetTechLevel = this.targetTechLevel;
        }

        public void RegisterObligation()
        {
            if (!ModsConfig.IdeologyActive)
            {
                return;
            }
            if (targetTechLevel == TechLevel.Undefined)
            {
                var props = this.ritual?.sourcePattern?.ritualObligationTriggers?.OfType<RitualObligationTrigger_TargetTechlevel_Props>().FirstOrDefault();
                if (props != null)
                {
                    targetTechLevel = props.targetTechLevel;
                }
            }
            if (Faction.OfPlayer.def.techLevel + 1 == targetTechLevel
                && ritual.activeObligations.NullOrEmpty())
            {
                var obligation = new RitualObligation(ritual, expires: false);
                ritual.AddObligation(obligation);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref targetTechLevel, "targetTechLevel");
        }
    }
}