using System.Collections;
using UnityEngine;
//for player and enemies
public class Shooter : MonoBehaviour
{
    //header for unity inspector
    [Header("Base Variables")]
    //we will use the prefab to create new projectiles
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float projectileSpeed=10f;
    //the missed projectiles will need a life time 
    [SerializeField] float projectileLifetime=5f;


    [Header("AI Variables")]
    //time waiting between shooting projectiles
    [SerializeField] float baseFireRate=0.2f;
    [SerializeField] float minFireRate=0.2f;

    [SerializeField] float fireRateVariance=0f;

    [SerializeField] bool useAI;

    AudioManager audioManager;

    Coroutine fireCoroutine;

    //it won't show at unity inspector
    [HideInInspector] public bool isFiring;

    void Start()
    {
        audioManager=FindFirstObjectByType<AudioManager>();
        if (useAI)
        {
            isFiring=true;
        }
    }

    void Update()
    {
        Fire();
    }

    void Fire()
    {   //firecoroutine starts at null 
        //using coroutine to wait between firing projectiles
        if (isFiring && fireCoroutine==null)
        {
            //Repeatedly fire projectiles
            fireCoroutine=StartCoroutine(FireContinuously());
        }
        else if(!isFiring && fireCoroutine!=null)
        {
            //stop firing 
            //StopAllCoroutines() stops every coroutine at the script
            //we need to pass the coroutine as a variable
            StopCoroutine(fireCoroutine);
            fireCoroutine=null;
        }
    }


    IEnumerator FireContinuously()
    {
        //loops forever
        //each loop instantiate a new projectile
        //destroy after the projectile lifetime
        while (true)
        {
            //Instantiate method returns the object that is just created within the method
            GameObject projectile=Instantiate(projectilePrefab,transform.position,Quaternion.identity);

            //projectiles will have the same rotation as the player ship
            projectile.transform.rotation=transform.rotation;

            //using the rigid body for the projectile movement
            Rigidbody2D projectileRB=projectile.GetComponent<Rigidbody2D>();
            // it points to the green up arrow when ı say transform.up
            projectileRB.linearVelocity=transform.up*projectileSpeed;
            //destroying after the time 
            Destroy(projectile,projectileLifetime);

            float waitTime=Random.Range(baseFireRate-fireRateVariance,baseFireRate+fireRateVariance);
            waitTime=Mathf.Clamp(waitTime,minFireRate,float.MaxValue);

            audioManager.PlayShootingSFX();
            

            //waiting in between creating projectiles with yield return which is the coroutine part
            yield return new WaitForSeconds(waitTime);

    
        }
        
    }


}
