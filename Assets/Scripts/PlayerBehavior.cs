using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    private InputAction upButton;
    private InputAction downButton;
    private InputAction leftButton;
    private InputAction rightButton;

    public float playerSpeed;


    private AudioSource myCDPlayer;
    
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        upButton = InputSystem.actions.FindAction("Up");
        downButton = InputSystem.actions.FindAction("Down");
        leftButton = InputSystem.actions.FindAction("Left");
        rightButton = InputSystem.actions.FindAction("Right");

        myCDPlayer = GetComponent<AudioSource>();

    }

    // Update is called once per frame
    void Update()
    {

        // vector means x,y,z 
        //so this is saying transform the x,y,z of player position
        Vector3 playerPosition = transform.position;
        if (upButton.IsPressed())
        {
            playerPosition.y += playerSpeed * Time.deltaTime; //this is just y+2!! 
            Debug.Log("Go up.");
        }

        if (downButton.IsPressed())
        {
            playerPosition.y -= playerSpeed * Time.deltaTime; //this is just y-2!! 
            Debug.Log("Go down.");
        }

        if (leftButton.IsPressed())
        {
            playerPosition.x += playerSpeed * Time.deltaTime;
            Debug.Log("Go left.");
        }

        if (rightButton.IsPressed())
        {
            playerPosition.x -= playerSpeed * Time.deltaTime;
        }
        //collidewithscreenedge


        transform.position = playerPosition;

        //BOUNDARIES RESET!
        Vector3 currentPosition = transform.position;
        if (currentPosition.y >= 6f)
        {
            currentPosition.y = 0f;
        }

        transform.position = currentPosition;
        if (currentPosition.y <= -6f)
        {
            currentPosition.y = 0f;
        }

        transform.position = currentPosition;

        if (currentPosition.x <= -11f)
        {
            currentPosition.x = 0f;
        }

        transform.position = currentPosition;

        if (currentPosition.x >= 11f)
        {
            currentPosition.x = 0f;
        }

        transform.position = currentPosition;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        myCDPlayer.Play();
        Debug.Log("touched somehting");
        if (other.gameObject.CompareTag("Hazard"))
        {
            Debug.Log("Hazard");
            transform.position = new Vector3(0f, 0f, transform.position.z);
        }

    }

}

