using UnityEngine;

public class Interactable : MonoBehaviour
{
    public GameObject InteractionIdentifier;

    void Update()
    {
        InteractionIdentifier.SetActive(false);
        Interactable_Update();
    }

    protected virtual void Interactable_Update()
    {

    }

    public virtual void Interact()
    {

    }
}
