namespace StealthGame
{
    public interface IInteractable
    {
        string GetPromptText();
        void Interact(PlayerInventory inventory);
    }
}
