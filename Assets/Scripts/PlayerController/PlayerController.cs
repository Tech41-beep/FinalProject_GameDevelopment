using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] public Renderer road;
    [SerializeField] private float[] laneX = { 1.83f, 5.44f, 9.01f };
   
    public float normalSpeed = 3.5f;
    public float fastSpeed = 6f;

   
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
    }


    void Update()
    {
       if (!isRunning)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.A) && lane > 0) MoveLeft();
        if (Input.GetKeyDown(KeyCode.D) && lane < 2) MoveRight();

        bool fast = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        float speed = fast ? fastSpeed : normalSpeed;
        animator.speed = fast ? fastAnimaSpeed : normalAnimSpeed;

        Vector3 position = transform.position;
        position.x = Mathf.MoveTowards(position.x, laneX[lane], laneChangeSpeed * Time.deltaTime);

        position.z += speed * Time.deltaTime;
        transform.position = position;
    }

    public void MoveLeft()
    {
        if (isRunning && lane > 0) lane--;
    }

    public void MoveRight()
    {
        if (isRunning && lane < 2) lane++;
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
