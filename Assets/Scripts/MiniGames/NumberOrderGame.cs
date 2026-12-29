using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NumberOrderGame : Minigame
{
    private const int NumberCount = 5;
    private int nextRank;

    protected override void Create()
    {
        title = "Pulsa los números de menor a mayor";
        timeLimit = 6f;
        nextRank = 0;

        var ranks = new List<int> { 0, 1, 2, 3, 4 };
        int firstNumber = Random.Range(11, 76);
        for (int i = 0; i < NumberCount; i++)
        {
            int pick = Random.Range(0, ranks.Count);
            int rank = ranks[pick];
            ranks.RemoveAt(pick);

            int value = firstNumber + rank * 5 + Random.Range(0, 5);
            Button button = CreateButton(value.ToString(), new Vector2(105f, 78f),
                new Vector2(-240f + i * 120f, 0f), buttonColor);
            button.onClick.AddListener(() => SelectNumber(rank, button));
        }
    }

    private void SelectNumber(int rank, Button button)
    {
        if (result != 0) return;
        if (rank != nextRank)
        {
            Lose();
            return;
        }

        button.interactable = false;
        nextRank++;
        if (nextRank == NumberCount) Win();
    }
}
