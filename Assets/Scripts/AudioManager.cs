using UnityEngine;
//awake method is the first method called always
public class AudioManager : MonoBehaviour
{

    [Header("shooting sfx")]
    [SerializeField] AudioClip shootingClip;
    // range makes the value between two values written
    [SerializeField] [Range(0,1)] float shootingVolume;

    [Header("damage sfx")]
    [SerializeField] AudioClip damageClip;
    [SerializeField] [Range(0,1)] float damageVolume;
    void Awake()
    {
        ManageSingleton();
    }
    
    public void PlayShootingSFX()
    {
            PlayAudioClip(shootingClip,shootingVolume);
    }

     public void PlayDamageSFX()
    {
            PlayAudioClip(damageClip,damageVolume);
    }

    //generic method
    public void PlayAudioClip(AudioClip clip,float volume)
    {
        if (clip != null)
        {
            //playing the sound without creating audio source
            //audio clip, where to play, volume of the clip
            AudioSource.PlayClipAtPoint(clip,Camera.main.transform.position,volume);

        }
    }

    static AudioManager instance; //static variables shared among all objects  
    //with public and static can access from anywhere

    static public AudioManager GetInstance()
    {
        //to avoid all scripts changing the instance safety 
        //being public is not desireable for big projects
        return instance;
    }

    void ManageSingleton()
    {
        
       // int instanceCount=FindObjectsByType<AudioManager>(FindObjectsSortMode.None).Length;

        if (instance!=null)
        {
            //disabling just in case 
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            //the first AudioManager we see will be instance and all others will be destroyed 
            instance=this; 
            DontDestroyOnLoad(gameObject);
        }

    }




}
