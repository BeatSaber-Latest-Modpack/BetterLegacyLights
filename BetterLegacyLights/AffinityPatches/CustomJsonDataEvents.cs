using CustomJSONData.CustomBeatmap;
using System.Runtime.CompilerServices;

namespace BetterLegacyLights.AffinityPatches
{
    /// <summary>
    /// Isolated so CustomJSONData types are only loaded when the plugin is installed.
    /// Mirrors CustomJSONData's own handling of default environment events.
    /// </summary>
    internal static class CustomJsonDataEvents
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static bool TryInsert(BeatmapData beatmapData, BasicBeatmapEventType type, int value, float floatValue)
        {
            if (!(beatmapData is CustomBeatmapData customBeatmapData))
                return false;

            beatmapData.InsertBeatmapEventData(new CustomBasicBeatmapEventData(
                0f, type, value, floatValue, new CustomData(), customBeatmapData.version));
            return true;
        }
    }
}
