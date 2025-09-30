using UnityEngine;

public class DetectorController : MonoBehaviour
{
    public event System.Action<GameObject> OnPlayerDetected;

    // NOTE: Don't like using Stay here
    void OnTriggerStay2D(Collider2D collider)
    {
        // TODO: Add reference to entity and player classes later
        EntityReference entityRef = collider.GetComponent<EntityReference>();
        if (entityRef != null && entityRef.Entity.CompareTag("Player"))
        {
            OnPlayerDetected?.Invoke(entityRef.Entity);
        }
    }
}
