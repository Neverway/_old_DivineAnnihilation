//======== Neverway 2023 Project Script | Written by Arthur Aka Liz ===========
// 
// Type: Utility
// Purpose: Manages game save data.
// Applied to: The persistent system manager
//
//=============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class System_SaveManager : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public SaveGameData defaultData;
    public SaveGameData currentGameData;
    
    
    //=-----------------=
    // Private Variables
    //=-----------------=
    private string saveFilePath;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=

    
    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        saveFilePath = Application.persistentDataPath + "/savedGameData.json";
    }

    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private T Clone<T>(T source)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));

        var json = JsonUtility.ToJson(source);
        return JsonUtility.FromJson<T>(json);
    }
    
    /***********************************************/
    /****** Saving/Loading - Get current data ******/
    /***********************************************/
    private SceneLevelData GetCurrentSceneData()
    {
        if (currentGameData.sceneLevelData == null) return null;
        foreach (var scene in currentGameData.sceneLevelData)
        {
            if (scene.sceneID == currentGameData.lastScene) return scene;
        }
        return null;
    }

    private SceneFlagData GetDataFlagInSceneData(SceneLevelData sceneData, int targetID)
    {
        if (sceneData == null || sceneData.flagData == null)
        {
            return null;
        }

        foreach (var savedFlag in sceneData.flagData)
        {
            if (savedFlag.uniqueID == targetID)
            {
                return savedFlag;
            }
        }

        return null;
    }
    
    /*******************************************/
    /****** Saving - Writing data to file ******/
    /*******************************************/
    private void WriteCurrentSceneData()
    {
        Debug.Log("Writing current scene data...");
        
        // Find the existing scene data or create a new one
        SceneLevelData existingSceneData = GetCurrentSceneData();
        if (existingSceneData == null)
        {
            Debug.Log("No scene data was found for the current scene, creating new scene data...");
            existingSceneData = new SceneLevelData();
            existingSceneData.sceneID = currentGameData.lastScene;
            currentGameData.sceneLevelData.Add(existingSceneData);
        }

        // Update the existing scene data
        WriteFlagData(existingSceneData);
    }

    private void WriteFlagData(SceneLevelData sceneData)
    {
        if (sceneData.flagData == null)
        {
            Debug.Log("No flag data was found for the current scene, creating new flag data...");
            sceneData.flagData = new List<SceneFlagData>();
        }

        foreach (var dataFlagTrigger in FindObjectsOfType<Trigger_DataFlag>())
        {
            // If the flag is already in the scene data, overwrite the value
            SceneFlagData flagData = GetDataFlagInSceneData(sceneData, dataFlagTrigger.uniqueID);
            if (flagData != null)
            {
                flagData.purpose = dataFlagTrigger.purpose;
                flagData.intDataFlag = dataFlagTrigger.intDataFlag;
            }
            // Else write the data and add it to the scene data
            else
            {
                var newFlag = new SceneFlagData();
                newFlag.uniqueID = dataFlagTrigger.uniqueID;
                newFlag.purpose = dataFlagTrigger.purpose;
                newFlag.intDataFlag = dataFlagTrigger.intDataFlag;
                sceneData.flagData.Add(newFlag);
            }
        }
    }

    /********************************************/
    /****** Loading - Apply data from File ******/
    /********************************************/
    private SaveGameData LoadGameData()
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            SaveGameData loadedData = JsonUtility.FromJson<SaveGameData>(json);
            Debug.Log("Game data loaded!");
            return loadedData;
        }
        else
        {
            Debug.LogWarning("No saved game data found.");
            return null;
        }
    }
    
    private void ApplyCurrentGameData()
    {
        GetComponent<System_SceneLoader>().LoadScene(currentGameData.lastScene);
        OnSceneFinishedLoaded();
    }
    
    private void OnEnable()    { System_SceneLoader.SceneLoaded += OnSceneFinishedLoaded; }
    private void OnDisable() { System_SceneLoader.SceneLoaded -= OnSceneFinishedLoaded; }
    
    private void OnSceneFinishedLoaded() 
    {
        LoadFlagData();
    }

    private void LoadFlagData()
    {
        Debug.Log("Loading flag data...");
        SceneLevelData sceneData = GetCurrentSceneData();

        if (sceneData == null)
        {
            Debug.Log("Scene data not present, skipping...");
            return;
        }

        foreach (var dataFlagTrigger in FindObjectsOfType<Trigger_DataFlag>())
        {
            SceneFlagData flagData = GetDataFlagInSceneData(sceneData, dataFlagTrigger.uniqueID);

            if (flagData != null)
            {
                dataFlagTrigger.purpose = flagData.purpose;
                dataFlagTrigger.intDataFlag = flagData.intDataFlag;
                dataFlagTrigger.ExecuteFlagEvent();
                Debug.Log($"Loaded and executed flag {dataFlagTrigger.uniqueID}");
            }
            else
            {
                Debug.LogWarning($"Unable to locate flag {dataFlagTrigger.uniqueID} " +
                                 $"in the save file's scene data! " +
                                 $"If this data flag was created during testing, you can ignore this warning.");
            }
        }
    }

    //=-----------------=
    // External Functions
    //=-----------------=
    public void CheckForSaveFile()
    {
        if (File.Exists(saveFilePath))
        {
            // Load the existing save data
            currentGameData = LoadGameData();
            ApplyCurrentGameData();
        }
        else
        {
            // Create a new save data with default values
            currentGameData = Clone(defaultData);
            SaveGameData(false);
            ApplyCurrentGameData();
        }
    }

    public void SaveGameData(bool writingData=true)
    {
        // Check to make sure we don't try to write scene data when creating the new file on the title screen
        if (writingData) WriteCurrentSceneData();
        
        // Serialize the game data to JSON
        string json = JsonUtility.ToJson(currentGameData);

        // Write the JSON data to the file
        File.WriteAllText(saveFilePath, json);

        Debug.Log($"Game data saved to file {saveFilePath}");
    }
}


