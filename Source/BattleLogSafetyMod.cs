using HarmonyLib;
using Verse;

namespace Lilly.BattleLogSafety
{
    public sealed class BattleLogSafetyMod : Mod
    {
        internal static BattleLogSafetySettings Settings;

        public BattleLogSafetyMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<BattleLogSafetySettings>();
            new Harmony("Lilly.BattleLogSafety").PatchAll();
        }

        public override string SettingsCategory() => "Lilly Battle Log Safety";

        public override void DoSettingsWindowContents(UnityEngine.Rect inRect)
        {
            Settings.DoWindowContents(inRect);
        }
    }
}
