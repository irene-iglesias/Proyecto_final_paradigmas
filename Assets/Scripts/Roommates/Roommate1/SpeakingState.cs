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
    private readonly (string question, string answer)[] topics =
    {
        ("¿Qué tal el día?", "He salido a correr por primera vez en meses. He vuelto andando y con dos cruasanes. Uno es para ti."),
        ("¿Has visto mi táper de pasta?", "Sí... y estaba buenísima. Te debo una cena. ¿El jueves te viene bien?"),
        ("¿Seguimos con la serie esta noche?", "Sí, pero volvemos al capítulo de ayer. Me dormí en el sofá y ahora resulta que el vecino tiene un gemelo."),
        ("¿Te apetece salir un rato?", "Venga, vamos a dar una vuelta. Han abierto una heladería en la plaza y quiero probar el de pistacho."),
        ("¿Necesitas algo del súper?", "Leche y café, porfa. Y si quedan mandarinas de las buenas, pilla una malla. Luego te hago un bizum."),
        ("¿Qué hacemos de cena?", "Tortilla. Tú dale la vuelta, que la última vez tuve que despegar media patata del suelo."),
        ("¿Has oído ese ruido esta noche?", "Era yo intentando abrir una bolsa de patatas sin despertarte. Por lo que veo, fatal."),
        ("¿Cómo se llama el gato del patio?", "La vecina lo llama Paco. Yo llevo dos meses llamándolo Manolo y también me hace caso."),
        ("¿Qué echas de menos de casa?", "Los domingos con mis hermanos. Siempre acabábamos discutiendo por quién se quedaba la última croqueta."),
        ("¿Tienes planes para el sábado?", "Quería ir a la sierra. He encontrado una ruta que acaba en un pueblo donde hacen unas migas increíbles. ¿Te apuntas?"),
        ("¿De quién son las tazas del escritorio?", "Mías. Pensaba que eran dos hasta que he levantado los apuntes. Ahora las friego."),
        ("¿Dónde has puesto las llaves de repuesto?", "En el cuenco de la entrada, debajo de los recibos. Algún día vaciaremos ese cuenco y encontraremos un tesoro.")
    };

    public SpeakingState(RoommateController roommate, Needs player, int reward)
    {
        this.roommate = roommate;
        this.player = player;
        this.reward = reward;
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

        panel = new ConversationPanel();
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
        if (answered) return;

        int choice = keys.digit1Key.wasPressedThisFrame ? 0 :
                     keys.digit2Key.wasPressedThisFrame ? 1 :
                     keys.digit3Key.wasPressedThisFrame ? 2 : -1;
        if (choice < 0) return;

        answered = true;
        int index = first + choice;
        float before = player.social;
        player.RestoreSocial(reward);
        panel.ShowAnswer(topics[index].answer, player.social - before);
    }

    public void Exit()
    {
        first = (first + 3) % topics.Length;
        panel.Close();
        if (interactions) interactions.InConversation = false;
    }
}
