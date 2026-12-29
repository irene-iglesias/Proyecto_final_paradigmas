using UnityEngine;

public class MentalMathGame : Minigame
{
    protected override void Create()
    {
        title = "Resuelve la operación";
        timeLimit = 6f;

        int factorA = Random.Range(2, 10);
        int factorB = Random.Range(3, 10);
        int addition = Random.Range(2, 10);
        int answer = factorA * factorB + addition;
        CreateText($"({factorA} × {factorB}) + {addition}", 58f, new Vector2(0f, 50f));

        int[] offsets = { 0, -2, 2, factorA + 1 };
        int rotation = Random.Range(0, offsets.Length);
        for (int i = 0; i < offsets.Length; i++)
        {
            int offset = offsets[(i + rotation) % offsets.Length];
            var button = CreateButton((answer + offset).ToString(), new Vector2(135f, 72f),
                new Vector2(-232.5f + 155f * i, -55f), buttonColor);
            if (offset == 0) button.onClick.AddListener(Win);
            else button.onClick.AddListener(Lose);
        }
    }
}
