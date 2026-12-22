using DiskCardGame;
using HarmonyLib;
using UnityEngine;

namespace InscryptionAPI.Resource;

/// <summary>
/// Manager class for adding new resources to the <see cref="ResourceBank"/>.
/// </summary>
public static class ResourceBankManager {
    /// <summary>
    /// Utility class containing all data need to add and use custom resources.
    /// </summary>
    public class ResourceData
    {
        /// <summary>
        /// The GUID of the mod adding this resource.
        /// </summary>
        public string PluginGUID;
        /// <summary>
        /// The description object for this resource.
        /// </summary>
        public ResourceBank.Resource Resource;
        /// <summary>
        /// If this resource is overriding an existing resource.
        /// </summary>
        public bool OverrideExistingResource;
    }

    /// <summary>
    /// IDs for easily retrieving vanilla decals through the API.
    /// </summary>
    public enum VanillaDecal {
        /// <summary>
        /// Used by Great White.
        /// </summary>
        Blood_1,
        /// <summary>
        /// Used by Great White.
        /// </summary>
        Blood_2,
        /// <summary>
        /// Used by Great White.
        /// </summary>
        Blood_3,
        /// <summary>
        /// Used by Great White.
        /// </summary>
        Blood_4,
        /// <summary>
        /// Used by Child 13.
        /// </summary>
        Child,
        /// <summary>
        /// Used by Mycologists.
        /// </summary>
        Fungus,
        /// <summary>
        /// Used by Goobert.
        /// </summary>
        Paint_1,
        /// <summary>
        /// Used by Goobert.
        /// </summary>
        Paint_2,
        /// <summary>
        /// Used by Goobert.
        /// </summary>
        Paint_3,
        /// <summary>
        /// Used by The Smoke.
        /// </summary>
        Smoke,
        /// <summary>
        /// Used by Greater Smoke.
        /// </summary>
        Smoke_AbilityHole,
        /// <summary>
        /// Used by Long Elk.
        /// </summary>
        Snelk_1,
        /// <summary>
        /// Used by Long Elk.
        /// </summary>
        Snelk_2,
        /// <summary>
        /// Used by Long Elk.
        /// </summary>
        Snelk_3,
        /// <summary>
        /// Used by Long Elk.
        /// </summary>
        Snelk_4,
        /// <summary>
        /// Used by Long Elk.
        /// </summary>
        Snelk_5,
        /// <summary>
        /// Used by Long Elk.
        /// </summary>
        Snelk_6,
        /// <summary>
        /// Used by Long Elk.
        /// </summary>
        Snelk_Main,
        /// <summary>
        /// Used by Mycologists.
        /// </summary>
        Stitches
    }

    /// <summary>
    /// IDs mapping vanilla scale weight prefabs.
    /// </summary>
    public enum VanillaScaleWeight {
        /// <summary>
        /// Default Act 1 weight
        /// </summary>
        Weight,
        /// <summary>
        /// Default Act 3 weight
        /// </summary>
        Weight_Bolt,
        /// <summary>
        /// Weight representing a really small file
        /// </summary>
        Weight_DataFile_B,
        /// <summary>
        /// Weight representing a really big file
        /// </summary>
        Weight_DataFile_GB,
        /// <summary>
        /// Weight representing a small file
        /// </summary>
        Weight_DataFile_KB,
        /// <summary>
        /// Weight representing a big file
        /// </summary>
        Weight_DataFile_MB,
        /// <summary>
        /// Weight used by the Dagger item
        /// </summary>
        Weight_EyeBall,
        /// <summary>
        /// Weight used by the Pliers item
        /// </summary>
        Weight_RealTooth,
        /// <summary>
        /// Default Grimora weight
        /// </summary>
        Weight_Skull
    }

