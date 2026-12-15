using UnityEngine;

public class InteractableTest : Interactable
{
    [SerializeField, TextArea(1,10)] string OutputString;

    public override void Interact()
    {
        Player.AddInteractionText(OutputString);
    }
}
