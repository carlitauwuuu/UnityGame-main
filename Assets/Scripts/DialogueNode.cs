using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class DialogueNode
{
    public List<string> dialogos;             
    public List<DialogueOption> options;
}

public class DialogueOption
{
    public string optionText;
    public DialogueNode nextNode;
}