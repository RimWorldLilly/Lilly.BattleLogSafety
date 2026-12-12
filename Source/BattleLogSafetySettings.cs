using UnityEngine;
using Verse;

namespace Lilly.BattleLogSafety
{
    public sealed class BattleLogSafetySettings : ModSettings
    {
        public bool ignoreMissingMeleePawnReferences = true;
        public bool disableBattleLogRecording = false;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref ignoreMissingMeleePawnReferences,
                "ignoreMissingMeleePawnReferences", true);
            Scribe_Values.Look(ref disableBattleLogRecording,
                "disableBattleLogRecording", false);
            base.ExposeData();
        }

        public void DoWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.CheckboxLabeled(
                "Ignore unresolved Pawn references in battle logs (melee/ranged)",
                ref ignoreMissingMeleePawnReferences,
                "Missing Pawn references belonging to melee, ranged-fire, and ranged-impact battle-log entries are treated as null during cross-reference resolution. Other references are untouched.");

            listing.Gap(8f);

            listing.CheckboxLabeled(
                "Disable recording new battle logs",
                ref disableBattleLogRecording,
                "Prevents BattleLog.Add from adding new entries. Existing battle history is not deleted.");

            listing.End();
            Write();
        }
    }
}
