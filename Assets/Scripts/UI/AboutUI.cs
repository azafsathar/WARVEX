using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AboutUI : MonoBehaviour
{

    [SerializeField] private Button backButton;
    public void BackButton()
    {
        GameManager.Instance.ReturnToMainMenu();

    }

    private void Update()
    {
        

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (GameManager.Instance.CurrentGameState == GameState.About)
            {
                BackButton();
            }

        }

    }

}
