using SiraUtil.Affinity;
using System.Collections.Generic;
using LightshowSaveData = BeatmapSaveDataVersion4.LightshowSaveData;
using V4BeatmapDataLoader = BeatmapDataLoaderVersion4.BeatmapDataLoader;

namespace BetterLegacyLights.AffinityPatches
{
    internal class DefaultEnvironmentEventsFactory_InsertDefaultEventsPatch : IAffinity
    {
        private readonly PluginConfig _config;
        private readonly List<LightSet> _lightSetList;

        internal DefaultEnvironmentEventsFactory_InsertDefaultEventsPatch(PluginConfig config)
        {
            _lightSetList = new List<LightSet>()
            {
                config.LightSet_BackTop,
                config.LightSet_RingLights,
                config.LightSet_LeftLasers,
                config.LightSet_RightLasers,
                config.LightSet_BottomBackSide
            };

            _config = config;
        }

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
            foreach (LightSet lightSet in _lightSetList)
            {
                if (!lightSet.Enabled)
                    continue;

                beatmapData.InsertBeatmapEventData(new BasicBeatmapEventData(
                    0f, lightSet.BeatmapEventType, lightSet.ColorMode, lightSet.Brightness));
            }
        }
    }
}
