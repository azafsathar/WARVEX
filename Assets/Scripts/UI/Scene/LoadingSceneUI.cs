
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingSceneUI : MonoBehaviour
{
    // References to the loading bar and progress text
    [SerializeField] private Image loadingBar;
    [SerializeField] private TextMeshProUGUI loadingProgress;

    // Variables used to track loading time and progress
    private float time = 0f;
    private float progress = 0f;
    private float duration = 2f;

    // Checks whether loading is complete
    private bool isLoadingComplete = false;

    private void Update()
    {
        // Update the loading progress until it is complete
        if (!isLoadingComplete)
        {
            time += Time.deltaTime;

            // Calculate progress between 0 and 1
            progress = Mathf.Clamp01(time / duration);

            // Update the loading bar
            loadingBar.fillAmount = progress;

            // Display the loading percentage
            loadingProgress.text =
                "Loading... " +
                Mathf.RoundToInt(progress * 100f) + "%";
        }

        // Continue when loading reaches 100%
        if (progress >= 1f)
        {
            isLoadingComplete = true;

            GameManager.Instance.ContinueFromLoadingScene();
        }
    }
}
