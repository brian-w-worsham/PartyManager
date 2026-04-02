using TaleWorlds.CampaignSystem;

namespace PartyManager
{
    /// <summary>
    /// Campaign behavior that handles party management events during gameplay.
    /// Provides hooks for auto-sorting and upgrade/recruit tracking.
    /// </summary>
    internal class PartyManagerBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            // Register for relevant campaign events
        }

        public override void SyncData(IDataStore dataStore)
        {
            // No persistent data to save
        }
    }
}
