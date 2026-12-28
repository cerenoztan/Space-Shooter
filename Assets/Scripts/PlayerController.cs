using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed=10f;
    // to avoid half of the player being out of screen 
    [SerializeField] float leftPadding;
    [SerializeField] float rightPadding;

    [SerializeField] float upPadding;
    [SerializeField] float downPadding;

    //we need a Shooter reference
    Shooter playerShooter;
    InputAction fireAction;

    InputAction moveAction;
    Vector3 moveVector;

    //ViewPort Space
    Vector2 minBounds;
    Vector2 maxBounds;

    void Start()
    {
        //FindAction from finding actions at InputSystem
        moveAction=InputSystem.actions.FindAction("Move");
        InitBounds();
        playerShooter=GetComponent<Shooter>();
        fireAction=InputSystem.actions.FindAction("Fire");

    }

    void Update()
    {
        MovePlayer();
        FireShooter();
    }

    void MovePlayer()
    {
        //even though moveVector is a Vector3 it accepts vector2 and z value 0
        moveVector=moveAction.ReadValue<Vector2>();
        // to avoid making movement frame-rate dependent : to make it independent multiply the vector with moveSpeed*Time.deltaTime
        Vector3 newPos=transform.position+moveVector*moveSpeed*Time.deltaTime;
        //keeping the newPos within bounds 
        //Math.Clamp(variable,min range,max range)
        //out of boundaries clamp method set it inside boundaries again before setting the new position
        newPos.x=Math.Clamp(newPos.x,minBounds.x+leftPadding,maxBounds.x-rightPadding);
        newPos.y=Math.Clamp(newPos.y,minBounds.y+downPadding,maxBounds.y-upPadding);

        transform.position=newPos;
        
    }
    void InitBounds()
    {
        Camera mainCamera=Camera.main;
        //bottom left of the screen
        minBounds=mainCamera.ViewportToWorldPoint(new Vector2(0,0));
        //upper right of screen
        maxBounds=mainCamera.ViewportToWorldPoint(new Vector2(1,1));
    }

    void FireShooter()
    {
        //move action gives vector 2 
        //fire action gives bool
        playerShooter.isFiring=fireAction.IsPressed();
    }

}
