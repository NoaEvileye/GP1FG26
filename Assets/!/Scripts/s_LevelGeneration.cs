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

    [SerializeField] private int difficultyScale;

    [SerializeField] private int difficultyRate;

    private int difficultyLimit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        generateLevel(-levelYDistance * 2);
        generateLevel(-levelYDistance);
        generateLevel(0);

    }

    public void generateLevel(int levelY)
    {

        if (levelSpawnWindow >= 1)
        {
            difficultyLimit = (levelPrefabs.Length) / levelSpawnWindow;
        }
        else
        {
            difficultyLimit = (levelPrefabs.Length-1);
        }               
            
        int selectedPrefab = UnityEngine.Random.Range(difficultyScale, difficultyLimit + difficultyScale);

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
        
        if (currentScore - difficultyScale*difficultyRate >= difficultyRate)
           difficultyScale += 1;

    }

}