using UnityEngine;

public class EntityReference : MonoBehaviour
{
    // TODO: Change to Entity Class down the line
    [SerializeField] private GameObject entity;

    public GameObject Entity => entity;
}
