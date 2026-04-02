using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace PartyManager
{
    /// <summary>
    /// Core logic for party management operations: sorting rosters,
    /// upgrading troops, and recruiting prisoners.
    /// </summary>
    internal static class PartyManagerLogic
    {
        /// <summary>
        /// Sorting criteria for troops in a roster.
        /// </summary>
        internal enum SortType
        {
            TierDescending,
            TierAscending,
            TypeThenTier,
            Alphabetical
        }

        /// <summary>
        /// Sorts the given <paramref name="roster"/> of troop elements by the
        /// specified <paramref name="sortType"/>. Hero characters are always
        /// placed first and are not reordered.
        /// </summary>
        /// <returns>A new sorted list of roster elements.</returns>
        internal static List<TroopRosterElement> SortRoster(
            IEnumerable<TroopRosterElement> elements, SortType sortType)
        {
            if (elements == null)
                return new List<TroopRosterElement>();

            var heroes = new List<TroopRosterElement>();
            var troops = new List<TroopRosterElement>();

            foreach (var element in elements)
            {
                if (element.Character != null && element.Character.IsHero)
                    heroes.Add(element);
                else
                    troops.Add(element);
            }

            IEnumerable<TroopRosterElement> sorted;
            switch (sortType)
            {
                case SortType.TierDescending:
                    sorted = troops.OrderByDescending(e => e.Character?.Tier ?? 0)
                                   .ThenBy(e => e.Character?.Name?.ToString() ?? "");
                    break;
                case SortType.TierAscending:
                    sorted = troops.OrderBy(e => e.Character?.Tier ?? 0)
                                   .ThenBy(e => e.Character?.Name?.ToString() ?? "");
                    break;
                case SortType.TypeThenTier:
                    sorted = troops.OrderBy(e => GetFormationClass(e.Character))
                                   .ThenByDescending(e => e.Character?.Tier ?? 0)
                                   .ThenBy(e => e.Character?.Name?.ToString() ?? "");
                    break;
                case SortType.Alphabetical:
                    sorted = troops.OrderBy(e => e.Character?.Name?.ToString() ?? "");
                    break;
                default:
                    sorted = troops;
                    break;
            }

            var result = new List<TroopRosterElement>(heroes);
            result.AddRange(sorted);
            return result;
        }

        /// <summary>
        /// Returns the default formation class index for a character
        /// (Infantry=0, Ranged=1, Cavalry=2, HorseArcher=3).
        /// </summary>
        internal static int GetFormationClass(CharacterObject character)
        {
            if (character == null)
                return 0;

            return (int)character.DefaultFormationClass;
        }

        /// <summary>
        /// Finds all troops in the player's party that can be upgraded along a
        /// single upgrade path (i.e. exactly one upgrade target) and returns
        /// information about each upgrade.
        /// </summary>
        /// <returns>
        /// A list of tuples containing (CharacterObject troop, int count,
        /// CharacterObject upgradeTarget).
        /// </returns>
        internal static List<UpgradeInfo> GetSinglePathUpgrades(TroopRoster roster)
        {
            var upgrades = new List<UpgradeInfo>();
            if (roster == null)
                return upgrades;

            for (int i = 0; i < roster.Count; i++)
            {
                var element = roster.GetElementCopyAtIndex(i);
                var character = element.Character;
                if (character == null || character.IsHero)
                    continue;

                int count = element.Number;
                if (count <= 0)
                    continue;

                var upgradeTargets = character.UpgradeTargets;
                if (upgradeTargets == null || upgradeTargets.Length != 1)
                    continue;

                upgrades.Add(new UpgradeInfo(character, count, upgradeTargets[0]));
            }

            return upgrades;
        }

        /// <summary>
        /// Finds all troops in the party that have any available upgrades
        /// (single or multi-path) and returns information about them.
        /// Multi-path troops are included with only the first target.
        /// </summary>
        internal static List<UpgradeInfo> GetAllAvailableUpgrades(TroopRoster roster)
        {
            var upgrades = new List<UpgradeInfo>();
            if (roster == null)
                return upgrades;

            for (int i = 0; i < roster.Count; i++)
            {
                var element = roster.GetElementCopyAtIndex(i);
                var character = element.Character;
                if (character == null || character.IsHero)
                    continue;

                int count = element.Number;
                if (count <= 0)
                    continue;

                var upgradeTargets = character.UpgradeTargets;
                if (upgradeTargets == null || upgradeTargets.Length == 0)
                    continue;

                upgrades.Add(new UpgradeInfo(character, count, upgradeTargets[0]));
            }

            return upgrades;
        }

        /// <summary>
        /// Calculates how many prisoners of each type can be recruited
        /// from <paramref name="prisonerRoster"/> up to the given
        /// <paramref name="remainingCapacity"/>.
        /// </summary>
        /// <returns>
        /// A list of tuples with (CharacterObject prisoner, int countToRecruit).
        /// </returns>
        internal static List<RecruitInfo> GetRecruitablePrisoners(
            TroopRoster prisonerRoster, int remainingCapacity)
        {
            var result = new List<RecruitInfo>();
            if (prisonerRoster == null || remainingCapacity <= 0)
                return result;

            int remaining = remainingCapacity;
            for (int i = 0; i < prisonerRoster.Count && remaining > 0; i++)
            {
                var element = prisonerRoster.GetElementCopyAtIndex(i);
                var character = element.Character;
                if (character == null || character.IsHero)
                    continue;

                int conformable = element.Number;
                if (conformable <= 0)
                    continue;

                int toRecruit = Math.Min(conformable, remaining);
                result.Add(new RecruitInfo(character, toRecruit));
                remaining -= toRecruit;
            }

            return result;
        }

        /// <summary>
        /// Builds a summary string showing the composition of troops in a roster,
        /// grouped by formation type.
        /// </summary>
        internal static string GetPartyComposition(TroopRoster roster)
        {
            if (roster == null || roster.TotalManCount == 0)
                return "No troops";

            int infantry = 0;
            int ranged = 0;
            int cavalry = 0;
            int horseArcher = 0;
            int heroes = 0;
            int total = 0;

            for (int i = 0; i < roster.Count; i++)
            {
                var element = roster.GetElementCopyAtIndex(i);
                if (element.Character == null)
                    continue;

                int count = element.Number;
                total += count;

                if (element.Character.IsHero)
                {
                    heroes += count;
                    continue;
                }

                switch (element.Character.DefaultFormationClass)
                {
                    case FormationClass.Infantry:
                    case FormationClass.HeavyInfantry:
                        infantry += count;
                        break;
                    case FormationClass.Ranged:
                    case FormationClass.LightCavalry:
                        ranged += count;
                        break;
                    case FormationClass.Cavalry:
                    case FormationClass.HeavyCavalry:
                        cavalry += count;
                        break;
                    case FormationClass.HorseArcher:
                        horseArcher += count;
                        break;
                    default:
                        infantry += count;
                        break;
                }
            }

            return $"Total: {total} | Heroes: {heroes} | Infantry: {infantry} | " +
                   $"Ranged: {ranged} | Cavalry: {cavalry} | Horse Archer: {horseArcher}";
        }
    }

    /// <summary>
    /// Information about a troop upgrade operation.
    /// </summary>
    internal sealed class UpgradeInfo
    {
        internal CharacterObject Troop { get; }
        internal int Count { get; }
        internal CharacterObject Target { get; }

        internal UpgradeInfo(CharacterObject troop, int count, CharacterObject target)
        {
            Troop = troop;
            Count = count;
            Target = target;
        }
    }

    /// <summary>
    /// Information about a prisoner recruitment operation.
    /// </summary>
    internal sealed class RecruitInfo
    {
        internal CharacterObject Prisoner { get; }
        internal int Count { get; }

        internal RecruitInfo(CharacterObject prisoner, int count)
        {
            Prisoner = prisoner;
            Count = count;
        }
    }
}
