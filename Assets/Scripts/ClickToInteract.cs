using UnityEngine;

// Finds the critter under the mouse and asks it to interact.
public class ClickToInteract : MonoBehaviour
{
    private void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Creature creature = hit.collider.GetComponentInParent<Creature>();
            if (creature != null)
                creature.Interact(); // works the same for every kind of critter
        }
    }
}
