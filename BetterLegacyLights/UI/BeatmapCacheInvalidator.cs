using SiraUtil.Logging;
using System;
using System.Reflection;
using Zenject;

namespace BetterLegacyLights.UI
{
    /// <summary>
    /// Drops cached beatmap data so the next map load re-inserts light events with the current settings.
    /// <br/>Two caches exist: the game's own last-used cache in <see cref="BeatmapDataLoader"/>, and SongCore's
    /// (internal) BeatmapLevelCache, which hooks <see cref="BeatmapDataLoader.LoadBeatmapDataAsync"/> and returns
    /// its stored task whenever the request (level, difficulty, player settings...) is unchanged.
    /// </summary>
    internal class BeatmapCacheInvalidator
    {
        private const string SongCoreCacheTypeName = "SongCore.Hooks.BeatmapLevelCache.BeatmapLevelCache, SongCore";

        private readonly BeatmapDataLoader _beatmapDataLoader;
        private readonly SiraLog _log;
        private readonly object _songCoreCache;
        private readonly PropertyInfo _songCoreRequestProperty;
        private readonly PropertyInfo _songCoreTaskProperty;

        public BeatmapCacheInvalidator(BeatmapDataLoader beatmapDataLoader, DiContainer container, SiraLog log)
        {
            _beatmapDataLoader = beatmapDataLoader;
            _log = log;

            try
            {
                Type songCoreCacheType = Type.GetType(SongCoreCacheTypeName, false);
                if (songCoreCacheType == null)
                    return;

                _songCoreCache = container.TryResolve(songCoreCacheType);
                _songCoreRequestProperty = songCoreCacheType.GetProperty("BeatmapDataRequest", BindingFlags.Instance | BindingFlags.Public);
                _songCoreTaskProperty = songCoreCacheType.GetProperty("BeatmapDataLoadingTask", BindingFlags.Instance | BindingFlags.Public);

                if (_songCoreCache == null || _songCoreRequestProperty == null)
                    _log.Warn("SongCore is installed but its beatmap cache couldn't be found; light changes may need a map switch to apply.");
            }
            catch (Exception ex)
            {
                _log.Warn($"Failed to hook SongCore's beatmap cache: {ex}");
            }
        }

        public void Invalidate()
        {
            _beatmapDataLoader.ClearLastUsedBeatmapCache();

            if (_songCoreCache != null && _songCoreRequestProperty != null)
            {
                _songCoreRequestProperty.SetValue(_songCoreCache, null);
                _songCoreTaskProperty?.SetValue(_songCoreCache, null);
            }
        }
    }
}
