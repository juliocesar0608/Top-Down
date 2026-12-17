using UnityEngine;
// Importa os recursos principais da Unity.
// Necessário para usar MonoBehaviour, GameObject, SetActive, etc.

using TMPro;
// Importa os recursos do TextMeshPro.
// Necessário para usar TMP_Text, que representa textos de UI com TextMeshPro.

public class DialogueController : MonoBehaviour
// Cria uma classe chamada DialogueController.
// Como ela herda de MonoBehaviour, esse script pode ser anexado
// a um GameObject dentro da Unity.
{
    public GameObject painelDialogo;
    // Referência ao painel visual do diálogo.
    // Esse painel é o objeto da UI que aparece quando o jogador conversa com o NPC.
    //
    // Na Unity, você deve arrastar o objeto PainelDialogo para este campo.
    //
    // Exemplo:
    // Canvas
    // └── PainelDialogo

    public TMP_Text textoNomeNPC;
    // Referência ao texto que mostra o nome do NPC.
    //
    // Exemplo:
    // "Ferreiro"
    // "Guarda da Vila"
    // "Velho Sábio"
    //
    // Na Unity, você deve arrastar o TextMeshPro do nome do NPC
    // para este campo.

    public TMP_Text textoFala;
    // Referência ao texto que mostra a fala atual do NPC.
    //
    // Exemplo:
    // "Olá, viajante. Tome cuidado com a floresta."
    //
    // Na Unity, você deve arrastar o TextMeshPro da fala
    // para este campo.

    private string[] falas;
    // Array que guarda todas as falas do NPC atual.
    //
    // Exemplo:
    // falas[0] = "Olá, viajante."
    // falas[1] = "Cuidado com os inimigos."
    // falas[2] = "Procure o cristal perdido."
    //
    // É private porque só este script precisa controlar essas falas internamente.

    private int indiceFalaAtual;
    // Guarda qual fala está sendo exibida no momento.
    //
    // Exemplo:
    // indiceFalaAtual = 0 → primeira fala
    // indiceFalaAtual = 1 → segunda fala
    // indiceFalaAtual = 2 → terceira fala

    public void IniciarDialogo(string nomeNPC, string[] novasFalas)
    // Método público usado para iniciar uma conversa.
    //
    // Ele recebe:
    // nomeNPC → o nome do NPC que está falando.
    // novasFalas → a lista de falas daquele NPC.
    //
    // Esse método será chamado pelo script NPC.cs.
    {
        painelDialogo.SetActive(true);
        // Ativa o painel de diálogo na tela.
        //
        // Como o painel começa desativado, ele fica invisível.
        // Quando o diálogo começa, SetActive(true) faz ele aparecer.

        textoNomeNPC.text = nomeNPC;
        // Coloca o nome do NPC no texto da interface.
        //
        // Exemplo:
        // textoNomeNPC.text = "Guarda da Vila";

        falas = novasFalas;
        // Guarda dentro deste script as falas recebidas do NPC.
        //
        // A partir daqui, o DialogueController passa a controlar
        // qual fala será exibida.

        indiceFalaAtual = 0;
        // Começa sempre pela primeira fala do NPC.
        //
        // Em programação, arrays começam no índice 0.
        // Então falas[0] é a primeira fala.

        MostrarFalaAtual();
        // Chama o método que realmente coloca a fala na tela.
    }

    public void ProximaFala()
    // Método chamado para avançar o diálogo.
    //
    // Normalmente esse método será ligado ao botão "Continuar"
    // no OnClick() do Button da Unity.
    {
        indiceFalaAtual++;
        // Avança para a próxima fala.
        //
        // Exemplo:
        // Se estava na fala 0, vai para a fala 1.
        // Se estava na fala 1, vai para a fala 2.

        if (indiceFalaAtual < falas.Length)
        // Verifica se ainda existe uma fala disponível.
        //
        // falas.Length representa a quantidade total de falas.
        //
        // Exemplo:
        // Se existem 3 falas, os índices são:
        // 0, 1 e 2.
        //
        // Então, enquanto indiceFalaAtual for menor que 3,
        // ainda existe fala para mostrar.
        {
            MostrarFalaAtual();
            // Se ainda existe fala, mostra a próxima.
        }
        else
        {
            EncerrarDialogo();
            // Se não existe mais fala, fecha o painel de diálogo.
        }
    }

    void MostrarFalaAtual()
    // Método responsável por mostrar na UI a fala atual.
    //
    // Ele não é public porque só será usado dentro deste próprio script.
    {
        textoFala.text = falas[indiceFalaAtual];
        // Coloca no TextMeshPro a fala correspondente ao índice atual.
        //
        // Exemplo:
        // indiceFalaAtual = 0
        // textoFala.text = falas[0]
        //
        // indiceFalaAtual = 1
        // textoFala.text = falas[1]
    }

    public void EncerrarDialogo()
    // Método responsável por fechar o diálogo.
    //
    // Pode ser chamado automaticamente quando as falas acabam
    // ou manualmente por um botão "Fechar".
    {
        painelDialogo.SetActive(false);
        // Desativa o painel de diálogo.
        //
        // Isso faz a caixa de diálogo sumir da tela.
    }
}