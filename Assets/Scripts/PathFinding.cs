using UnityEngine;

public class PathFinding : MonoBehaviour
{
    EnemySpawner enemySpawner;
    [SerializeField] WaveConfigSO waveConfig;
    Transform[] waypoints;
    int wayIndex=0;
    void Start()
    {
        enemySpawner=FindFirstObjectByType<EnemySpawner>();
        waypoints=waveConfig.GetWayPoints();
        transform.position=waveConfig.GetStartWayPoint().position;
        waveConfig=enemySpawner.GetCurrentWave();
    }


    void Update()
    {
        //moving the enemy from point to point
        FollowPath();
    }
    void FollowPath()
    {
        // .Length for the length of an array
        if (wayIndex < waypoints.Length)
        {
            Vector3 targetPosition=waypoints[wayIndex].position;
            float moveDelta=waveConfig.GetEnemyMoveSpeed()*Time.deltaTime;
            //moving a vector towards another vector
            //current vector,target vector,how much to move
            transform.position=Vector2.MoveTowards(transform.position,targetPosition,moveDelta);

            if (transform.position == targetPosition)
            {
                //when reaching the position increasing index
                wayIndex++;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    

}
