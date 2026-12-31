using UnityEngine;
using UnityEngine.UI;
using TMPro;

//count how many letters A there are and choose the correct number
public class LetterCountGame : Minigame
{
    protected override void Create()
    {
        title = "¿Cuántas letras A hay?";
        timeLimit = 6f;

        //the letters are in 4 rows of 5
        int columns = 5;
        int rows = 4;

        //number of letters A and how many are left to place
        int answer = Random.Range(4, 10);
        int targetsLeft = answer;

        for (int i = 0; i < columns * rows; i++)
        {
            //decide if this letter is an A
            bool isTarget = Random.Range(0, columns * rows - i) < targetsLeft;
            string letter;

            if (isTarget)
            {
                targetsLeft--;
                letter = "A";
            }
            else if (Random.Range(0, 2) == 0)
            {
                letter = "H";
            }
            else
            {
                letter = "V";
            }

            TextMeshProUGUI cell = CreateText(letter, 32f, new Vector2(-265f + i % columns * 48f, 82f - i / columns * 50f));
            cell.rectTransform.sizeDelta = new Vector2(48f, 50f);
            cell.raycastTarget = false;
        }

        //4 buttons with consecutive numbers, only one is correct
        int correctPosition = Random.Range(0, 4);
        for (int i = 0; i < 4; i++)
        {
            int value = answer + i - correctPosition;
            Vector2 position = new Vector2(40f + i % 2 * 120f, 56f - i / 2 * 88f);
            Button button = CreateButton(value.ToString(), new Vector2(100f, 68f), position, buttonColor);

            if (i == correctPosition)
            {
                button.onClick.AddListener(Win);
            }
            else
            {
                button.onClick.AddListener(Lose);
            }
        }
    }
}