using System.Collections;
using UnityEngine;

public class PlayerPowerUp : MonoBehaviour
{
    public PlayerMovement playerMovement;

    private float velocidadeOriginal;
    private Coroutine powerUpAtual;

    void Awake()
    {
        velocidadeOriginal = playerMovement.moveSpeed;
    }

    public void AtivarVelocidade(float bonus, float duracao)
    {
        if (powerUpAtual != null)
        {
            StopCoroutine(powerUpAtual);
        }

        powerUpAtual = StartCoroutine(VelocidadeTemporaria(bonus, duracao));
    }

    IEnumerator VelocidadeTemporaria(float bonus, float duracao)
    {
        playerMovement.moveSpeed = velocidadeOriginal + bonus;

        yield return new WaitForSeconds(duracao);

        playerMovement.moveSpeed = velocidadeOriginal;
        powerUpAtual = null;
    }
}