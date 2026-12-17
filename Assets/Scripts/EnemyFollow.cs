using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public float speed = 2f;
    public Transform player;
    public float distanciaPerseguicao = 5f;

    public int dano = 10;
    public float intervaloEntreDanos = 1f;

    private float proximoDano;

    void Update()
    {
        float distancia = Vector2.Distance(transform.position, player.position);

        if (distancia <= distanciaPerseguicao)
        {
            Vector2 direcao = player.position - transform.position;
            direcao = direcao.normalized;

            transform.position += (Vector3)direcao * speed * Time.deltaTime;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            if (Time.time >= proximoDano)
            {
                playerHealth.ReceberDano(dano);
                proximoDano = Time.time + intervaloEntreDanos;
            }
        }
    }
}