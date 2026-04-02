using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace PartyManager
{
    /// <summary>
    /// Entry point for the PartyManager mod. Applies Harmony patches and
    /// registers campaign behaviors for party management features including
    /// auto-sorting, batch upgrading, and batch prisoner recruitment.
    /// </summary>
    public class SubModule : MBSubModuleBase
    {
        /// <summary>Harmony instance used to apply and revert all patches.</summary>
        private Harmony _harmony;

        /// <summary>
        /// Called when the module is first loaded. Applies all Harmony patches
        /// and displays a confirmation message.
        /// </summary>
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            try
            {
                _harmony = new Harmony("com.partymanager.bannerlord");
                _harmony.PatchAll();
                InformationManager.DisplayMessage(
                    new InformationMessage("Party Manager: Loaded successfully.", Colors.Green));
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(
                    new InformationMessage($"Party Manager load error: {ex.Message}", Colors.Red));
            }
        }

        /// <summary>
        /// Called when a game starts. Registers the <see cref="PartyManagerBehavior"/>
        /// for managing hotkey-based party operations during a campaign.
        /// </summary>
        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);
            if (game.GameType is Campaign)
            {
                CampaignGameStarter campaignStarter = (CampaignGameStarter)gameStarterObject;
                campaignStarter.AddBehavior(new PartyManagerBehavior());
            }
        }

        /// <summary>
        /// Called when the module is unloaded. Reverts all Harmony patches
        /// applied by this mod.
        /// </summary>
        protected override void OnSubModuleUnloaded()
        {
            base.OnSubModuleUnloaded();
            _harmony?.UnpatchAll("com.partymanager.bannerlord");
        }
    }
}
