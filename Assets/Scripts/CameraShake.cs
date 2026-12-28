using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    
    [SerializeField] float shakeDuration=0.5f;

    [SerializeField] float shakeMagnitude=0.5f;
    //putting the camera at its original position after the shake with random positions
    Vector3 initialPos;
    void Start()
    {
        initialPos=transform.position;


    }

    public void Shake()
    {
        StartCoroutine(ShakeCamera());
    }

    IEnumerator ShakeCamera()
    {
        float timeElapsed=0;
        while (timeElapsed < shakeDuration)
        {
         //finding a random in a unit circle r 1
         //casting the var vector2-> vector3
         transform.position=initialPos+(Vector3)Random.insideUnitCircle*shakeMagnitude;
         timeElapsed+=Time.deltaTime;
         // wait for end of frame to move camera every frame
         yield return new WaitForEndOfFrame();
        }
        //resetting after the shake
        transform.position=initialPos;


    }

}