    /// <summary>
    /// The resource path Inscryption uses to retrieve vanilla ability icons.
    /// </summary>
    public const string ABILITY_ICONS_PATH = "Art/Cards/AbilityIcons/";
    /// <summary>
    /// The resource path Inscryption uses to retrieve card battle idle events.
    /// </summary>
    public const string CARD_BATTLE_IDLE_EVENTS_PATH = "Prefabs/Environment/CardBattleIdleEvents/";
    /// <summary>
    /// The resource path Inscryption uses to retrieve decals.
    /// </summary>
    public const string DECALS_PATH = "Art/Cards/Decals/";
    /// <summary>
    /// The resource path Inscryption uses to retrieve scale weight prefabs.
    /// </summary>
    public const string SCALE_WEIGHT_PATH = "Prefabs/Environment/ScaleWeights/";
    /// <summary>
    /// The resource path Inscryption uses to retrieve table effect prefabs.
    /// </summary>
    public const string TABLE_EFFECTS_PATH = "Prefabs/Environment/TableEffects/";
    /// <summary>
    /// The resource path used by the API to store custom resources intended to be shared between mods.
    /// </summary>
    public const string API_RESOURCES_TEXTURES_PATH = "InscryptionAPI/ModResources/Textures/";
    /// <summary>
    /// The resource path used by the API to store custom resources intended to be shared between mods.
    /// </summary>
    public const string API_RESOURCES_SPRITES_PATH = "InscryptionAPI/ModResources/Sprites/";

    private static readonly List<ResourceData> CustomResources = new();

    /// <summary>
    /// Adds a new resource to the API that can be retrieved from the <see cref="ResourceBank"/>.
    /// </summary>
    /// <param name="pluginGUID">The GUID of the mod adding the resource.</param>
    /// <param name="path">The path the resource will be located at in the <see cref="ResourceBank"/>.</param>
    /// <param name="unityObject">The <see cref="UnityObject"/> that will be stored as a resource.</param>
    /// <param name="overrideExistingAsset">If the resource will override an existing resource asset.</param>
    /// <returns>The <see cref="ResourceData"/> for the newly created resource.</returns>
    public static ResourceData Add(string pluginGUID, string path, UnityObject unityObject, bool overrideExistingAsset = false)
    {
        return Add(pluginGUID, new ResourceBank.Resource()
        {
            path = path,
            asset = unityObject
        }, overrideExistingAsset);
    }

    /// <summary>
    /// Adds a new resource to the API that can be retrieved from the <see cref="ResourceBank"/>.
    /// </summary>
    /// <param name="pluginGUID">The GUID of the mod adding the resource.</param>
    /// <param name="resource">The resource to add to the <see cref="ResourceBank"/>.</param>
    /// <param name="overrideExistingAsset">If the resource will override an existing resource asset.</param>
    /// <returns>The <see cref="ResourceData"/> for the newly created resource, or null if <paramref name="resource"/> is null.</returns>
    public static ResourceData Add(string pluginGUID, ResourceBank.Resource resource, bool overrideExistingAsset = false)
    {
        if (resource == null)
        {
            InscryptionAPIPlugin.Logger.LogError(pluginGUID + " cannot add null resources!");
            return null;
        }
        if (string.IsNullOrEmpty(resource.path))
        {
            InscryptionAPIPlugin.Logger.LogError($"{pluginGUID} Attempting to add resource with empty path! '{resource.path}' and asset {resource.asset}");
            return null;
        }

        ResourceData resourceData = new()
        {
            PluginGUID = pluginGUID,
            Resource = resource,
            OverrideExistingResource = overrideExistingAsset
        };

        CustomResources.Add(resourceData);
        return resourceData;
    }

