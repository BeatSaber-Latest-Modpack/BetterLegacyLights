using Zenject;

namespace BetterLegacyLights.UI
{
    /// <summary>
    /// Drops cached beatmap data so the next map load re-inserts light events with the current settings.
    /// </summary>
    internal class BeatmapCacheInvalidator
    {
        [Inject] private readonly BeatmapDataLoader _beatmapDataLoader;

        public void Invalidate()
        {
            _beatmapDataLoader.ClearLastUsedBeatmapCache();
        }
    }
}
