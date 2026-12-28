using UnityEngine;
// to use the IEnumerator type we need to import the System.Collections 
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    WaveConfigSO currentWave;
    [SerializeField] WaveConfigSO[] waveConfigs;
    [SerializeField] float timeBetweenWaves=1f; 

    [SerializeField] bool isLooping;

    void Start()
    {
        //coroutine methods are called with StartCoroutine 
        StartCoroutine(SpawnEnemies());
    }

    public WaveConfigSO GetCurrentWave()
    {
        return currentWave;
    }

    //it is a COROUTINE , with the IEnumerator return type
    IEnumerator SpawnEnemies()
    {
        do
        {
            foreach(WaveConfigSO wave in waveConfigs)
         {
            currentWave=wave;
            for(int i = 0; i < currentWave.GetEnemyCount(); i++)
            {
                Instantiate(currentWave.GetEnemyPrefab(i),
                        currentWave.GetStartWayPoint().position,
                        Quaternion.identity,
                        transform);
                yield return new WaitForSeconds(currentWave.GetRandomEnemySpawnTime());
            }

            yield return new WaitForSeconds(timeBetweenWaves);
         }
         
            
        }while(isLooping);

    }

    //foreach loop 
    //do-while loop
    //for spawn using Instantiate 
    //Quaternion.identity means do nothing for the rotation
    //game object,position,rotation, parent of the object type transform
    //with yield return we can wait for a certain amount of time before executing the next line of code


 
}
