using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace MiliraKiiroCuddle
{
    public class JoyGiver_CuddleKiiro : JoyGiver
    {
        public override bool CanBeGivenTo(Pawn pawn)
        {
            if ((!KiiroCuddleModSetting.disableRaceLimit && !pawn.kindDef.race.defName.Equals("Milira_Race")) || pawn.needs.joy == null) return false;
            if (pawn.needs.mood?.thoughts?.memories == null) return false;
            foreach (var thought in pawn.needs.mood.thoughts.memories.Memories)
            {
                if (thought.def == ThoughtDefOf_MiliraKiiroCuddle.CuddledKiiro && thought.CurStageIndex > 2)
                {
                    if (thought.CurStageIndex > 3)
                    {
                        thought.SetForcedStage(3);
                        Log.Message($"[MiliraKiiroCuddle] 已修复 {pawn.Name} 的不正常阶段");
                    }
                    return false;
                }
            }
            return base.CanBeGivenTo(pawn);
        }

        public override Job TryGiveJob(Pawn pawn)
        {
            Pawn targetKiiro = FindAvailableKiiro(pawn);
            Log.Message($"[MiliraKiiroCuddle] " + pawn.Name + " 尝试寻找绮罗，结果：" + (targetKiiro != null ? "找到绮罗 " + targetKiiro.Name : "未找到绮罗"));
            if (targetKiiro == null) return null;

            Job kiiroCuddleJob = JobMaker.MakeJob(MiliraKiiroCuddleDefOf.Job_KiiroCuddle, targetKiiro);
            Log.Message($"[MiliraKiiroCuddle] 为 {pawn.Name} 分配吸猫任务，目标绮罗 {targetKiiro.Name}");
            kiiroCuddleJob.expiryInterval = 1200;
            return kiiroCuddleJob;
        }

        private Pawn FindAvailableKiiro(Pawn initiator)
        {
            int maxDist = KiiroCuddleModSetting.maxCuddleDistance;
            IEnumerable<Pawn> allKiiro = initiator.Map.mapPawns.AllPawnsSpawned
                .Where(p =>
                    p.kindDef.race.defName.Equals("Kiiro_Race") // 是绮罗种族
                    && !p.Equals(initiator) // 不是自己
                    && !p.Dead && p.Awake() // 存活、清醒
                    && !p.IsForbidden(initiator) // 未被标记为禁止互动
                    && !p.HostileTo(initiator) // 不敌对
                    && initiator.CanReserveAndReach(p, PathEndMode.Touch, Danger.None) // 可到达
                    && initiator.Position.DistanceTo(p.Position) <= maxDist); // 在配置距离内

            return allKiiro.OrderBy(p => initiator.Position.DistanceTo(p.Position)).FirstOrDefault();
        }
    }
}
