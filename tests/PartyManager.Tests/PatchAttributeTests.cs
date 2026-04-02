using System.Reflection;
using HarmonyLib;
using PartyManager.Patches;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using Xunit;

namespace PartyManager.Tests
{
    /// <summary>
    /// Tests for the Harmony patch attributes on Party Manager patch classes.
    /// </summary>
    public class PatchAttributeTests
    {
        [Fact]
        public void PartyScreenSortPatch_HasHarmonyPatchAttribute()
        {
            var attr = typeof(PartyScreenSortPatch).GetCustomAttribute<HarmonyPatch>();
            Assert.NotNull(attr);
        }

        [Fact]
        public void PartyScreenSortPatch_TargetsPartyScreenLogic()
        {
            var attr = typeof(PartyScreenSortPatch).GetCustomAttribute<HarmonyPatch>();
            Assert.Equal(typeof(PartyScreenLogic), attr.info.declaringType);
        }

        [Fact]
        public void PartyScreenSortPatch_TargetsInitializeTroopLists()
        {
            var attr = typeof(PartyScreenSortPatch).GetCustomAttribute<HarmonyPatch>();
            Assert.Equal("InitializeTroopLists", attr.info.methodName);
        }

        [Fact]
        public void PartyCompositionPatch_HasHarmonyPatchAttribute()
        {
            var attr = typeof(PartyCompositionPatch).GetCustomAttribute<HarmonyPatch>();
            Assert.NotNull(attr);
        }

        [Fact]
        public void PartyCompositionPatch_TargetsPartyScreenLogic()
        {
            var attr = typeof(PartyCompositionPatch).GetCustomAttribute<HarmonyPatch>();
            Assert.Equal(typeof(PartyScreenLogic), attr.info.declaringType);
        }

        [Fact]
        public void PartyScreenSortPatch_SortRosterInPlace_HandlesNull()
        {
            // Should not throw when passed null
            PartyScreenSortPatch.SortRosterInPlace(null);
        }
    }
}
