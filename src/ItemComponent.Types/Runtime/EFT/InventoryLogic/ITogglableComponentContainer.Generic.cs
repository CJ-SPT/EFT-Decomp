namespace EFT.InventoryLogic
{
    // Original ItemComponent.Types.dll token 0x02000008. The type parameter is
    // invariant and constrained only to ITogglableComponent, permitting structs.
    public interface ITogglableComponentContainer<TITogglableComponent> : ITogglableComponentContainer, IItemComponent
        where TITogglableComponent : ITogglableComponent
    {
        new TITogglableComponent Togglable { get; }
    }
}
