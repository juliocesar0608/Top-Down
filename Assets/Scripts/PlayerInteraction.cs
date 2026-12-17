using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private NPC npcAtual;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I) && npcAtual != null)
        {
            npcAtual.Conversar();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        NPC npc = collision.GetComponent<NPC>();

        if (npc != null)
        {
            npcAtual = npc;
            Debug.Log("Pressione I para conversar com " + npc.nomeNPC);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        NPC npc = collision.GetComponent<NPC>();

        if (npc != null && npc == npcAtual)
        {
            npcAtual = null;
            Debug.Log("Saiu da área de interação do NPC.");
        }
    }
}