using System.Collections.Generic;
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    [SerializeField] DialogueNode startNode;
    [SerializeField] NPCDialogueUI dialogueUI;
    [SerializeField] Quests cegarro;

    public void Hablar()
    {
        dialogueUI.StartDialogue(startNode);
        dialogueUI.OnFinish += IniciarMisionCegarro;
        Debug.Log("Hablando con NPC");
    }

    void IniciarMisionCegarro()
    {
        cegarro.StartQuest();
        dialogueUI.OnFinish -= IniciarMisionCegarro;
        Debug.Log("Iniciar misión");
    }
}