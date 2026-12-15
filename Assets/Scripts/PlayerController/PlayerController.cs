using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public float laneSpeed = 15f;
    public float gravity = -20f;

    public Renderer road;

    public float middleLaneX = 0f;
    public float landDistance = 3.33f;
    CharacterController controller;
    int currentLane = 1;
    float yVelocity;


    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (road != null)
        {
            middleLaneX = road.bounds.center.x;
            landDistance = road.bounds.size.x / 3f;
        }

        controller.enabled = false;
        Vector3 p = transform.position;
        transform.position = p;
        controller.enabled = true;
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
        float targetX = middleLaneX + (currentLane - 1) * landDistance;

        // use to move between lane
        float newX = Mathf.MoveTowards(transform.position.x, targetX, laneSpeed * Time.deltaTime);
        float xMove = newX - transform.position.x;

        float xMovement = newX - transform.position.x;
        
        //Move forward
        controller.Move(new Vector3(xMove, yVelocity * Time.deltaTime, forwardSpeed * Time.deltaTime));
    }

    
}