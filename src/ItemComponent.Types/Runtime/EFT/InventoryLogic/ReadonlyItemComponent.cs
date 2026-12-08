namespace EFT.InventoryLogic
{
    // Original ItemComponent.Types.dll token 0x02000009. Native getter bytes at
    // RVA 0x746A10 are B001C3 (true). Constructors at 0x700780 (references) and
    // 0x38B3FB0 (fully shared generic) store/copy the supplied template.
    // See evidence/item-types-recovery.json; no null validation is introduced.
    public class ReadonlyItemComponent<TItemTemplate> : IReadonlyItemComponent, IItemComponent
        where TItemTemplate : IItemTemplate
    {
        public readonly TItemTemplate Template;

        public bool Serialized => true;

        public ReadonlyItemComponent(TItemTemplate template)
        {
            Template = template;
        }
    }
}
