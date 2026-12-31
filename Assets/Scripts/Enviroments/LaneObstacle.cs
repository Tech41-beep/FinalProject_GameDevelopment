using UnityEngine;

public class LaneObstacle : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        GateQuestionManager.Instance.HitObstacle();
    }
}