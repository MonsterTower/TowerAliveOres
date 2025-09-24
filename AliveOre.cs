using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace TowerAliveOres
{
    public class AliveOre : Mineable
    {
        public override string GetInspectString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(base.GetInspectString());
//<T>
            stringBuilder.AppendInNewLine("代数:{0}".Translate(generation.ToString()));
            return stringBuilder.ToString();
        }
        private List<IntVec3> NeighborCells => new List<IntVec3>() { Position + new IntVec3(1, 0, 0), Position + new IntVec3(-1, 0, 0) , Position + new IntVec3(0, 0, 1) , Position + new IntVec3(0, 0, -1) };
        public override void Tick()
        {
            base.Tick();
            if (this.IsHashIntervalTick(60)) 
            {
                if (generation <= 5)
                    TryGrow(); 
            }
        }
        public void TryGrow()
        {
            IntVec3 cell = NeighborCells.RandomElement();
            if (!cell.InBounds(Map))
            {
                return;
            }

            foreach(var x in cell.GetThingList(Map))
            {
                if(x is AliveOre ore)
                {
                    ore.generation = Math.Min(ore.generation, generation+1);
                    return;
                }
                if(x is Mineable)
                {
                    x.Destroy(DestroyMode.WillReplace);
                    AliveOre newOre = GenSpawn.Spawn(ThingDef.Named("XFAlOr_AliveOre"),cell,Map) as AliveOre;
                    newOre.generation = generation + 1;
                    FogGrid fogGrid = MapHeld.fogGrid;
                    if (!fogGrid.IsFogged(Position))
                    {
                        fogGrid.Unfog(cell);
                        return;
                    }
                    if (!fogGrid.IsFogged(cell))
                    {
                        fogGrid.Unfog(Position);
                    }
                    return;
                }
            }
        }
        public override void ExposeData()
        {
            Scribe_Values.Look(ref generation, "generation", 0, true);
            base.ExposeData();
           
        }
        public int generation;
    }
}
