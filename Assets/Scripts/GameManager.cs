using UnityEngine;

// Keeps the player's name alive when the scene changes (Title -> Main).
public class GameManager : MonoBehaviour
{
    public const int MaxNameLength = 12;
    const string DefaultName = "Keeper";

    public static GameManager Instance { get; private set; }

    // ENCAPSULATION
    // The name can be read by anyone, but the setter cleans it up so no class can store
    // an empty name or one that is too long for the UI.
    private string m_PlayerName = DefaultName;
    public string PlayerName
    {
        get { return m_PlayerName; }
        set
        {
            string clean = string.IsNullOrWhiteSpace(value) ? DefaultName : value.Trim();
            if (clean.Length > MaxNameLength)
            {
                Debug.LogWarning($"Name '{clean}' is too long, keeping the first {MaxNameLength} letters.");
                clean = clean.Substring(0, MaxNameLength);
            }
            m_PlayerName = clean;
        }
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
