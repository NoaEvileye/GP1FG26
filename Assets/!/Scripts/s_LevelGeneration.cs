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

    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        generateLevel(0);
        generateLevel(levelYDistance);
        generateLevel(levelYDistance * 2);
    }

    public void generateLevel(int levelY)
    {

            int prefabListLength = levelPrefabs.Length - 1;

            int selectedPrefab = UnityEngine.Random.Range(0, prefabListLength);

            Debug.Log(selectedPrefab);

            Vector3 newPrefabSpawnLocation = new Vector3(0, levelY + levelYDistance, 0);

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

}
