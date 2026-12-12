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
            // Keep the original setting key so existing mod settings remain compatible.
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
                "Ignore unresolved Pawn references in BattleLogEntry records",
                ref ignoreMissingMeleePawnReferences,
                "Missing Pawn references are treated as null while any BattleLogEntry_* class is being loaded. Other data references are left to vanilla.");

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
