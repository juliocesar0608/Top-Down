using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public float bonusVelocidade = 3f;
    public float duracao = 5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        Debug.Log("Encostou no power-up: " + collision.name);

        PlayerPowerUp player = collision.GetComponent<PlayerPowerUp>();

        if (player != null)
        {
            player.AtivarVelocidade(bonusVelocidade, duracao);
            Destroy(gameObject);
        }
    }
}