using DiskCardGame;
using HarmonyLib;
using InscryptionAPI.Card;

namespace InscryptionCommunityPatch.Card;

/// <summary>
/// Handles Sigil Disabling and Enabling.
/// </summary>
public class SigilDisablerAndEnablerClass
{
    /// <summary>
    /// Abilities Marked to be forcefully Included regardless of Configuration.
    /// </summary>
    public static List<Ability> AbilitiesToIncludeByForce = new List<Ability>();
    /// <summary>
    /// Abilities Marked to be forcefully Excluded regardless of Configuration.
    /// </summary>
    public static List<Ability> AbilitiesToExcludeByForce = new List<Ability>();
    /// <summary>
    /// A Boolean allowing Mod Makers to force Sigil Disabling Off/On irregardless of Configuration.
    /// </summary>
    public static bool EnableSigilDisabler =  PatchPlugin.configEnableSigilDisabler.Value;
    /// <summary>
    /// A Boolean allowing Mod Makers to force Sigil Enabling Off/On irregardless of Configuration.
    /// </summary>
    public static bool EnableSigilEnabler = PatchPlugin.configEnableSigilEnabler.Value;
    
    /// <summary>
    /// This patch handles the Enabling and Disabling of Sigils across all acts.
    /// <list type="table">
    ///     <listheader>The following are Configs that affect the Patch:</listheader>
    ///     <item><term><see cref="PatchPlugin.configEnableSigilDisabler"/></term><description>Enables the ability to Disable Unused Sigils from the Rulebook and Game during the run.</description></item>
    ///     <item><term><see cref="PatchPlugin.configEnableSigilEnabler"/></term><description>Enables the ability to Enable Used Sigils for the Rulebook and Game during the run.</description></item>
    ///     <item><term><see cref="PatchPlugin.configNeverHideSigils"/></term><description>This defines a List of Sigils that should Never be hidden.</description></item>
    ///     <item><term><see cref="PatchPlugin.configNeverShowSigils"/></term><description>This defines a List of Sigils that should Never be shown.</description></item>
    /// </list>
    /// </summary>
    public static void SigilDisablerAndEnabler()
    {
        if (!EnableSigilDisabler && !EnableSigilEnabler)
            return;
        List<CardInfo> AllCards = ScriptableObjectLoader<CardInfo>.AllData;
        List<AbilityInfo> AllAbilities = ScriptableObjectLoader<AbilityInfo>.AllData;
        List<Ability> AllAbilitiesOnCards = new List<Ability>();

        foreach (CardInfo info in AllCards)
        {
            foreach (Ability ability in info.DefaultAbilities)
            {
                AllAbilitiesOnCards.Add(ability);
            }
        }

        foreach (string ability in PatchPlugin.configNeverHideSigils.Value)
        {
            AbilityManager.FullAbility ability2 = AbilityManager.AllAbilities.FirstOrDefault(x => x.Info.name == ability);
            if (ability2 != null)
                AllAbilitiesOnCards.Add(ability2.Info.ability);
            else
                PatchPlugin.Logger.LogWarning($"Sigil Disabler and Enabler Failed to parse Ability {ability} for addition.");
        }
        
        foreach (string ability in PatchPlugin.configNeverShowSigils.Value)
        {
            AbilityManager.FullAbility ability2 = AbilityManager.AllAbilities.FirstOrDefault(x => x.Info.name == ability);
            if (ability2 != null)
                AllAbilitiesOnCards.RemoveAll(x => x == ability2.Info.ability);
            else
                PatchPlugin.Logger.LogWarning($"Sigil Disabler and Enabler Failed to parse Ability {ability} for removal.");
        }
        
        foreach (Ability ability in AbilitiesToIncludeByForce)
        {
            AllAbilitiesOnCards.Add(ability);
        }
        
        foreach (Ability ability in AbilitiesToExcludeByForce)
        {
            AllAbilitiesOnCards.RemoveAll(x => x == ability);
        }

        AllAbilitiesOnCards = AllAbilitiesOnCards.Distinct().ToList();
        
        foreach (AbilityInfo ability in AllAbilities)
        {
            if (PatchPlugin.configEnableSigilDisabler.Value && !AllAbilitiesOnCards.Contains(ability.ability))
            {
                ability.ClearMetaCategories();
                ability.SetPowerlevel(-999);
                ability.SetOpponentUsable(false);
            }
            if (PatchPlugin.configEnableSigilEnabler.Value && AllAbilitiesOnCards.Contains(ability.ability))
            {
                List<AbilityMetaCategory> metaCategories = new List<AbilityMetaCategory>();
                if (SaveManager.SaveFile.IsPart1 || SaveFile.IsAscension)
                {
                    metaCategories = new List<AbilityMetaCategory>()
                    {
                        AbilityMetaCategory.Part1Rulebook,
                        AbilityMetaCategory.Part1Modular
                    };

                    if (SaveFile.IsAscension)
                    {
                        metaCategories.Add(AbilityMetaCategory.AscensionUnlocked);
                    }
                }
                else if (SaveManager.SaveFile.IsPart3)
                {
                    metaCategories = new List<AbilityMetaCategory>()
                    {
                        AbilityMetaCategory.Part3Rulebook,
                        AbilityMetaCategory.Part3BuildACard,
                        AbilityMetaCategory.Part3Modular,
                        AbilityMetaCategory.BountyHunter
                    };
                }
                else if (SaveManager.SaveFile.IsGrimora)
                {
                    metaCategories.Add(AbilityMetaCategory.GrimoraRulebook);
                } 
                else if (SaveManager.SaveFile.IsMagnificus)
                {
                    metaCategories.Add(AbilityMetaCategory.MagnificusRulebook);
                }
                
                if (metaCategories.Count > 0)
                    ability.SetMetaCategories(metaCategories);
            }
        }
    }
}

[HarmonyPatch(typeof(LoadingScreenManager), "LoadGameData")]
internal class LoadingScreenManager_LoadGameData
{
    [HarmonyPostfix]
    internal static void PostFix()
    {
        SigilDisablerAndEnablerClass.SigilDisablerAndEnabler();
    }
}