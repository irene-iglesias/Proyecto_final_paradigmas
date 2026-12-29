using UnityEngine;
using UnityEngine.InputSystem;

// State that manages conversations between the player and a roommate.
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
        // Enable conversation mode and clear the previous interaction message.
        interactions = player.GetComponent<InteractionController>();
        interactions.InConversation = true;

        if (interactions.interactionText)
        {
            interactions.interactionText.text = "";
        }

        answered = false;

        // Shuffle the conversation topics when starting a new cycle.
        if (first == 0)
        {
            for (int i = topics.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (topics[i], topics[j]) = (topics[j], topics[i]);
            }
        }

        // Create the conversation panel and display three available questions.
        panel = new ConversationPanel(roommate.DisplayName);
        panel.ShowChoices(topics[first].question, topics[first + 1].question, topics[first + 2].question);
    }

    public void Execute()
    {
        var keys = Keyboard.current;

        // End the conversation if interaction becomes unavailable
        if (!interactions || !interactions.isActiveAndEnabled || keys == null || keys.escapeKey.wasPressedThisFrame || (answered && keys.enterKey.wasPressedThisFrame))
        {
            roommate.FinishSpeaking();
            return;
        }

        // Prevent the player from selecting more than one question.
        if (answered)
        {
            return;
        }

        // Read the question selected by the player.
        int choice = ConversationPanel.ReadChoice(keys);

        // Wait until the player selects a valid option.
        if (choice < 0)
        {
            return;
        }

        answered = true;

        int index = first + choice;

        // Restore the player's social need and calculate the actual points gained.
        double before = player.social;
        player.RestoreSocial(reward);

        // Display the roommate's answer and the social points gained.
        panel.ShowAnswer(topics[index].answer, (float)(player.social - before));
    }

    public void Exit()
    {
        // Advance to the next three topics, restarting when fewer than three are left.
        first += 3;
        if (first + 3 > topics.Length)
        {
            first = 0;
        }

        // Close the conversation panel and disable conversation mode.
        panel.Close();

        if (interactions)
            interactions.InConversation = false;
    }
}