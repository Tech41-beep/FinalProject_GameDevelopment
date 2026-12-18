using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private float startDelay = 3f;

    public Renderer road;
    public float normalSpeed = 6f;
    public float fastSpeed = 10f;

    private float laneDistance = 2f;
    private float laneChangeSpeed = 10f;
    private float normalAnimSpeed = 1f;
    private float fastAnimaSpeed = 1.4f;
    private Animator animator;
    private int lane = 1; 
    private float centerX;
    private bool isRunning;
    private bool isGameOver;
    private bool gameStarted;

    void Start()
    {
        animator = GetComponent<Animator>();
        centerX = transform.position.x;

    }

    void Update()
    {
       if (!isRunning)
        {
            gameStarted = true;
            player.StartRun();
        }

        if (Input.GetKeyDown(KeyCode.A) && lane > 0) lane--;
        if (Input.GetKeyDown(KeyCode.D) && lane < 2) lane++;

        bool fast = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        float speed = fast ? fastSpeed : normalSpeed;
        animator.speed = fast ? fastAnimaSpeed : normalAnimSpeed;

        Vector3 position = transform.position;
        float targetX = centerX + (lane - 1) * laneDistance;

        position.x = Mathf.MoveTowards(position.x, targetX, laneChangeSpeed * Time.deltaTime);
        position.z = speed * Time.deltaTime;
        transform.position = position;
    }

    public void StartRun()
    {
        isRunning = true;
        animator.SetTrigger("StartRun");
    }

    public void Win()
    {
        isRunning = false;
        isGameOver = true;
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
