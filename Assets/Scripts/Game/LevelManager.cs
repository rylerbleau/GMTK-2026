using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Analytics;
using System.IO.IsolatedStorage;
using System.ComponentModel;

public class LevelManager : MonoBehaviour
{


    //private GameObject[] levelPrefabs = new GameObject[3];
    private List<GameObject> spawnedLevelObstacles = new List<GameObject>();
    private List<GameObject> spawnedLevelTargets = new List<GameObject>();

    private List<LevelTarget> levelTargets = new List<LevelTarget>();


    [SerializeField] private GameObject prefab1;
    [SerializeField] private GameObject prefab2;
    [SerializeField] private GameObject prefab3;


    [SerializeField] private GameObject levelContainer;

    [SerializeField] private GameObject levelTargetPrefab;

    private int score;

    public static LevelManager instance;



    private int[,] levelLayout = new int[,]
    {
        { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,1,1,1,1,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 0,0,0,0,1,0,2,0,0,0,0,0,0,0,0,0,0,1 },
        { 0,0,0,0,1,0,0,0,0,1,1,1,0,0,0,0,0,1 },
        { 0,0,0,0,0,0,0,0,0,0,0,1,0,0,0,0,0,1 },
        { 0,0,0,2,0,0,0,0,0,0,0,1,1,1,1,0,0,1 },
        { 0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,1,1,1,1,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,1,0,0,2,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1 },
        { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1 }



    };
    [SerializeField] private float objectSpawnOffsetX;
    [SerializeField] private float objectSpawnOffsetY;

    [SerializeField] private Transform playerSpawn;



    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    private void Start()
    {
        GameManager.instance.onPrepareForBuildMode += SpawnLevel;
        GameManager.instance.onBeginMainMenu += DisableAndDestroyLevel;
        

        score = 0;

    }

    private void OnDisable()
    {
        GameManager.instance.onPrepareForBuildMode -= SpawnLevel;
        GameManager.instance.onBeginMainMenu -= DisableAndDestroyLevel;

    }

    public void LevelTargetHit()
    {
        score += 10;
        Debug.Log("Target Hit, " + score + "/" + levelTargets.Count + " targets hit");
        if (score >= levelTargets.Count)
        {
            Debug.Log("Level Complete");
            GameManager.instance.LevelCompleted();
        }
    }

    private void DisableAndDestroyLevel()
    {
        levelContainer.gameObject.SetActive(false);
        for(int i = spawnedLevelObstacles.Count - 1; i>=0; i--)
        {
            Destroy(spawnedLevelObstacles[i]);
            spawnedLevelObstacles.RemoveAt(i);
        }
        for(int i = spawnedLevelTargets.Count - 1; i >= 0; i--)
        {
            Destroy(spawnedLevelTargets[i]);
            spawnedLevelTargets.RemoveAt(i);
        }
    }

    public void SpawnLevel()
    {

        int numOfRows = levelLayout.GetLength(0);
        int numOfCols = levelLayout.GetLength(1);   
        for(int i = 0; i < numOfRows; i++) // num of rows
        {
            for(int j = 0; j < numOfCols; j++)
            {
                int levelIndex = levelLayout[i,j];
                if (levelIndex > 3 || levelIndex <0)
                {
                    continue;   
                }


                GameObject g;
                switch (levelIndex)
                {
                    case 0:
                        continue;
                        
                    case 1:
                        g = Instantiate(prefab1);
                        spawnedLevelObstacles.Add(g);

                        break;
                    case 2:
                        g = Instantiate(levelTargetPrefab);
                        spawnedLevelTargets.Add(g);
                        break;

                    default:
                        continue;
                }
                
                g.transform.position = transform.position + new Vector3(objectSpawnOffsetX * i, objectSpawnOffsetY * j, 0);
                g.transform.SetParent(levelContainer.transform, false);
            }
        }

        for (int i = 0; i < spawnedLevelTargets.Count; i++)
        {
            LevelTarget lt = spawnedLevelTargets[i].GetComponent<LevelTarget>();
            levelTargets.Add(lt);


        }
        levelContainer.SetActive(true);
    }


   
    
}
