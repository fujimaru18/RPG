using System.IO;
using UnityEngine;
using System.Collections.Generic;
public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance;

    [Header("References")]
    [SerializeField] private StatsManager statsManager;
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private QuestManager questManager;
    [SerializeField] private SkillTreeManager skillTreeManager;

    [SerializeField] private SkillSlot[] allSkillSlots; // kéo tất cả SkillSlot vào đây
    // ScriptableObject references để map tên → object
    [SerializeField] private ItemSO[] allItems;
    [SerializeField] private QuestSO[] allQuests;

    private string SavePath => @"C:\Users\LENOVO\Downloads\RPG\Save\save.json";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ─── SAVE ───────────────────────────────────────────

    public void Save()
    {
        SaveData data = new SaveData();

        SaveStats(data);
        SaveInventory(data);
        SaveSkills(data);
        SaveQuests(data);

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log($"[SaveLoadManager] Đã lưu game tại: {SavePath}");
    }

    private void SaveStats(SaveData data)
    {
        data.maxHealth = statsManager.maxHealth;
        data.currentHealth = statsManager.currentHealth;
        data.speed = statsManager.speed;
        data.damage = statsManager.damage;
    }

    private void SaveInventory(SaveData data)
    {
        data.gold = inventoryManager.gold;
        foreach (var slot in inventoryManager.itemSlots)
        {
            data.inventorySlots.Add(new InventorySaveSlot
            {
                itemName = slot.itemSO != null ? slot.itemSO.name : "",
                quantity = slot.quantity
            });
        }
    }

    private void SaveSkills(SaveData data)
    {
        data.availablePoints = skillTreeManager.availablePoints;

        for (int i = 0; i < allSkillSlots.Length; i++)
        {
            var slot = allSkillSlots[i];
            if (slot.skillSO == null) continue;

            data.skills.Add(new SkillSaveData
            {
                index = i,
                currentLevel = slot.currentLevel,
                isUnlocked = slot.isUnlocked
            });
        }
    }

    private void SaveQuests(SaveData data)
    {
        // Completed quests
        foreach (var quest in questManager.GetCompletedQuests())
            data.completedQuests.Add(quest.name);

        // Active quests
        foreach (var quest in questManager.GetActiveQuests())
            data.activeQuests.Add(new ActiveQuestSaveData { questName = quest.name });
    }

    // ─── LOAD ───────────────────────────────────────────

    public void Load()
    {
        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("[SaveLoadManager] Không tìm thấy file save!");
            return;
        }

        string json = File.ReadAllText(SavePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        LoadStats(data);
        LoadInventory(data);
        LoadQuests(data);
        LoadSkills(data);

        Debug.Log("[SaveLoadManager] Đã load game thành công!");
    }

    private void LoadStats(SaveData data)
    {
        statsManager.maxHealth = data.maxHealth;
        statsManager.currentHealth = data.currentHealth;
        statsManager.speed = data.speed;
        statsManager.damage = data.damage;
        statsManager.UpdateHealth(0); // refresh UI
    }

    private void LoadInventory(SaveData data)
    {
        // Clear inventory trước
        foreach (var slot in inventoryManager.itemSlots)
        {
            slot.itemSO = null;
            slot.quantity = 0;
            slot.UpdateUI();
        }

        inventoryManager.gold = data.gold;
        inventoryManager.goldText.text = data.gold.ToString();

        for (int i = 0; i < data.inventorySlots.Count && i < inventoryManager.itemSlots.Length; i++)
        {
            var savedSlot = data.inventorySlots[i];
            if (string.IsNullOrEmpty(savedSlot.itemName)) continue;

            ItemSO item = FindItem(savedSlot.itemName);
            if (item != null)
            {
                inventoryManager.itemSlots[i].itemSO = item;
                inventoryManager.itemSlots[i].quantity = savedSlot.quantity;
                inventoryManager.itemSlots[i].UpdateUI();
            }
        }
    }

    private void LoadSkills(SaveData data)
    {
        skillTreeManager.availablePoints = data.availablePoints;
        skillTreeManager.UpdateAbilityPoints(0);

        foreach (var savedSkill in data.skills)
        {
            if (savedSkill.index < 0 || savedSkill.index >= allSkillSlots.Length) continue;

            var slot = allSkillSlots[savedSkill.index];
            if (slot == null || slot.skillSO == null) continue;

            slot.currentLevel = savedSkill.currentLevel;
            slot.isUnlocked = savedSkill.isUnlocked;
            slot.RefreshUI();
        }
    }

    private void LoadQuests(SaveData data)
    {
        // Active quests
        foreach (var savedQuest in data.activeQuests)
        {
            QuestSO quest = FindQuest(savedQuest.questName);
            if (quest != null) questManager.AcceptQuest(quest);
        }

        // Completed quests
        foreach (var questName in data.completedQuests)
        {
            QuestSO quest = FindQuest(questName);
            if (quest != null) questManager.ForceCompleteQuest(quest);
        }
    }

    // ─── HELPERS ────────────────────────────────────────

    private ItemSO FindItem(string itemName)
    {
        foreach (var item in allItems)
            if (item.name == itemName) return item;
        Debug.LogWarning($"[SaveLoadManager] Không tìm thấy item: {itemName}");
        return null;
    }

    private QuestSO FindQuest(string questName)
    {
        foreach (var quest in allQuests)
            if (quest.name == questName) return quest;
        Debug.LogWarning($"[SaveLoadManager] Không tìm thấy quest: {questName}");
        return null;
    }

}