    /// <summary>
    /// Adds a custom <see cref="GameObject"/> resource located at the path Inscryption uses to retrieve Prefabs when instantiating weights for the scales.
    /// </summary>
    /// <param name="pluginGUID">The GUID of the plugin adding the resource.</param>
    /// <param name="resourceName">The name used to identify the resource. Used when retrieving it from the <see cref="ResourceBank"/>.</param>
    /// <param name="prefab">The scales weight <see cref="GameObject"/>.</param>
    /// <param name="overrideExistingAsset">If we should override any existing asset that shares this resource's path.</param>
    public static ResourceData AddScaleWeightPrefab(string pluginGUID, string resourceName, GameObject prefab, bool overrideExistingAsset = false) {
        return Add(pluginGUID, SCALE_WEIGHT_PATH + resourceName, prefab, overrideExistingAsset);
    }

    /// <summary>
    /// Adds a custom <see cref="GameObject"/> resource located at the path Inscryption uses to retrieve Prefabs when instantiating card battle idle events, eg, the spider.
    /// </summary>
    /// <remarks>
    /// Note: Object must have a <see cref="CardBattleIdleEvent"/> component attached.
    /// </remarks>
    /// <param name="pluginGUID">The GUID of the plugin adding the resource.</param>
    /// <param name="resourceName">The name used to identify the resource. Used when retrieving it from the <see cref="ResourceBank"/>.</param>
    /// <param name="eventPrefab">The <see cref="GameObject"/> for the <see cref="CardBattleIdleEvent"/>.</param>
    /// <param name="overrideExistingAsset">If we should override any existing asset that shares this resource's path.</param>
    public static ResourceData AddCardBattleIdleEvent(string pluginGUID, string resourceName, GameObject eventPrefab, bool overrideExistingAsset = false) {
        return Add(pluginGUID, CARD_BATTLE_IDLE_EVENTS_PATH + resourceName, eventPrefab, overrideExistingAsset);
    }

    /// <summary>
    /// Adds a custom <see cref="GameObject"/> resource located at the path Inscryption uses to retrieve Prefabs when instantiating first person animations.
    /// </summary>
    /// <remarks>
    /// Note: The game checks the Prefab's children for the <see cref="Animator"/> and <see cref="FirstPersonAnimatorObject"/> components.
    /// </remarks>
    /// <param name="pluginGUID">The GUID of the plugin adding the resource.</param>
    /// <param name="resourceName">The name used to identify the resource. Used when retrieving it from the <see cref="ResourceBank"/>.</param>
    /// <param name="animPrefab">The <see cref="GameObject"/> for the first person animation.</param>
    /// <param name="overrideExistingAsset">If we should override any existing asset that shares this resource's path.</param>
    public static ResourceData AddFirstPersonAnimation(string pluginGUID, string resourceName, GameObject animPrefab, bool overrideExistingAsset = false) {
        return Add(pluginGUID, "Prefabs/FirstPersonAnimations/" + resourceName, animPrefab, overrideExistingAsset);
    }

    /// <summary>
    /// Adds a custom <see cref="GameObject"/> resource located at the path Inscryption uses to retrieve Prefabs when instantiating table effects, ie, during boss fights.
    /// </summary>
    /// <param name="pluginGUID">The GUID of the plugin adding the resource.</param>
    /// <param name="resourceName">The name used to identify the resource. Used when retrieving it from the <see cref="ResourceBank"/>.</param>
    /// <param name="tableEffectPrefab">The <see cref="GameObject"/> for the table effect.</param>
    /// <param name="overrideExistingAsset">If we should override any existing asset that shares this resource's path.</param>
    public static ResourceData AddTableEffect(string pluginGUID, string resourceName, GameObject tableEffectPrefab, bool overrideExistingAsset = false) {
        return Add(pluginGUID, TABLE_EFFECTS_PATH + resourceName, tableEffectPrefab, overrideExistingAsset);
    }

