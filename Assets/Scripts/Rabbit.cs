using System.Collections;
using UnityEngine;

// INHERITANCE
// Rabbit is a child class of Creature.
public class Rabbit : Creature
{
    protected override void Awake()
    {
        base.Awake();
        DisplayName = "Rabbit";
        Speed = 4.0f;
    }

    // POLYMORPHISM
    protected override string ActionName => "hopping";

    protected override IEnumerator Act()
    {
        yield return Hop(1.0f, 0.4f);
        yield return Hop(1.0f, 0.4f);
        yield return Hop(2.2f, 0.6f);
    }

    public override string Describe()
    {
        return base.Describe() + "\nQuick and bouncy: two small hops and a big one.";
    }
}
