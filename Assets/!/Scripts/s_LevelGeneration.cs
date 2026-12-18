using NUnit.Framework;
using System;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class s_LevelGeneration : MonoBehaviour
{

    [SerializeField] private int levelYDistance;

    [SerializeField] private GameObject[] levelPrefabs;

    [SerializeField] private List<GameObject> loadedPrefabs = new();

    [SerializeField] private int levelSpawnWindow;
    [SerializeField] private int difficultyRate;
    [SerializeField] private int difficultyFloor;
    [SerializeField] private int difficultyCeiling;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        generateLevel(-levelYDistance * 2);
        generateLevel(-levelYDistance);
        generateLevel(0);

        if (levelSpawnWindow >= 1)
        {
            difficultyCeiling = levelSpawnWindow;
        }
        else
        {
            difficultyCeiling = (levelPrefabs.Length - 1);
        }


    }

    public void generateLevel(int levelY)
    {

            
            
        int selectedPrefab = UnityEngine.Random.Range(difficultyFloor, difficultyCeiling);

        Vector3 newPrefabSpawnLocation = new Vector3(0, levelY + levelYDistance * 3, 0);

        var newlySpawned = Instantiate(levelPrefabs[selectedPrefab], newPrefabSpawnLocation, new quaternion(0, 0, 0, 0));

        var addToList = newlySpawned;

        loadedPrefabs.Add(addToList);

    }

    public void despawnLevel()
    {
        var prefabToDelete = loadedPrefabs[0];

        loadedPrefabs.Remove(prefabToDelete);

        Destroy(prefabToDelete);

    }
    
    public void increaseDifficulty(int currentScore)
    {
        if (difficultyRate <= 0)
            difficultyRate = 1000;
        
        if (currentScore - difficultyFloor*difficultyRate >= difficultyRate && difficultyCeiling < levelPrefabs.Length)
        {
            difficultyCeiling += 1;
            difficultyRate = difficultyRate * ((difficultyFloor + difficultyCeiling) / levelSpawnWindow);

        }
        else if (currentScore - difficultyFloor * difficultyRate >= difficultyRate && difficultyFloor < levelPrefabs.Length - levelSpawnWindow)
        {
            difficultyFloor += 1;
        }


    }

}