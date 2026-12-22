using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] public Renderer road;
    [SerializeField] private float[] laneX = { 1.83f, 5.44f, 9.01f };
    public float[] LaneX => laneX;
    public int Lane => lane;

    // Lane the player may not move into (-1 = none). Set while a lane is blocked by an obstacle.
    public int BlockedLane { get; set; } = -1;

    public float normalSpeed = 3.5f;
    public float fastSpeed = 6f;
    public float slowSpeed = 1.5f;

    private float slowAnimSpeed = 0.6f;
    private float laneChangeSpeed = 8f;
    private float normalAnimSpeed = 1f;
    private float fastAnimaSpeed = 1.3f;
    private Animator animator;
    private int lane = 1; 
    private float centerX;
    private bool isRunning;
    

    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        Vector3 start = transform.position;
        start.x = laneX[lane];
        transform.position = start;

        // Make the main camera follow the player.
        Camera cam = Camera.main;
        if (cam != null)
        {
            var follow = cam.GetComponent<CameraFollow>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
            if (follow.target == null) follow.target = transform;
        }
    }


    void Update()
    {
       if (!isRunning)
        {
            return;
        }

        // Left / Right: A, D or the arrow keys change lane.
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) MoveLeft();
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) MoveRight();

        // Up: W or Up arrow runs faster. Down: S or Down arrow runs slower.
        bool fast = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool slow = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);

        float speed = normalSpeed;
        float animSpeed = normalAnimSpeed;
        if (fast && !slow)
        {
            speed = fastSpeed;
            animSpeed = fastAnimaSpeed;
        }
        else if (slow && !fast)
        {
            speed = slowSpeed;
            animSpeed = slowAnimSpeed;
        }
        if (animator != null) animator.speed = animSpeed;

        Vector3 position = transform.position;
        position.x = Mathf.MoveTowards(position.x, laneX[lane], laneChangeSpeed * Time.deltaTime);

        position.z += speed * Time.deltaTime;
        transform.position = position;
    }

    public void MoveLeft()
    {
        if (isRunning && lane > 0 && lane - 1 != BlockedLane) lane--;
    }

    public void MoveRight()
    {
        if (isRunning && lane < 2 && lane + 1 != BlockedLane) lane++;
    }
    public void StartRun()
    {
        isRunning = true;
        animator.SetTrigger("StartRun");
    }

    public void Win()
    {
        isRunning = false;
        animator.speed = 1f;
        animator.SetTrigger("Win");
    }

    public void Lose()
    {
        isRunning = false;
        animator.speed = 1f;
        animator.SetTrigger("Lose");
    }
}
