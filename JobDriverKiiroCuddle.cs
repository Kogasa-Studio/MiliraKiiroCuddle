using RimWorld;
using System.Collections.Generic;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace MiliraKiiroCuddle
{
    public class JobDriverKiiroCuddle : JobDriver
    {
        protected Pawn TargetKiiro => (Pawn)job.GetTarget(TargetIndex.A).Thing;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            //预留绮罗
            return pawn.Reserve(TargetKiiro, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            //移动到绮罗旁边
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            //执行吸猫动作
            Toil cuddleKiiro = ToilMaker.MakeToil("MakeNewToils");
            cuddleKiiro.handlingFacing = true;
            cuddleKiiro.defaultCompleteMode = ToilCompleteMode.Delay;
            cuddleKiiro.defaultDuration = job.def.joyDuration;
            float maxJoyGain = KiiroCuddleModSetting.maxJoyGain / 100f;
            float joyGainPerTick = maxJoyGain / cuddleKiiro.defaultDuration;
            if (joyGainPerTick <= 0f) joyGainPerTick = 0.001f;
            cuddleKiiro.initAction = delegate
            {
                TargetKiiro.stances.stunner.StunFor(cuddleKiiro.defaultDuration, pawn, false, false);
                pawn.interactions.TryInteractWith(TargetKiiro, getCuddleInteractionDefForRace(pawn));
                MiliraKiiroCuddleDefOf.Sound_Kiiro_Random_Purr.PlayOneShot(new TargetInfo(TargetKiiro.Position, TargetKiiro.Map));
            };
            cuddleKiiro.tickIntervalAction = delegate (int delta)
            {
                pawn.rotationTracker.FaceTarget(TargetKiiro);
                pawn.needs.joy.GainJoy(joyGainPerTick, MiliraKiiroCuddleDefOf.JoyKind_KiiroCuddle);
                TargetKiiro.needs.joy?.GainJoy(joyGainPerTick, MiliraKiiroCuddleDefOf.JoyKind_KiiroCuddle);
                JoyUtility.JoyTickCheckEnd(pawn, delta, JoyTickFullJoyAction.GoToNextToil);
            };
            cuddleKiiro.AddFinishAction(delegate
            {
                pawn.ClearReservationsForJob(job);

                TryGiveThoughts(pawn, ThoughtDefOf_MiliraKiiroCuddle.CuddledKiiro, 4);
                TryGiveThoughts(TargetKiiro, ThoughtDefOf_MiliraKiiroCuddle.CuddledByMilira, 4);

                Log.Message($"[MiliraKiiroCuddle] 绮罗 {TargetKiiro.Name} 被 {pawn.Name} 吸了！");
            });
            yield return cuddleKiiro;
        }

        public override string GetReport()
        {
            return $"正在吸绮罗 {TargetKiiro.Name}";
        }

        public override void ExposeData()
        {
            base.ExposeData();
            pawn.ClearReservationsForJob(job);
        }

        private void TryGiveThoughts(Pawn pawn, ThoughtDef def, int maxStage)
        {
            MemoryThoughtHandler memories = pawn.needs.mood.thoughts.memories;
            Thought_Memory thought_Memory = null;
            List<Thought_Memory> memories2 = memories.Memories;
            foreach (Thought_Memory current in memories2)
            {
                if (current.def == def)
                {
                    thought_Memory = current;
                    break;
                }
            }
            if (thought_Memory == null)
            {
                thought_Memory = (Thought_Memory)ThoughtMaker.MakeThought(def);
                memories.TryGainMemory(thought_Memory);
                return;
            }
            int stage = thought_Memory.CurStageIndex;
            if (stage < maxStage - 1)
            {
                Thought_Memory replacement = (Thought_Memory)ThoughtMaker.MakeThought(def);
                replacement.pawn = pawn;
                replacement.SetForcedStage(stage + 1);

                memories.RemoveMemory(thought_Memory);
                memories.TryGainMemory(replacement);
            }
            else
            {
                thought_Memory.SetForcedStage(maxStage - 1);
                thought_Memory.age = 0;
            }
        }

        public InteractionDef getCuddleInteractionDefForRace(Pawn pawn)
        {
            if (pawn.kindDef.defName.Contains("Cinder")) return MiliraKiiroCuddleDefOf.Interaction_KiiroCuddle_Cinder;
            switch (pawn.kindDef.race)
            {
                case ThingDef race when race.defName.Equals("Milira_Race"):
                    return MiliraKiiroCuddleDefOf.Interaction_KiiroCuddle;
                case ThingDef race when race.defName.Equals("Ratkin"):
                    return MiliraKiiroCuddleDefOf.Interaction_KiiroCuddle_Ratkin;
                case ThingDef race when race.defName.Equals("Axolotl"):
                    return MiliraKiiroCuddleDefOf.Interaction_KiiroCuddle_MoeLotl;
                case ThingDef race when race.defName.Equals("Kiiro_Race"):
                    return MiliraKiiroCuddleDefOf.Interaction_KiiroCuddle_Kiiro;
                case ThingDef race when race.defName.Equals("Yuran_Race") || race.defName.Equals("Rabbie"):
                    return MiliraKiiroCuddleDefOf.Interaction_KiiroCuddle_Bunny;
                default: return MiliraKiiroCuddleDefOf.Interaction_KiiroCuddle_Common;
            }
        }
    }
}
