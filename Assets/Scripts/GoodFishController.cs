using UnityEngine;

public class GoodFishController : MonoBehaviour
{
    public static event System.Action OnFishCollected;

    [SerializeField] private int healHP = 1;

    private bool isCollected = false;


    private void OnTriggerEnter2D(Collider2D collider)
    {
        /**
         * The look up for the component starts with itself and goes up the hierarchy
         * until it finds the first component that implements IHealable.
         * So this should allow changing the hierarchy of colliders without coupling too much.
         */
        IHealable healable = collider.GetComponentInParent<IHealable>();
        if (healable != null)
        {
            if (isCollected) return;
            isCollected = true;
            OnFishCollected?.Invoke();

            healable.Heal(healHP);

            Destroy(gameObject);
        }
    }
}
