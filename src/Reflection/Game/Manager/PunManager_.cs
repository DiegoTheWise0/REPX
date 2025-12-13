using Photon.Pun;
using REPX.Extensions;
using System.Collections;

namespace REPX.Reflection.Game.Manager;

public static class PunManager_
{
    public static void Awake(this PunManager punmanager)
        => punmanager.InvokeMethod(nameof(Awake));

    public static void Start(this PunManager punmanager)
        => punmanager.InvokeMethod(nameof(Start));

    public static void SetItemNameLOGIC(this PunManager punmanager, string name, int photonViewID, ItemAttributes _itemAttributes)
        => punmanager.InvokeMethod(nameof(SetItemNameLOGIC), name, photonViewID, _itemAttributes);

    public static void Update(this PunManager punmanager)
        => punmanager.InvokeMethod(nameof(Update));

    public static void SpawnShopItem(this PunManager punmanager, ItemVolume itemVolume, List<Item> itemList, ref int spawnCount, bool isSecret)
        => punmanager.InvokeMethod(nameof(SpawnShopItem), itemVolume, itemList, spawnCount, isSecret);

    public static void SpawnItem(this PunManager punmanager, Item item, ItemVolume volume)
        => punmanager.InvokeMethod(nameof(SpawnItem), item, volume);

    public static void AddingItemLOGIC(this PunManager punmanager, string itemName, int index, int photonViewID, ItemAttributes itemAttributes)
        => punmanager.InvokeMethod(nameof(AddingItemLOGIC), itemName, index, photonViewID, itemAttributes);

    public static void UpdateHealthRightAway(this PunManager punmanager, string playerName)
        => punmanager.InvokeMethod(nameof(UpdateHealthRightAway), playerName);

    public static void UpdateEnergyRightAway(this PunManager punmanager, string _steamID)
        => punmanager.InvokeMethod(nameof(UpdateEnergyRightAway), _steamID);

    public static void UpdateExtraJumpRightAway(this PunManager punmanager, string _steamID)
        => punmanager.InvokeMethod(nameof(UpdateExtraJumpRightAway), _steamID);

    public static void UpdateMapPlayerCountRightAway(this PunManager punmanager, string _steamID)
        => punmanager.InvokeMethod(nameof(UpdateMapPlayerCountRightAway), _steamID);

    public static void UpdateTumbleLaunchRightAway(this PunManager punmanager, string _steamID)
        => punmanager.InvokeMethod(nameof(UpdateTumbleLaunchRightAway), _steamID);

    public static void UpdateSprintSpeedRightAway(this PunManager punmanager, string _steamID)
        => punmanager.InvokeMethod(nameof(UpdateSprintSpeedRightAway), _steamID);

    public static void UpdateGrabStrengthRightAway(this PunManager punmanager, string _steamID)
        => punmanager.InvokeMethod(nameof(UpdateGrabStrengthRightAway), _steamID);

    public static void UpdateThrowStrengthRightAway(this PunManager punmanager, string _steamID)
        => punmanager.InvokeMethod(nameof(UpdateThrowStrengthRightAway), _steamID);

    public static void UpdateGrabRangeRightAway(this PunManager punmanager, string _steamID)
        => punmanager.InvokeMethod(nameof(UpdateGrabRangeRightAway), _steamID);

    public static void ConvertToHashtable(this PunManager punmanager, Dictionary<string, int> dictionary)
        => punmanager.InvokeMethod(nameof(ConvertToHashtable), dictionary);

    public static PhotonView photonView_Get(this PunManager punmanager)
        => punmanager.GetField<PhotonView>("photonView");
    public static void photonView_Set(this PunManager punmanager, PhotonView value)
        => punmanager.SetField("photonView", value);

    public static StatsManager statsManager_Get(this PunManager punmanager)
        => punmanager.GetField<StatsManager>("statsManager");
    public static void statsManager_Set(this PunManager punmanager, StatsManager value)
        => punmanager.SetField("statsManager", value);

    public static ShopManager shopManager_Get(this PunManager punmanager)
        => punmanager.GetField<ShopManager>("shopManager");
    public static void shopManager_Set(this PunManager punmanager, ShopManager value)
        => punmanager.SetField("shopManager", value);

    public static ItemManager itemManager_Get(this PunManager punmanager)
        => punmanager.GetField<ItemManager>("itemManager");
    public static void itemManager_Set(this PunManager punmanager, ItemManager value)
        => punmanager.SetField("itemManager", value);

    public static List<Hashtable> syncData_Get(this PunManager punmanager)
        => punmanager.GetField<List<Hashtable>>("syncData");
    public static void syncData_Set(this PunManager punmanager, List<Hashtable> value)
        => punmanager.SetField("syncData", value);

    public static int totalHaul_Get(this PunManager punmanager)
        => punmanager.GetField<int>("totalHaul");
    public static void totalHaul_Set(this PunManager punmanager, int value)
        => punmanager.SetField("totalHaul", value);

}
