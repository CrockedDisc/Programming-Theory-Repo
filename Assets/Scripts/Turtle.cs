using System.Collections;
using UnityEngine;

// INHERITANCE
// Turtle is a child class of Creature.
public class Turtle : Creature
{
    protected override void Awake()
    {
        base.Awake();
        DisplayName = "Turtle";
        Speed = 0.8f;
    }

    // POLYMORPHISM
    protected override string ActionName => "walking toward you";

    protected override IEnumerator Act()
    {
        yield return MoveTo(Vector3.back, 1.5f);

        // hide in the shell for a moment
        Vector3 normal = transform.localScale;
        transform.localScale = new Vector3(normal.x, normal.y * 0.5f, normal.z);
        yield return new WaitForSeconds(0.8f);
        transform.localScale = normal;
    }

    public override string Describe()
    {
        return base.Describe() + "\nSlow but steady: walks to you and hides in its shell.";
    }
}