    /// <summary>
    /// Adds a custom <see cref="GameObject"/> resource located at the path Inscryption uses to retrieve Prefabs when generating map scenery.
    /// </summary>
    /// <param name="pluginGUID">The GUID of the plugin adding the resource.</param>
    /// <param name="resourceName">The name used to identify the resource. Used when retrieving it from the <see cref="ResourceBank"/>.</param>
    /// <param name="sceneryPrefab">The map scenery <see cref="GameObject"/>.</param>
    /// <param name="overrideExistingAsset">If we should override any existing asset that shares this resource's path.</param>
    public static ResourceData AddMapScenery(string pluginGUID, string resourceName, GameObject sceneryPrefab, bool overrideExistingAsset = false) {
        return Add(pluginGUID, SceneryData.PREFABS_ROOT + resourceName, sceneryPrefab, overrideExistingAsset);
    }

    /// <summary>
    /// Adds a custom <see cref="Texture"/> resource located at the path Inscryption uses to retrieve ability icons.
    /// </summary>
    /// <param name="pluginGUID">The GUID of the plugin adding the resource.</param>
    /// <param name="resourceName">The name used to identify the resource. Used when retrieving it from the <see cref="ResourceBank"/>.</param>
    /// <param name="iconTexture">The ability icon's texture.</param>
    /// <param name="overrideExistingAsset">If we should override any existing asset that shares this resource's path.</param>
    public static ResourceData AddAbilityIcon(string pluginGUID, string resourceName, Texture iconTexture, bool overrideExistingAsset = false) {
        return Add(pluginGUID, ABILITY_ICONS_PATH + resourceName, iconTexture, overrideExistingAsset);
    }

    /// <summary>
    /// Adds a custom <see cref="Texture"/> resource located at the path Inscryption uses to retrieve card decal textures.
    /// </summary>
    /// <param name="pluginGUID">The GUID of the plugin adding the resource.</param>
    /// <param name="resourceName">The name used to identify the resource. Used when retrieving it from the <see cref="ResourceBank"/>.</param>
    /// <param name="decalTexture">The decal texture.</param>
    /// <param name="overrideExistingAsset">If we should override any existing asset that shares this resource's path.</param>
    public static ResourceData AddDecal(string pluginGUID, string resourceName, Texture decalTexture, bool overrideExistingAsset = false) {
        return Add(pluginGUID, DECALS_PATH + resourceName, decalTexture, overrideExistingAsset);
    }

    /// <summary>
    /// Adds a custom <see cref="Texture"/> resource located at the path the API uses to store shared modding resources.
    /// </summary>
    /// <param name="pluginGUID">The GUID of the plugin adding the resource.</param>
    /// <param name="resourceKey">The name used to identify the resource. Used when retrieving it from the <see cref="ResourceBank"/>.</param>
    /// <param name="texture">The custom texture.</param>
    /// <param name="overrideExistingAsset">If we should override any existing asset that shares this resource's path.</param>
    public static ResourceData AddSharedModResource(string pluginGUID, string resourceKey, Texture texture, bool overrideExistingAsset = false) {
        return Add(pluginGUID, API_RESOURCES_TEXTURES_PATH + resourceKey, texture, overrideExistingAsset);
    }

    /// <summary>
    /// Adds a custom <see cref="Sprite"/> resource located at the path the API uses to store shared modding resources.
    /// </summary>
    /// <param name="pluginGUID">The GUID of the plugin adding the resource.</param>
    /// <param name="resourceKey">The name used to identify the resource. Used when retrieving it from the <see cref="ResourceBank"/>.</param>
    /// <param name="sprite">The custom sprite.</param>
    /// <param name="overrideExistingAsset">If we should override any existing asset that shares this resource's path.</param>
    public static ResourceData AddSharedModResource(string pluginGUID, string resourceKey, Sprite sprite, bool overrideExistingAsset = false) {
        return Add(pluginGUID, API_RESOURCES_SPRITES_PATH + resourceKey, sprite, overrideExistingAsset);
    }

