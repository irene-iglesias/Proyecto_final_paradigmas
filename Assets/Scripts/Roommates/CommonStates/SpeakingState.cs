using UnityEngine;
using UnityEngine.InputSystem;

public class SpeakingState : IState
{
    private readonly RoommateController roommate;
    private readonly Needs player;
    private readonly int reward;
    private InteractionController interactions;
    private ConversationPanel panel;
    private bool answered;
    private int first;
    private readonly (string question, string answer)[] topics;

    public SpeakingState(RoommateController roommate, Needs player, int reward,
        (string question, string answer)[] topics)
    {
        this.roommate = roommate;
        this.player = player;
        this.reward = reward;
        this.topics = topics;
    }

    public void Enter()
    {
        interactions = player.GetComponent<InteractionController>();
        interactions.InConversation = true;
        if (interactions.interactionText) interactions.interactionText.text = "";
        answered = false;

        if (first == 0)
        {
            for (int i = topics.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (topics[i], topics[j]) = (topics[j], topics[i]);
            }
        }

        panel = new ConversationPanel(roommate.DisplayName);
        panel.ShowChoices(topics[first].question, topics[first + 1].question, topics[first + 2].question);
    }

    public void Execute()
    {
        var keys = Keyboard.current;
        if (!interactions || !interactions.isActiveAndEnabled || keys == null ||
            keys.escapeKey.wasPressedThisFrame || (answered && keys.enterKey.wasPressedThisFrame))
        {
            roommate.FinishSpeaking();
            return;
        }
        if (answered)
        {
            return;
        }

        int choice = ConversationPanel.ReadChoice(keys);
        if (choice < 0)
        {
            return;
        }

        answered = true;
        int index = first + choice;
        double before = player.social;
        player.RestoreSocial(reward);
        panel.ShowAnswer(topics[index].answer, (float)(player.social - before));
    }

    public void Exit()
    {
        first = (first + 3) % topics.Length;
        panel.Close();
        if (interactions) interactions.InConversation = false;
    }
}
