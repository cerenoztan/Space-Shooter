using System.IO;
using NUnit.Framework.Constraints;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "new WaveConfig")]
public class WaveConfigSO : ScriptableObject
{
    //list of all the enemies that we are going to spawn
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] Transform pathPrefab;
    [SerializeField] float enemySpeed=5f;
    //to spawn enemies with delay
    [SerializeField] float timeBetweenSpawns=1f;
    //to spawn enemies with delay variation
    [SerializeField] float enemySpawmVariation=0f;
    [SerializeField] float minimumSpawnTime=0.2f;

    public int GetEnemyCount()
    {
        return enemyPrefabs.Length;
    }

    //returning the given enemy prefab at the index
    public GameObject GetEnemyPrefab(int index)
    {
        return enemyPrefabs[index];
    }


    public Transform GetStartWayPoint()
    {
        //getting the first child
        return pathPrefab.GetChild(0);
    }

    public float GetEnemyMoveSpeed()
    {
        return enemySpeed;
    }

    public Transform[] GetWayPoints()
    {
        //pathPrefab is important
        //Transform array
        Transform[] waypoints=new Transform[pathPrefab.childCount];
        for(int i = 0; i < pathPrefab.childCount; i++)
        {
            waypoints[i]=pathPrefab.GetChild(i);
        }
        return waypoints;
    }

    public float GetRandomEnemySpawnTime()
    {
        float spawnTime=Random.Range(timeBetweenSpawns-enemySpawmVariation,timeBetweenSpawns+enemySpawmVariation);
        //max possible number is float.MaxValue
        spawnTime=Mathf.Clamp(spawnTime,minimumSpawnTime,float.MaxValue);
        return spawnTime;
    }


    
}
