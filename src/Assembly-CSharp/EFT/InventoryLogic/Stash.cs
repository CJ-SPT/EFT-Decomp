// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030D0")]
public class Stash : CompoundItem
{
    [Token(Token = "0x20030D1")]
    private sealed class StashGrid : Grid
    {
        [Token(Token = "0x400FF2F")]
        [FieldOffset(Offset = "0x78")]
        private readonly Stash _stash;

        [Token(Token = "0x400FF30")]
        [FieldOffset(Offset = "0x80")]
        private readonly bool _verticalStretchBackup;

        [Token(Token = "0x400FF31")]
        [FieldOffset(Offset = "0x81")]
        private bool _canStretchVertically;

        [Token(Token = "0x17002FE0")]
        public override bool CanStretchVertically
        {
            [Token(Token = "0x6012A19")]
            [Address(RVA = "0x1087AA0", Offset = "0x10864A0", VA = "0x181087AA0", Slot = "14")]
            get
            {
                // Reimplemented token=0x06012A19 nativeRVA=0x1087AA0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._canStretchVertically;
            }
        }

        [Token(Token = "0x6012A1A")]
        [Address(RVA = "0x1173AF0", Offset = "0x11724F0", VA = "0x181173AF0")]
        public StashGrid(Grid grid, Stash parentItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A1A token=0x6012A1A RVA=0x1173AF0");
        }

        [Token(Token = "0x6012A1B")]
        [Address(RVA = "0x1173C00", Offset = "0x1172600", VA = "0x181173C00")]
        public void Expand(int newHeight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A1B token=0x6012A1B RVA=0x1173C00");
        }

        [Token(Token = "0x6012A1C")]
        [Address(RVA = "0x1174A10", Offset = "0x1173410", VA = "0x181174A10", Slot = "18")]
        protected override OperationResult<GridAddResult> AddInternal(
            Item item,
            LocationInGrid location,
            bool simulate,
            bool ignoreRestrictions
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A1C token=0x6012A1C RVA=0x1174A10");
        }
    }

    [Token(Token = "0x400FF2A")]
    public const string STASH_ITEM_ID = "hideout";

    [Token(Token = "0x400FF2B")]
    public const string STASH_TEMPLATE_ID = "566abbc34bdc2d92178b4576";

    [Token(Token = "0x400FF2C")]
    [FieldOffset(Offset = "0x90")]
    private StashTemplate _stashTemplate;

    [Token(Token = "0x400FF2D")]
    [FieldOffset(Offset = "0x98")]
    private readonly StashGrid _grid;

    [Token(Token = "0x400FF2E")]
    [FieldOffset(Offset = "0xA0")]
    private bool _finalized;

    [Token(Token = "0x17002FDC")]
    public override ItemTemplate Template
    {
        [Token(Token = "0x6012A12")]
        [Address(RVA = "0x11733F0", Offset = "0x1171DF0", VA = "0x1811733F0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A12 token=0x6012A12 RVA=0x11733F0"); }
    }

    [Token(Token = "0x17002FDD")]
    public Grid Grid
    {
        [Token(Token = "0x6012A13")]
        [Address(RVA = "0x1173410", Offset = "0x1171E10", VA = "0x181173410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A13 token=0x6012A13 RVA=0x1173410"); }
    }

    [Token(Token = "0x17002FDE")]
    public override bool IsContainer
    {
        [Token(Token = "0x6012A14")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
        get
        {
            // Reimplemented token=0x06012A14 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002FDF")]
    public override bool CanBePickedUp
    {
        [Token(Token = "0x6012A15")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012A15 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6012A16")]
    [Address(RVA = "0x1173440", Offset = "0x1171E40", VA = "0x181173440")]
    public Stash(string id, StashTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A16 token=0x6012A16 RVA=0x1173440");
    }

    [Token(Token = "0x6012A17")]
    [Address(RVA = "0x1173770", Offset = "0x1172170", VA = "0x181173770")]
    public void UpdateBonuses(BonusController bonusController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A17 token=0x6012A17 RVA=0x1173770");
    }

    [Token(Token = "0x6012A18")]
    [Address(RVA = "0x78D750", Offset = "0x78C150", VA = "0x18078D750")]
    public void OnDeserialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A18 token=0x6012A18 RVA=0x78D750");
    }
}
