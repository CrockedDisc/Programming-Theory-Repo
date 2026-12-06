using System.Collections;
using UnityEngine;

// INHERITANCE
// Bird is a child class of Creature.
public class Bird : Creature
{
    const float LoopRadius = 1.0f;

    protected override void Awake()
    {
        base.Awake();
        DisplayName = "Bird";
        Speed = 3.0f;
    }

    // POLYMORPHISM
    protected override string ActionName => "flying a loop";

    protected override IEnumerator Act()
    {
        yield return MoveTo(Vector3.up, 2.0f);

        // one circle in the air
        Vector3 center = transform.position + Vector3.left * LoopRadius;
        float duration = 2.0f * Mathf.PI * LoopRadius / Speed;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float angle = t / duration * 2.0f * Mathf.PI;
            transform.position = center + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * LoopRadius;
            yield return null;
        }
        transform.position = center + Vector3.right * LoopRadius;
    }

    public override string Describe()
    {
        return base.Describe() + "\nThe only one that flies: up, a loop, and back down.";
    }
}
