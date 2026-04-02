using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace PartyManager.Patches
{
    /// <summary>
    /// Patches <c>PartyScreenLogic.InitializeTroopLists</c> to show a
    /// party composition tooltip when the party screen is opened.
    /// </summary>
    [HarmonyPatch(typeof(PartyScreenLogic), "InitializeTroopLists")]
    internal static class PartyCompositionPatch
    {
        /// <summary>
        /// After the party screen initializes, displays a message with
        /// the current party composition (troop type counts).
        /// </summary>
        [HarmonyPostfix]
        internal static void ShowComposition()
        {
            try
            {
                var party = MobileParty.MainParty;
                if (party == null)
                    return;

                var composition = PartyManagerLogic.GetPartyComposition(party.MemberRoster);
                InformationManager.DisplayMessage(
                    new InformationMessage(
                        $"Party Manager: {composition}", Colors.Cyan));
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(
                    new InformationMessage(
                        $"Party Manager: Composition error: {ex.Message}", Colors.Yellow));
            }
        }
    }
}
