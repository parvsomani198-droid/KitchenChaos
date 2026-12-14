using System;
using TMPro;
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    private GameInput gameInput;

    private void Start()
    {
        gameInput = GameInput.instance;
        gameInput.OnInteractAction += GameInput_OnInteractAction;

        Show();
    }

    private void GameInput_OnInteractAction(object sender, EventArgs e)
    {
        Hide();
        gameInput.OnInteractAction -= GameInput_OnInteractAction;
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}