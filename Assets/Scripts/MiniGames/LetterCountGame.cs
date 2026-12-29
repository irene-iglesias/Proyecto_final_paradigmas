using UnityEngine;

public class LetterCountGame : Minigame
{
    protected override void Create()
    {
        title = "¿Cuántas letras A hay?";
        timeLimit = 6f;

        const int columns = 5;
        const int rows = 4;
        int answer = Random.Range(4, 10);
        int targetsLeft = answer;
        for (int i = 0; i < columns * rows; i++)
        {
            bool isTarget = Random.Range(0, columns * rows - i) < targetsLeft;
            if (isTarget) targetsLeft--;
            string letter = isTarget ? "A" : (Random.Range(0, 2) == 0 ? "H" : "V");
            var cell = CreateText(letter, 32f, new Vector2(-265f + i % columns * 48f, 82f - i / columns * 50f));
            cell.rectTransform.sizeDelta = new Vector2(48f, 50f);
            cell.raycastTarget = false;
        }

        int correctPosition = Random.Range(0, 4);
        for (int i = 0; i < 4; i++)
        {
            int value = answer + i - correctPosition;
            var button = CreateButton(value.ToString(), new Vector2(100f, 68f),
                new Vector2(40f + i % 2 * 120f, 56f - i / 2 * 88f), buttonColor);
            if (i == correctPosition) button.onClick.AddListener(Win);
            else button.onClick.AddListener(Lose);
        }
    }
}
