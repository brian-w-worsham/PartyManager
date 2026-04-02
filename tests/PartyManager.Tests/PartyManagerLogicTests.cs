using System.Collections.Generic;
using System.Linq;
using PartyManager;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using Xunit;

namespace PartyManager.Tests
{
    /// <summary>
    /// Tests for <see cref="PartyManagerLogic"/> sorting, upgrade detection,
    /// and prisoner recruitment logic.
    /// </summary>
    public class PartyManagerLogicTests
    {
        // ── SortRoster ─────────────────────────────────────────────

        [Fact]
        public void SortRoster_ReturnsEmptyList_WhenNull()
        {
            var result = PartyManagerLogic.SortRoster(null, PartyManagerLogic.SortType.TierDescending);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void SortRoster_ReturnsEmptyList_WhenEmpty()
        {
            var result = PartyManagerLogic.SortRoster(
                Enumerable.Empty<TroopRosterElement>(),
                PartyManagerLogic.SortType.TierDescending);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        // ── GetRecruitablePrisoners ────────────────────────────────

        [Fact]
        public void GetRecruitablePrisoners_ReturnsEmptyList_WhenRosterIsNull()
        {
            var result = PartyManagerLogic.GetRecruitablePrisoners(null, 10);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void GetRecruitablePrisoners_ReturnsEmptyList_WhenCapacityIsZero()
        {
            var result = PartyManagerLogic.GetRecruitablePrisoners(null, 0);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void GetRecruitablePrisoners_ReturnsEmptyList_WhenCapacityIsNegative()
        {
            var result = PartyManagerLogic.GetRecruitablePrisoners(null, -5);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        // ── GetSinglePathUpgrades ──────────────────────────────────

        [Fact]
        public void GetSinglePathUpgrades_ReturnsEmptyList_WhenRosterIsNull()
        {
            var result = PartyManagerLogic.GetSinglePathUpgrades(null);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        // ── GetAllAvailableUpgrades ────────────────────────────────

        [Fact]
        public void GetAllAvailableUpgrades_ReturnsEmptyList_WhenRosterIsNull()
        {
            var result = PartyManagerLogic.GetAllAvailableUpgrades(null);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        // ── GetPartyComposition ────────────────────────────────────

        [Fact]
        public void GetPartyComposition_ReturnsNoTroops_WhenRosterIsNull()
        {
            var result = PartyManagerLogic.GetPartyComposition(null);

            Assert.Equal("No troops", result);
        }

        // ── GetFormationClass ──────────────────────────────────────

        [Fact]
        public void GetFormationClass_ReturnsZero_WhenCharacterIsNull()
        {
            var result = PartyManagerLogic.GetFormationClass(null);

            Assert.Equal(0, result);
        }

        // ── UpgradeInfo ────────────────────────────────────────────

        [Fact]
        public void UpgradeInfo_StoresValues()
        {
            var info = new UpgradeInfo(null, 5, null);

            Assert.Null(info.Troop);
            Assert.Equal(5, info.Count);
            Assert.Null(info.Target);
        }

        // ── RecruitInfo ────────────────────────────────────────────

        [Fact]
        public void RecruitInfo_StoresValues()
        {
            var info = new RecruitInfo(null, 3);

            Assert.Null(info.Prisoner);
            Assert.Equal(3, info.Count);
        }
    }
}
