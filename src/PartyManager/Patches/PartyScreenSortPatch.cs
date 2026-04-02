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
    /// Patches <c>PartyScreenLogic.InitializeTroopLists</c> to automatically
    /// sort the player's troop roster by tier (highest first) when the
    /// party screen is opened.
    /// </summary>
    [HarmonyPatch(typeof(PartyScreenLogic), "InitializeTroopLists")]
    internal static class PartyScreenSortPatch
    {
        /// <summary>
        /// After the party screen initializes its troop lists, re-sorts
        /// the player's party roster by tier descending.
        /// </summary>
        internal static void Postfix(PartyScreenLogic __instance)
        {
            try
            {
                var playerParty = MobileParty.MainParty;
                if (playerParty == null)
                    return;

                var roster = playerParty.MemberRoster;
                if (roster == null || roster.Count <= 1)
                    return;

                SortRosterInPlace(roster);
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(
                    new InformationMessage(
                        $"Party Manager: Sort error: {ex.Message}", Colors.Yellow));
            }
        }

        /// <summary>
        /// Sorts a <see cref="TroopRoster"/> in place by tier descending,
        /// keeping hero characters at the top.
        /// </summary>
        internal static void SortRosterInPlace(TroopRoster roster)
        {
            if (roster == null || roster.Count <= 1)
                return;

            var elements = new List<TroopRosterElement>();
            for (int i = 0; i < roster.Count; i++)
            {
                elements.Add(roster.GetElementCopyAtIndex(i));
            }

            var sorted = PartyManagerLogic.SortRoster(elements, PartyManagerLogic.SortType.TierDescending);

            roster.Clear();
            foreach (var element in sorted)
            {
                if (element.Character != null)
                {
                    roster.AddToCounts(element.Character, element.Number, false,
                        element.WoundedNumber, element.Xp);
                }
            }
        }
    }
}