    /// <summary>
    /// Retrieves a shared mod resource <see cref="Texture"/> with the given key.
    /// </summary>
    /// <param name="key">The name of the shared mod resource.</param>
    /// <param name="pluginGuid">The GUID of the plugin that added the modded resource. Used if multiple resources share the same key.</param>
    /// <returns>The texture with the given key and GUID, or null.</returns>
    public static Texture GetSharedModResourceTexture(string key, string pluginGuid = null) {
        List<ResourceData> allData = CustomResources.FindAll(x => x.Resource.path == API_RESOURCES_TEXTURES_PATH + key);
        if (allData.Count > 1 && !string.IsNullOrEmpty(pluginGuid)) {
            allData.RemoveAll(x => x.PluginGUID != pluginGuid);
        }

        if (allData.Count == 0) {
            InscryptionAPIPlugin.Logger.LogWarning($"Could not find shared mod texture with key [{key}] and GUID [{pluginGuid}]");
            return null;
        }

        return allData[0].Resource.asset as Texture;
    }

    /// <summary>
    /// Retrieves a shared mod resource <see cref="Sprite"/> with the given key.
    /// </summary>
    /// <param name="key">The name of the shared mod resource.</param>
    /// <param name="pluginGuid">The GUID of the plugin that added the modded resource. Used if multiple resources share the same key.</param>
    /// <returns>The texture with the given key and GUID, or null.</returns>
    public static Sprite GetSharedModResourceSprite(string key, string pluginGuid = null) {
        List<ResourceData> allData = CustomResources.FindAll(x => x.Resource.path == API_RESOURCES_SPRITES_PATH + key);
        if (allData.Count > 1 && !string.IsNullOrEmpty(pluginGuid)) {
            allData.RemoveAll(x => x.PluginGUID != pluginGuid);
        }

        if (allData.Count == 0) {
            InscryptionAPIPlugin.Logger.LogWarning($"Could not find shared mod texture with key [{key}] and GUID [{pluginGuid}]");
            return null;
        }

        return allData[0].Resource.asset as Sprite;
    }

    /// <summary>
    /// Retrieves a vanilla decal <see cref="Texture"/>.
    /// </summary>
    /// <param name="id">The ID of the decal you want to retrieve.</param>
    /// <returns>The decal texture with the given ID.</returns>
    public static Texture GetVanillaDecal(VanillaDecal id) {
        string key = "decal_" + id.ToString().ToLowerInvariant();
        return ResourceBank.Get<Texture>(DECALS_PATH + key);
    }

    /// <summary>
    /// Retrieves a vanilla scale weight <see cref="GameObject"/>.
    /// </summary>
    /// <param name="id">The ID of the scale weight you want to retrieve.</param>
    /// <returns>The weight prefab with the given ID.</returns>
    public static GameObject GetVanillaScaleWeight(VanillaScaleWeight id) {
        return ResourceBank.Get<GameObject>(SCALE_WEIGHT_PATH + id.ToString());
    }

    [HarmonyPatch(typeof(ResourceBank), "Awake", new Type[] { })]
    internal class ResourceBank_Awake
    {
        public static void Postfix(ResourceBank __instance)
        {
            Dictionary<string, ResourceBank.Resource> existingPaths = new();
            foreach (ResourceBank.Resource resource in __instance.resources)
            {
                string resourcePath = resource.path;
                if (!existingPaths.ContainsKey(resourcePath))
                    existingPaths[resourcePath] = resource;
            }

            foreach (ResourceData resourceData in CustomResources)
            {
                string resourcePath = resourceData.Resource.path;
                if (existingPaths.TryGetValue(resourcePath, out ResourceBank.Resource resource))
                {
                    if (resourceData.OverrideExistingResource)
                    {
                        resource.asset = resourceData.Resource.asset;
                        continue;
                    }
                    else
                    {
                        InscryptionAPIPlugin.Logger.LogWarning($"Cannot add new resource at path {resourcePath} because it already exists with asset {resource.asset}!");
                    }
                }
                else
                {
                    existingPaths[resourcePath] = resourceData.Resource;
                }
                __instance.resources.Add(resourceData.Resource);
            }
        }
    }
}
