using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    // Stats
    public int maxHealth;
    public int currentHealth;
    public float speed;
    public int damage;

    // Inventory
    public int gold;
    public List<InventorySaveSlot> inventorySlots = new();

    // Skills
    public int availablePoints;
    public List<SkillSaveData> skills = new();

    // Quests
    public List<string> completedQuests = new();
    public List<ActiveQuestSaveData> activeQuests = new();
}

[Serializable]
public class InventorySaveSlot
{
    public string itemName;
    public int quantity;
}

[Serializable]
public class SkillSaveData
{
    public int index;
    public int currentLevel;
    public bool isUnlocked;
}

[Serializable]
public class ActiveQuestSaveData
{
    public string questName;
}