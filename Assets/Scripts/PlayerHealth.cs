using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaAtual;

    void Awake()
    {
        vidaAtual = vidaMaxima;
    }

    public void ReceberDano(int dano)
    {
        vidaAtual -= dano;

        Debug.Log("Player recebeu dano. Vida atual: " + vidaAtual);

        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    void Morrer()
    {
        Debug.Log("Player morreu!");

        // Aqui depois você pode chamar Game Over, animação de morte, etc.
        // Exemplo futuro:
        // SceneManager.LoadScene("GameOver");
    }
}