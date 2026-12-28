using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    //we can move the background to both axis so it is a vector2
   [SerializeField] Vector2 moveSpeed;

   Vector2 offset;
   //reference to material
   Material material;

   void Start()
    {
        //material is inside sprite renderer
        material=GetComponent<SpriteRenderer>().material;
    }

    void Update()
    {
        offset=moveSpeed*Time.deltaTime;
        material.mainTextureOffset+=offset;
    }
}
