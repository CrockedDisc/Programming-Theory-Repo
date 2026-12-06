using System.Collections;
using UnityEngine;

// INHERITANCE
// Parent class of every critter. Rabbit, Turtle and Bird inherit the energy system, the
// movement helpers and the info text from here and only add what makes them different.
public abstract class Creature : MonoBehaviour
{
    public const int MaxEnergy = 5;

    // ENCAPSULATION
    // Other classes can read the name and the speed, but only a critter can change them,
    // and the setters reject values that would break the game.
    private string m_DisplayName = "Critter";
    public string DisplayName
    {
        get { return m_DisplayName; }
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Debug.LogError("A critter needs a name.");
                return;
            }
            m_DisplayName = value.Trim();
        }
    }

    private float m_Speed = 2.0f;
    public float Speed
    {
        get { return m_Speed; }
        protected set { m_Speed = Mathf.Clamp(value, 0.1f, 10.0f); }
    }

    // ENCAPSULATION
    // Energy and status can only be changed by this class (private set).
    public int Energy { get; private set; } = MaxEnergy;
    public string Status { get; private set; } = "waiting";
    public bool IsBusy { get; private set; }

    protected Vector3 HomePosition { get; private set; }

    protected virtual void Awake()
    {
        HomePosition = transform.position;
    }

    // ABSTRACTION
    // The click handler only calls Interact(). It does not need to know how the critter
    // moves, how energy is spent or how the info panel is updated.
    public void Interact()
    {
        if (IsBusy) return;

        if (Energy > 0)
        {
            Energy--;
            StartCoroutine(DoAction(ActionName, Act()));
        }
        else
        {
            StartCoroutine(DoAction("taking a nap", Nap()));
        }
    }

    // POLYMORPHISM
    // Every child class overrides these with its own behaviour.
    protected abstract string ActionName { get; }
    protected abstract IEnumerator Act();

    // POLYMORPHISM
    // Virtual: children call the base text and add their own line.
    public virtual string Describe()
    {
        return $"{DisplayName} is {Status}.\nEnergy: {Energy}/{MaxEnergy}";
    }

    // ABSTRACTION
    private IEnumerator DoAction(string status, IEnumerator action)
    {
        IsBusy = true;
        SetStatus(status);
        yield return action;
        yield return MoveTo(HomePosition);
        SetStatus(Energy > 0 ? "waiting" : "tired (click again for a nap)");
        IsBusy = false;
    }

    private void SetStatus(string status)
    {
        Status = status;
        if (MainUI.Instance != null)
            MainUI.Instance.ShowInfo(this);
    }

    private IEnumerator Nap()
    {
        Vector3 normal = transform.localScale;
        transform.localScale = new Vector3(normal.x * 1.1f, normal.y * 0.6f, normal.z * 1.1f);
        yield return new WaitForSeconds(1.5f);
        transform.localScale = normal;
        Energy = MaxEnergy;
    }

    // POLYMORPHISM (overloading)
    // MoveTo can take a target point, or a direction and a distance.
    protected IEnumerator MoveTo(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, Speed * Time.deltaTime);
            yield return null;
        }
        transform.position = target;
    }

    protected IEnumerator MoveTo(Vector3 direction, float distance)
    {
        return MoveTo(transform.position + direction.normalized * distance);
    }

    // ABSTRACTION
    // A jump along a curve; children only say how high and how long.
    protected IEnumerator Hop(float height, float duration)
    {
        Vector3 start = transform.position;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            transform.position = start + Vector3.up * (4.0f * height * k * (1.0f - k));
            yield return null;
        }
        transform.position = start;
    }
}
