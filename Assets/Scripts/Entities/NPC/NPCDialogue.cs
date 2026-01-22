using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    [SerializeField] List<string> Dialogo;
    [SerializeField] NPCDialogueUI DialogueUI;
    [SerializeField] Quests Cegarro;
    [SerializeField] bool QuestOptional;
    public GameObject TextBox, NextButton, ConfirmationButtons;
    public void Hablar()
    {
        if (!NextButton.activeSelf)
        {
            NextButton.SetActive(true);
            ConfirmationButtons.SetActive(false);
        }

        DialogueUI.TextoVisible(Dialogo);
        DialogueUI.OnFinish += IniciarMisionCegarro;
        Debug.Log("Hablando con NPC");
    }

    public void IniciarMisionCegarro()
    {
        if (!QuestOptional) 
        {
            Cegarro.StartQuest();
            DialogueUI.OnFinish -= IniciarMisionCegarro;
            Debug.Log("Iniciar mision");
        }

        else
        {
            ConfirmarMision();
        }
       
    }
    void ConfirmarMision()
    {
        TextBox.SetActive(true); 
        NextButton.SetActive(false);
        ConfirmationButtons.SetActive(true);
       
    }

    public void MisionConfirmada()
    {
        QuestOptional = false;
        IniciarMisionCegarro();
        TextBox.SetActive(false);
    }

}
