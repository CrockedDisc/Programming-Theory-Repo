using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Title screen: the player types a name and presses Start.
public class TitleScreen : MonoBehaviour
{
    [SerializeField] private InputField nameInput;

    private void Start()
    {
        nameInput.characterLimit = GameManager.MaxNameLength;
        if (GameManager.Instance != null)
            nameInput.text = GameManager.Instance.PlayerName;
    }

    public void StartGame()
    {
        GameManager.Instance.PlayerName = nameInput.text;
        SceneManager.LoadScene("Main");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
