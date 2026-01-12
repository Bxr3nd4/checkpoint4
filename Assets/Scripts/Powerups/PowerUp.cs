using UnityEngine;

public enum PowerUpType { Fire, Heal, Speed }

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public float duration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPowerUp player = other.GetComponent<PlayerPowerUp>();
            if (player != null)
            {
                player.ActivatePower(type, duration);
                Destroy(gameObject);
            }
        }
    }
}
