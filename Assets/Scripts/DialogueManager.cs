using System;                 
using System.Collections;     
using System.Collections.Generic;
using TMPro;                   
using UnityEngine;
using UnityEngine.UI;         

public class DialogueManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject textbox;
    public TextMeshProUGUI dialogueText;
    public GameObject optionButtonPrefab;
    public Transform optionsParent;

    [Header("Typing Settings")]
    public float letterTime = 0.05f;

    // Datos del nodo actual
    DialogueNode currentNode;
    List<string> dialogos;
    int iterador = 0;

    public event Action OnFinish; // Evento opcional al terminar

    // Inicia un diálogo desde un nodo
    public void StartDialogue(DialogueNode startNode)
    {
        currentNode = startNode;
        iterador = 0;
        dialogos = currentNode.dialogos;

        ClearOptions();
        textbox.SetActive(true);
        StartCoroutine(TextAppear(dialogos[iterador]));
    }

    // Botón Next
    public void Next()
    {
        if (dialogueText.text != dialogos[iterador])
        {
            // Si no ha terminado de escribir la frase, completa
            StopAllCoroutines();
            dialogueText.text = dialogos[iterador];
            return;
        }

        iterador++;

        if (iterador < dialogos.Count)
        {
            StartCoroutine(TextAppear(dialogos[iterador]));
        }
        else
        {
            // Fin de las frases  mostrar opciones
            ShowOptions();
        }
    }

    IEnumerator TextAppear(string text)
    {
        dialogueText.text = "";
        foreach (char letra in text)
        {
            dialogueText.text += letra;
            yield return new WaitForSeconds(letterTime);
        }
    }

    void ShowOptions()
    {
        ClearOptions();

        if (currentNode.options == null || currentNode.options.Count == 0)
        {
            // No hay opciones  fin de diálogo
            textbox.SetActive(false);
            OnFinish?.Invoke();
            return;
        }

        foreach (var option in currentNode.options)
        {
            GameObject btnObj = Instantiate(optionButtonPrefab, optionsParent);
            btnObj.GetComponentInChildren<TMP_Text>().text = option.optionText;

            btnObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                // Al elegir opción, pasamos al siguiente nodo
                currentNode = option.nextNode;
                iterador = 0;
                dialogos = currentNode.dialogos;

                ClearOptions();
                StartCoroutine(TextAppear(dialogos[iterador]));
            });
        }
    }

    void ClearOptions()
    {
        foreach (Transform child in optionsParent)
        {
            Destroy(child.gameObject);
        }
    }
}
