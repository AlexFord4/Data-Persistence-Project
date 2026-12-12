
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TMP_InputField NameInput;

    public void StartGame()
    {
        if (NameInput == null)
        {
            Debug.LogError("NameInput is not assigned!");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager Instance is null!");
            return;
        }

        GameManager.Instance.PlayerName = NameInput.text;
        SceneManager.LoadScene("Main");
    }
}
