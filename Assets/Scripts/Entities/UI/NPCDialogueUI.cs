using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class NPCDialogueUI : MonoBehaviour
{
    [SerializeField] GameObject Textbox;
    [SerializeField] TMP_Text Texto;
    [SerializeField] float Timeletras;

    [SerializeField] GameObject optionButtonPrefab;
    [SerializeField] Transform optionsParent;

    DialogueNode currentNode;
    List<string> dialogos;
    int Iterador = 0;

    public event Action OnFinish;

    public void StartDialogue(DialogueNode startNode)
    {
        Textbox.SetActive(true);
        currentNode = startNode;
        StartNode();
    }

    void StartNode()
    {
        Iterador = 0;
        dialogos = currentNode.dialogos;
        ClearOptions();
        StartCoroutine(TextAppear(dialogos[Iterador], Texto, Timeletras));
    }

    public void Next()
    {
        if (Texto.text != dialogos[Iterador])
        {
            StopAllCoroutines();
            Texto.text = dialogos[Iterador];
            return;
        }

        Iterador++;

        if (Iterador < dialogos.Count)
        {
            StartCoroutine(TextAppear(dialogos[Iterador], Texto, Timeletras));
        }
        else
        {
            ShowOptions();
        }
    }

    void ShowOptions()
    {
        if (currentNode.options == null || currentNode.options.Count == 0)
        {
            Textbox.SetActive(false);
            OnFinish?.Invoke();
            return;
        }

        foreach (var option in currentNode.options)
        {
            var btn = Instantiate(optionButtonPrefab, optionsParent);
            btn.GetComponentInChildren<TMP_Text>().text = option.optionText;

            btn.GetComponent<Button>().onClick.AddListener(() =>
            {
                currentNode = option.nextNode;
                StartNode();
            });
        }
    }

    void ClearOptions()
    {
        foreach (Transform child in optionsParent)
            Destroy(child.gameObject);
    }

    IEnumerator TextAppear(string textovisible, TMP_Text letravisible, float tiempo)
    {
        letravisible.text = "";
        foreach (char letra in textovisible)
        {
            letravisible.text += letra;
            yield return new WaitForSeconds(tiempo);
        }
    }
}
