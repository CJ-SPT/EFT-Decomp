namespace EFT.InventoryLogic
{
    // Original ItemComponent.Types.dll token 0x02000006.
    public interface ITogglableComponent : IItemComponent
    {
        bool On { get; }
        void Toggle();
        void ToggleSilent();
    }
}
