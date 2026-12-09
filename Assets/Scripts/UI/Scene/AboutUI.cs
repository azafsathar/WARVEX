
using UnityEngine;
using UnityEngine.InputSystem;

public class AboutUI : MonoBehaviour
{
    // Return to the main menu when the Back button is clicked
    public void BackButton()
    {
        GameManager.Instance.ReturnToMainMenu();
    }

    private void Update()
    {
        // Check whether the Escape key was pressed
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Return to the main menu if the current scene is About
            if (GameManager.Instance.CurrentGameState == GameState.About)
            {
                BackButton();
            }
        }
    }
}
