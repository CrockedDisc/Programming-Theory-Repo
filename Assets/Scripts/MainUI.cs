using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Texts of the Main scene: greeting with the player's name and the info panel.
public class MainUI : MonoBehaviour
{
    public static MainUI Instance { get; private set; }

    [SerializeField] private Text greetingText;
    [SerializeField] private Text infoText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        string playerName = GameManager.Instance != null ? GameManager.Instance.PlayerName : "Keeper";
        greetingText.text = $"Hi, {playerName}! Click a critter.";
        ShowInfo($"Each critter has {Creature.MaxEnergy} energy. When it runs out, it needs a nap.");
    }

    // POLYMORPHISM (overloading)
    // ShowInfo accepts a plain message or a critter (it then shows the critter's description).
    public void ShowInfo(string message)
    {
        infoText.text = message;
    }

    public void ShowInfo(Creature creature)
    {
        ShowInfo(creature.Describe());
    }

    public void BackToTitle()
    {
        SceneManager.LoadScene("Title");
    }
}
