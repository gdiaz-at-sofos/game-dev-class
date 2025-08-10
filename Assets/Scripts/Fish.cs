using UnityEngine;

public class Fish : MonoBehaviour
{
    [SerializeField] private int restoreHP = 1;

    public static event System.Action OnFishCollected;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out IHealable healable))
        {
            healable.Heal(restoreHP);
            OnFishCollected?.Invoke();
            Destroy(gameObject);
        }
    }
}
