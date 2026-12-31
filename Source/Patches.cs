using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace Lilly.BattleLogSafety
{
    /// <summary>
    /// Suppresses only missing Pawn references resolved while a BattleLogEntry_*
    /// class is the active Scribe parent. Existing references keep vanilla behavior.
    /// </summary>
    [HarmonyPatch]
    internal static class Patch_BattleLogMissingPawnReference
    {
        private static readonly FieldInfo ObjectsByLoadId =
            AccessTools.Field(typeof(LoadedObjectDirectory), "allObjectsByLoadID");

        private static readonly FieldInfo ThingsByThingId =
            AccessTools.Field(typeof(LoadedObjectDirectory), "allThingsByThingID");

        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(LoadedObjectDirectory),
                nameof(LoadedObjectDirectory.ObjectWithLoadID));
        }

        private static bool Prefix(
            LoadedObjectDirectory __instance,
            MethodBase __originalMethod,
            string loadID,
            ref object __result)
        {
            if (BattleLogSafetyMod.Settings == null ||
                !BattleLogSafetyMod.Settings.ignoreMissingMeleePawnReferences)
                return true;

            if (!__originalMethod.IsGenericMethod ||
                __originalMethod.GetGenericArguments()[0] != typeof(Pawn))
                return true;

            IExposable parent = Scribe.loader?.curParent;
            if (parent == null ||
                !parent.GetType().Name.StartsWith("BattleLogEntry_", StringComparison.Ordinal))
                return true;

            if (string.IsNullOrEmpty(loadID) || loadID == "null")
                return true;

            if (ObjectsByLoadId == null || ThingsByThingId == null)
                return true;

            // Keep the vanilla resolver for references that exist by load ID.
            IDictionary byLoadId = ObjectsByLoadId?.GetValue(__instance) as IDictionary;
            if (byLoadId == null)
                return true;
            if (byLoadId.Contains(loadID))
                return true;

            // Keep vanilla's legacy Thing-ID fallback as well.
            IDictionary byThingId = ThingsByThingId?.GetValue(__instance) as IDictionary;
            if (byThingId == null)
                return true;
            {
                int thingId;
                try
                {
                    thingId = Thing.IDNumberFromThingID(loadID);
                }
                catch
                {
                    thingId = -1;
                }

                if (thingId >= 0 && byThingId.Contains(thingId))
                    return true;
            }

            // This Pawn reference is genuinely missing. Treat it as null
            // without emitting the vanilla unresolved-reference warning.
            __result = null;
            return false;
        }
    }

    /// <summary>Optionally prevents creation of all new battle-log entries.</summary>
    [HarmonyPatch(typeof(BattleLog), nameof(BattleLog.Add))]
    internal static class Patch_DisableBattleLogRecording
    {
        private static bool Prefix()
        {
            return BattleLogSafetyMod.Settings == null ||
                   !BattleLogSafetyMod.Settings.disableBattleLogRecording;
        }
    }
}
