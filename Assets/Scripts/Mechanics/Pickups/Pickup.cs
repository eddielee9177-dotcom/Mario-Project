using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    public abstract void OnPlayerPickup(PlayerController player);

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            OnPlayerPickup(collision.GetComponent<PlayerController>());
            GameManager.Instance.pickupSound.Play();
            Destroy(gameObject);
        }
    }
}