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
    /// Provides functionality to recruit all available prisoners
    /// from the player party's prisoner roster up to party capacity.
    /// </summary>
    internal static class RecruitAllPrisonersPatch
    {
        /// <summary>
        /// Recruits all available prisoners from the player's prisoner roster
        /// into the main party, up to the remaining party capacity.
        /// </summary>
        /// <returns>The number of prisoners recruited.</returns>
        internal static int RecruitAllPrisoners()
        {
            try
            {
                var party = MobileParty.MainParty;
                if (party == null)
                    return 0;

                var prisonerRoster = party.PrisonRoster;
                var memberRoster = party.MemberRoster;
                if (prisonerRoster == null || memberRoster == null)
                    return 0;

                int partyLimit = party.Party.PartySizeLimit;
                int currentSize = memberRoster.TotalManCount;
                int remainingCapacity = partyLimit - currentSize;

                var recruitable = PartyManagerLogic.GetRecruitablePrisoners(
                    prisonerRoster, remainingCapacity);

                int totalRecruited = 0;
                foreach (var recruit in recruitable)
                {
                    prisonerRoster.AddToCounts(recruit.Prisoner, -recruit.Count);
                    memberRoster.AddToCounts(recruit.Prisoner, recruit.Count);
                    totalRecruited += recruit.Count;
                }

                if (totalRecruited > 0)
                {
                    InformationManager.DisplayMessage(
                        new InformationMessage(
                            $"Party Manager: Recruited {totalRecruited} prisoners.", Colors.Green));
                }

                return totalRecruited;
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(
                    new InformationMessage(
                        $"Party Manager: Recruit error: {ex.Message}", Colors.Red));
                return 0;
            }
        }
    }
}
