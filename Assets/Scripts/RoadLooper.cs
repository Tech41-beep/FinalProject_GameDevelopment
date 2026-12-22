using UnityEngine;

public class RoadLooper : MonoBehaviour
{
    public Transform player;
    public Transform[] segments;   

    private Renderer[] roads;
    private float length;
    private int rear;

    private void Start()
    {
        roads = new Renderer[segments.Length];
        for (int i = 0; i < segments.Length; i++)
            roads[i] = segments[i].Find("Road").GetComponent<Renderer>();

        length = roads[0].bounds.size.z;

        for (int i = 1; i < segments.Length; i++)
            segments[i].position = segments[0].position + Vector3.forward * length * i;

        Debug.Log("RoadLooper running. Road length: " + length);
    }

    private void Update()
    {
        if (player.position.z < roads[rear].bounds.max.z + 20f) return;

        segments[rear].position += Vector3.forward * length * segments.Length;
        rear = (rear + 1) % segments.Length;
    }
}