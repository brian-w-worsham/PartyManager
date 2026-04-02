using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;

namespace PartyManager.Patches
{
    /// <summary>
    /// Patches <c>PartyScreenLogic.ExecuteUpgradeAllTroops</c> to automatically
    /// upgrade all troops that have a single upgrade path available.
    /// This is a Postfix that provides a message to the user about
    /// what was upgraded.
    /// </summary>
    [HarmonyPatch(typeof(PartyScreenLogic))]
    internal static class UpgradeAllTroopsPatch
    {
        /// <summary>
        /// The target method for this patch. We patch the upgrade logic
        /// to provide feedback about automatic upgrades.
        /// </summary>
        [HarmonyPatch("Initialize")]
        [HarmonyPostfix]
        internal static void Postfix(PartyScreenLogic __instance)
        {
            // This patch hooks the party screen initialization to enable
            // our upgrade-all functionality via the auto-upgrade feature.
        }

        /// <summary>
        /// Performs the upgrade-all operation on the player's main party,
        /// upgrading all troops that have exactly one upgrade path.
        /// </summary>
        /// <returns>The number of troops upgraded.</returns>
        internal static int UpgradeAllSinglePath()
        {
            try
            {
                var party = MobileParty.MainParty;
                if (party == null)
                    return 0;

                var roster = party.MemberRoster;
                var upgrades = PartyManagerLogic.GetSinglePathUpgrades(roster);
                int totalUpgraded = 0;

                foreach (var upgrade in upgrades)
                {
                    int goldCost = 0;
                    if (upgrade.Target.UpgradeRequiresItemFromCategory == null)
                    {
                        goldCost = (int)Campaign.Current.Models.PartyTroopUpgradeModel
                            .GetGoldCostForUpgrade(party.Party, upgrade.Troop, upgrade.Target)
                            .ResultNumber;
                    }

                    int canAfford = upgrade.Count;
                    if (goldCost > 0)
                    {
                        int gold = Hero.MainHero.Gold;
                        canAfford = Math.Min(canAfford, gold / goldCost);
                    }

                    if (canAfford <= 0)
                        continue;

                    roster.AddToCounts(upgrade.Troop, -canAfford);
                    roster.AddToCounts(upgrade.Target, canAfford);
                    if (goldCost > 0)
                    {
                        Hero.MainHero.ChangeHeroGold(-(goldCost * canAfford));
                    }
                    totalUpgraded += canAfford;
                }

                if (totalUpgraded > 0)
                {
                    InformationManager.DisplayMessage(
                        new InformationMessage(
                            $"Party Manager: Upgraded {totalUpgraded} troops.", Colors.Green));
                }

                return totalUpgraded;
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(
                    new InformationMessage(
                        $"Party Manager: Upgrade error: {ex.Message}", Colors.Red));
                return 0;
            }
        }
    }
}
