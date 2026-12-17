using UnityEngine;

public class NPC : MonoBehaviour
{
    public string nomeNPC;

    [TextArea(2, 5)]
    public string[] falas;

    public DialogueController dialogueController;

    public void Conversar()
    {
        dialogueController.IniciarDialogo(nomeNPC, falas);
    }
}