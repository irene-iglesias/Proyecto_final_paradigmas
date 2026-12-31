using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//click the 5 numbers from the smallest to the biggest
public class NumberOrderGame : Minigame
{
    private int numberCount = 5;

    //position of the number that has to be clicked now (0 is the smallest)
    private int nextRank;

    protected override void Create()
    {
        title = "Pulsa los números de menor a mayor";
        timeLimit = 6f;
        nextRank = 0;

        //positions that are not used yet, from the smallest to the biggest
        List<int> ranks = new List<int> { 0, 1, 2, 3, 4 };
        int firstNumber = Random.Range(11, 76);

        for (int i = 0; i < numberCount; i++)
        {
            //choose a random position and remove it, so it is not repeated
            int pick = Random.Range(0, ranks.Count);
            int rank = ranks[pick];
            ranks.RemoveAt(pick);

            //a bigger rank always has a bigger number
            int value = firstNumber + rank * 5 + Random.Range(0, 5);
            Vector2 position = new Vector2(-240f + i * 120f, 0f);
            Button button = CreateButton(value.ToString(), new Vector2(105f, 78f), position, buttonColor);

            //each button remembers its own rank
            button.onClick.AddListener(() => SelectNumber(rank, button));
        }
    }

    //check if the number clicked is the next one
    private void SelectNumber(int rank, Button button)
    {
        if (result != 0) //the minigame has already finished
        {
            return;
        }

        if (rank != nextRank)
        {
            Lose();
            return;
        }

        //the number is correct, it can't be clicked again
        button.interactable = false;
        nextRank++;

        if (nextRank == numberCount)
        {
            Win();
        }
    }
}