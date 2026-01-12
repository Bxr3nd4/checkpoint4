using UnityEngine;
using System.Collections;

public class PlayerPowerUp : MonoBehaviour
{
    private Renderer rend;
    private PlayerMovement moveScript;
    public ParticleSystem fireVFX;
    public ParticleSystem healVFX;
    public ParticleSystem speedVFX;

    private void Start()
    {
        rend = GetComponentInChildren<Renderer>();
        moveScript = GetComponent<PlayerMovement>();
    }

    public void ActivatePower(PowerUpType type, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(HandlePower(type, duration));
    }

    IEnumerator HandlePower(PowerUpType type, float duration)
    {
        DisableAllVFX();

        switch (type)
        {
            case PowerUpType.Fire:
                rend.material.color = Color.red;
                fireVFX.Play();
                moveScript.moveSpeed *= 1.5f;
                break;
            case PowerUpType.Heal:
                rend.material.color = Color.green;
                healVFX.Play();
                break;
            case PowerUpType.Speed:
                rend.material.color = Color.cyan;
                speedVFX.Play();
                moveScript.moveSpeed *= 2f;
                break;
        }

        yield return new WaitForSeconds(duration);

        rend.material.color = Color.white;
        moveScript.moveSpeed = 5f;
        DisableAllVFX();
    }

    void DisableAllVFX()
    {
        fireVFX.Stop();
        healVFX.Stop();
        speedVFX.Stop();
    }
}
