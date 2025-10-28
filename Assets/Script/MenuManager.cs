using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    [Header("UI Reference")]
    public TMP_Text panelName;

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ExitApp()
    {
        Application.Quit();
    }

    public void SetPanelName(string name)
    {
        if (panelName == null)
        {
            Debug.LogError("❌ PanelName belum di-assign di Inspector pada MenuManager!");
            return;
        }

        panelName.text = name;
        Debug.Log($"✅ Panel name berhasil diubah menjadi: {name}");
    }
}
