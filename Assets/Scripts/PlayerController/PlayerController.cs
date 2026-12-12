using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public float laneSpeed = 5f;
    public float middleLaneX = -3.188f;   // road center
    public float landDistance = 3.33f;
    public float gravity = -20f;

    private CharacterController controller;
    private int currentLane = 1;

  

    void Start()
    {
        controller = GetComponent<CharacterController>();

    }

    void Update()
    {
        //press A player move to left
        if(Input.GetKeyDown(KeyCode.A) && currentLane > 0)
        {
            currentLane--;
        }

        //press D player move to right
        if(Input.GetKeyDown(KeyCode.D) && currentLane < 2)
        {
            currentLane++;
        }

        //Calculate the position
        float target = middleLaneX + (currentLane - 1) * landDistance;

        // use to move between lane
        float newX = Mathf.MoveTowards (
            transform.position.x,
            target,
            laneSpeed * Time.deltaTime
        );

        float xMovement = newX - transform.position.x;
        
        //Move forward
        Vector3 movement = new Vector3(
            xMovement,
            0,
            forwardSpeed * Time.deltaTime
        );

        controller.Move(movement);
    }
}