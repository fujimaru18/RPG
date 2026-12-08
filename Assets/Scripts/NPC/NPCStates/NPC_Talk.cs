using System.Collections.Generic;
using UnityEngine;

public class NPC_Talk : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public Animator interactAnim;
    public List<DialogueSO> conversations;
    public DialogueSO currentConversation;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        QuestEvents.OnQuestAccepted += OnQuestAccepted_RemoveOfferings;
    }
    private void OnEnable()
    {
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        anim.Play("Idle");
        interactAnim.Play("Open");
    }

    private void OnDisable()
    {
        interactAnim.Play("Close");
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.dialogueManager == null) return;

        if (Input.GetButtonDown("Interact"))
        {
            if (GameManager.Instance.dialogueManager.isDialogueActive)
                GameManager.Instance.dialogueManager.AdvanceDialogue();
            else
            {
                if (GameManager.Instance.dialogueManager.CanStartDialogue())
                {
                    CheckForNewConversation();
                    GameManager.Instance.dialogueManager.StartDialogue(currentConversation);
                }
            }
        }
    }

    private void CheckForNewConversation()
    {
        for (int i = 0; i < conversations.Count; i++)
        {
            var convo = conversations[i];
            if (convo != null && convo.IsConditionMet())
            {
                currentConversation = convo;

                //Remove this if it's one time only
                if (convo.removeAfterPlay)
                {
                    conversations.RemoveAt(i);
                }

                //Remove any other dialogues that should be cleared when this on plays (like quest completed)
                foreach (var toRemove in convo.removeTheseOnPlay)
                {
                    conversations.Remove(toRemove);
                }
                break;
            }
        }
    }

    private void OnQuestAccepted_RemoveOfferings(QuestSO acceptedQuest)
    {
        for (int i = conversations.Count - 1; i >= 0; i--)
        {
            var convo = conversations[i];
            if (convo == null)
                continue;

            if (convo.offerQuestOnEnd == acceptedQuest)
                conversations.RemoveAt(i);
        }
    }
}