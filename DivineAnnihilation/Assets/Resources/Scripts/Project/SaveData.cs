//======== Neverway 2023 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: 
// Purpose: 
// Applied to: 
//
//=============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.Build.Reporting;
using UnityEngine;

[Serializable]
public class SaveGameData
{
    public string lastScene;
    public List<SceneLevelData> sceneLevelData;
}

[Serializable]
public class SceneLevelData
{
    public string sceneID;
    public List<SceneFlagData> flagData;
    public List<SceneEntityData> entityData;
}

[Serializable]
public class SceneFlagData
{
    public int uniqueID;
    public string purpose;
    public int intDataFlag;
}

[Serializable]
public class SceneEntityData
{
    public int uniqueID;
    public string characterName;
    public Vector2 position;
    public float currentHealth;
    public int currentGold;
    public Entity_Controller currentController;
    [Range(0,2)] public int currentAction = 1;
    public List<Item> items = new List<Item>(10);
    public List<Item> equippedItems = new List<Item>(4);
}