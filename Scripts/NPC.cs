using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Video;
using System;
using System.Reflection;

public class NPC : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData; // Reference to the NPCDialogue ScriptableObject
    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping, isDialogueActive;

    private enum QuestState { NotStarted, InProgress, Completed}
    private QuestState questState = QuestState.NotStarted;
    private void Start()
    {
        dialogueUI = DialogueController.Instance;
    }
    public void Interact()
    {
        // if no dialogue data or game is paused, do not allow interaction
        if (dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive))
        {
            return;
        }
        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    public bool CanInteract()
    {
        return dialogueData != null; // Allow interaction only if dialogue data is available
    }
    void StartDialogue()
    {
        //sync with quest data
        SyncQuestState();
        //set a dialogue line based on questState
        if(questState == QuestState.NotStarted)
        {
            dialogueIndex = 0;
        }
        else if(questState == QuestState.InProgress)
        {
            dialogueIndex = dialogueData.questInProgressIndex;
        }
        else if(questState == QuestState.Completed)
        {
            dialogueIndex =  dialogueData.questCompletedIndex;
        }
        PauseController.SetPause(true); // Pause the game when dialogue starts
        isDialogueActive = true;
        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);
        dialogueUI.showDialogueUI(true);
        DisplayCurrentLine();
    }
    private void SyncQuestState()
    {
        if (dialogueData.quest == null) return;

        string questID = dialogueData.quest.questID;

        //Future update add completing quest and handing in!
        if(QuestController.Instance.IsQuestCompleted(questID) ||QuestController.Instance.isQuestHandedIn(questID))
        {
            questState = QuestState.Completed;
        }
        else if (QuestController.Instance.IsQuestActive(questID))
        {
            questState = QuestState.InProgress;
        }
        else
        {
            questState = QuestState.NotStarted;
        }
    }
    void NextLine()
    {
        if (isTyping)
        {
            // If currently typing, skip to the end of the line
            StopAllCoroutines();
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }
        //clear choices
        dialogueUI.ClearChoices();
        //check endDialogueLines
        if(dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }
        //check if choice & display
        foreach(DialogueChoice dialogueChoice in dialogueData.choices)
        {
            if(dialogueChoice.dialogueIndex == dialogueIndex)
            {
            DisplayChoices(dialogueChoice);
            return;
            }
        }
        
            if (++dialogueIndex < dialogueData.dialogueLines.Length)
            {
                DisplayCurrentLine();
            }
            else
            {
                EndDialogue();
            }
    }
    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.SetDialogueText(""); // Clear the dialogue text before typing
        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            SoundEffectManager.PlayVoice(dialogueData.voiceSounds, dialogueData.voicePitch);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }
        isTyping = false;

        // Check if the current line should auto-progress
        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autProgressDelay);
            NextLine();
        }
    }
    void DisplayChoices(DialogueChoice choice)
    {
        for(int i = 0; i< choice.choices.Length; i++)
        {
            if (choice.nextDialogueIndexes != null && i < choice.nextDialogueIndexes.Length)
            {
                int nextIndex = choice.nextDialogueIndexes[i];
                bool giveQuest = choice.giveQuest[i];
                dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex, giveQuest));
            }
        }
    }
    void ChooseOption(int nextIndex, bool giveQuest)
    {
        if (giveQuest)
        {
            QuestController.Instance.AcceptQuest(dialogueData.quest);
            questState = QuestState.InProgress;
        }
        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }
    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }
    public void EndDialogue()
    {
        if(questState == QuestState.Completed && !QuestController.Instance.isQuestHandedIn(dialogueData.quest.questID))
        {
            HandleQuestCompletion(dialogueData.quest);
        }
        StopAllCoroutines();
        isTyping = false;
        isDialogueActive = false;
        dialogueUI.SetDialogueText(""); // Clear the dialogue text when ending dialogue
        dialogueUI.showDialogueUI(false);
        PauseController.SetPause(false); // Unpause the game when dialogue ends
    }
    void HandleQuestCompletion(Quest quest)
    {
        RewardsController.Instance.GiveQuestReward(quest);
        QuestController.Instance.HandInQuest(quest.questID);
    }
}
