using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] bool isPlayer;
    [SerializeField] int score=50;
    [SerializeField] int health=50;
    [SerializeField] ParticleSystem hitParticles;

    [SerializeField] bool applyShake;

    AudioManager audioManager;
    LevelManager levelManager;

    CameraShake cameraShake;

    ScoreKeeper scoreKeeper;

    void Start()
    {
        audioManager=FindFirstObjectByType<AudioManager>(); // from being static AudioManager.instance or AudioManager.GetInstance()
        cameraShake=Camera.main.GetComponent<CameraShake>();
        scoreKeeper=FindFirstObjectByType<ScoreKeeper>();
        levelManager=FindFirstObjectByType<LevelManager>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        //check if we hit a damage dealer
        //reduce health
        //if the other object has a damage dealer component it will have a reference at damageDealer
        //if empty it will be null
        DamageDealer damageDealer=collision.GetComponent<DamageDealer>();
        if (damageDealer != null)
        {
            
            TakeDamage(damageDealer.GetDamage());
            PlayHitParticles();
            //enemy will be dead with hit method after the collision
            damageDealer.Hit();
            audioManager.PlayDamageSFX();

            if (applyShake)
            {
                cameraShake.Shake();
            }
        }
    }

    void TakeDamage(int damage)
    {
        health-=damage;
        if (health <= 0)
        {
            Die();
        }
    }
    void Die()
    {
            if (isPlayer)
            {
                levelManager.LoadGameOver();
            }
            if (!isPlayer)
            {
                scoreKeeper.ModifyScore(score);
            }

            Destroy(gameObject);
    }

    void PlayHitParticles()
    {
        if (hitParticles != null)
        {
            ParticleSystem particles=Instantiate(hitParticles,transform.position,Quaternion.identity);
            //startLifetime.constantMax -> the max duration
            Destroy(particles,particles.main.duration+particles.main.startLifetime.constantMax);
        }
    }
    public int GetHealth()
    {
        return health;
    }
}
