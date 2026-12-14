using SiraUtil.Affinity;
using System.Collections.Generic;
using LightshowSaveData = BeatmapSaveDataVersion4.LightshowSaveData;
using V4BeatmapDataLoader = BeatmapDataLoaderVersion4.BeatmapDataLoader;

namespace BetterLegacyLights.AffinityPatches
{
    internal class DefaultEnvironmentEventsFactory_InsertDefaultEventsPatch : IAffinity
    {
        private readonly PluginConfig _config;

        internal DefaultEnvironmentEventsFactory_InsertDefaultEventsPatch(PluginConfig config)
        {
            _config = config;
        }

        private IEnumerable<LightSet> LightSets => new[]
        {
            _config.LightSet_BackTop,
            _config.LightSet_RingLights,
            _config.LightSet_LeftLasers,
            _config.LightSet_RightLasers,
            _config.LightSet_BottomBackSide
        };

        /// <summary>
        /// Slightly modifies the DefaultEnvironmentEventsFactory to allow injection of custom light events at map start.
        /// </summary>
        [AffinityPrefix]
        [AffinityPatch(
            typeof(DefaultEnvironmentEventsFactory),
            nameof(DefaultEnvironmentEventsFactory.InsertDefaultEvents))]
        public bool PatchFactory(BeatmapData beatmapData)
        {
            InsertCustomEvents(beatmapData);
            return false;
        }

        /// <summary>
        /// In newer game versions (e.g. 1.46.0), static lights load the environment's default lightshow instead of calling
        /// <see cref="DefaultEnvironmentEventsFactory.InsertDefaultEvents"/>.
        /// <br/>Replace that default lightshow with our custom events when it is a legacy (V1/V2) lightshow.
        /// </summary>
        [AffinityPrefix]
        [AffinityPatch(
            typeof(V4BeatmapDataLoader),
            nameof(V4BeatmapDataLoader.InsertFallbackLighting))]
        public bool PatchFallbackLighting(BeatmapData beatmapData, LightshowSaveData defaultLightshowSaveData)
        {
            if (defaultLightshowSaveData?.eventBoxGroups != null && defaultLightshowSaveData.eventBoxGroups.Length > 0)
                return true;

            InsertCustomEvents(beatmapData);
            return false;
        }

        private void InsertCustomEvents(BeatmapData beatmapData)
        {
            foreach (LightSet lightSet in LightSets)
            {
                if (!lightSet.Enabled)
                    continue;

                if (_customJsonDataInstalled && CustomJsonDataEvents.TryInsert(beatmapData, lightSet.BeatmapEventType, lightSet.ColorMode, lightSet.Brightness))
                    continue;

                beatmapData.InsertBeatmapEventData(new BasicBeatmapEventData(
                    0f, lightSet.BeatmapEventType, lightSet.ColorMode, lightSet.Brightness));
            }
        }

        private static readonly bool _customJsonDataInstalled = IPA.Loader.PluginManager.GetPluginFromId("CustomJSONData") != null;
    }
}
