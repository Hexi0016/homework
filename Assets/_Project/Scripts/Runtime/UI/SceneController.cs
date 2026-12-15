using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // Title Screen -> AR Camera
    public void GoToARCamera()
    {
        LoadScene("AR Camera");
    }

    // AR Camera -> Illustrated Guide
    public void GoToIllustratedGuide()
    {
        LoadScene("Illustrated Guide");
    }

    // Illustrated Guide -> Introduction pages
    public void GoToIntroduction1()
    {
        LoadScene("Introduction1");
    }

    public void GoToIntroduction2()
    {
        LoadScene("Introduction2");
    }

    public void GoToIntroduction3()
    {
        LoadScene("Introduction3");
    }

    // Illustrated Guide / Introduction pages -> AR Camera
    public void BackToARCamera()
    {
        LoadScene("AR Camera");
    }

    // Introduction pages -> Illustrated Guide
    public void BackToIllustratedGuide()
    {
        LoadScene("Illustrated Guide");
    }

    // Any scene -> Title Screen
    public void BackToTitleScreen()
    {
        LoadScene("Title Screen");
    }

    private void LoadScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"無法載入場景「{sceneName}」。請確認此 Scene 已加入 Build Profiles 的 Scene List，且名稱完全一致。"
            );
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}