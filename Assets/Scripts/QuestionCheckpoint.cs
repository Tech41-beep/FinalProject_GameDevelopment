using UnityEngine;

[RequireComponent(typeof(Collider))]
public class QuestionCheckpoint : MonoBehaviour
{
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool triggerOnlyOnce = true;

    private bool hasTriggered;

    private void Reset()
    {
        Collider checkpointCollider = GetComponent<Collider>();
        checkpointCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && triggerOnlyOnce)
            return;

        if (!other.CompareTag(playerTag))
            return;

        if (questionManager == null)
        {
            Debug.LogError(
                "QuestionCheckpoint: Assign a QuestionManager in the Inspector.",
                this);
            return;
        }

        hasTriggered = true;
        questionManager.ShowNextQuestion();
    }
}
