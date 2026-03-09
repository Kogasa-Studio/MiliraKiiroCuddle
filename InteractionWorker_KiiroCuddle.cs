using RimWorld;
using Verse;

namespace MiliraKiiroCuddle
{
    public class InteractionWorker_KiiroCuddle : InteractionWorker
    {
        public override float RandomSelectionWeight(Pawn initiator, Pawn recipient)
        {
            //不能自然发起，只能任务触发
            return 0f;
        }
    }

    public class InteractionWorker_KiiroCuddle_Ratkin : InteractionWorker_KiiroCuddle{ }

    public class InteractionWorker_KiiroCuddle_MoeLotl : InteractionWorker_KiiroCuddle { }

    public class InteractionWorker_KiiroCuddle_Kiiro : InteractionWorker_KiiroCuddle { }

    public class InteractionWorker_KiiroCuddle_Cinder : InteractionWorker_KiiroCuddle { }

    public class InteractionWorker_KiiroCuddle_Bunny : InteractionWorker_KiiroCuddle { }

    public class InteractionWorker_KiiroCuddle_Common : InteractionWorker_KiiroCuddle { }

}
