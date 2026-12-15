using UnityEngine;

[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "NPC Dialogue")]

public class NPCDialogue : ScriptableObject
{
    public string npcName;
    public Sprite npcPortrait;
    public string[] dialogueLines;
    public bool[] autoProgressLines; // Array to determine if each line should auto-progress
    public bool[] endDialogueLines; //mark where dialogue ends
    public float autProgressDelay = 1.5f; // Delay before auto-progressing to the next line
    public float typingSpeed = 0.05f; // Adjust this value to control the typing speed of dialogue text
    public AudioClip voiceSounds; // audio clips for dialogue sounds
    public float voicePitch = 1f; // Adjust this value to control the pitch of dialogue sounds
    public DialogueChoice[] choices;

    public int questInProgressIndex; //what does he say while quest in progress
    public int questCompletedIndex; // what does he say when quest completed
    public Quest quest; //quest NPC gives
}
[System.Serializable]
public class DialogueChoice
{
    public int dialogueIndex; //dialogue line where choices appear
    public string[] choices; //player response opt
    public int[] nextDialogueIndexes; //where choice lead
    public bool[] giveQuest; //if we chose gives quest
}