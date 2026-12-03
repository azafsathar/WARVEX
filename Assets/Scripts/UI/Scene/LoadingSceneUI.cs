
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingSceneUI : MonoBehaviour
{
    [SerializeField] private Image loadingBar;
    [SerializeField] private TextMeshProUGUI loadingProgress;

    private float time = 0f;
    private float progress = 0f;
    private float duration = 2f;

    private bool isLoadingComplete = false;

    private void Update()
    {
        if (!isLoadingComplete)
        {
            time += Time.deltaTime;

            progress = Mathf.Clamp01(time / duration);

            loadingBar.fillAmount = progress;

            loadingProgress.text =
                "Loading... " +
                Mathf.RoundToInt(progress * 100f) + "%";
        }


        if (progress >= 1f)
        {
            isLoadingComplete = true;

            GameManager.Instance.ContinueFromLoadingScene();
        }
    }
}
