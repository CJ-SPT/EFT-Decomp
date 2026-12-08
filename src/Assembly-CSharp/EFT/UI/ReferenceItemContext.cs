// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20036C9")]
public sealed class ReferenceItemContext : SelectableItemContext
{
    [Token(Token = "0x40118A6")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private bool IsPlayerStashView__BackingField;

    [Token(Token = "0x40118A7")]
    [FieldOffset(Offset = "0x89")]
    private bool _clickOnly;

    [Token(Token = "0x170036F4")]
    public bool IsPlayerStashView
    {
        [Token(Token = "0x6014FB7")]
        [Address(RVA = "0x742320", Offset = "0x740D20", VA = "0x180742320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014FB7 nativeRVA=0x742320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPlayerStashView__BackingField;
        }
        [Token(Token = "0x6014FB8")]
        [Address(RVA = "0x742330", Offset = "0x740D30", VA = "0x180742330")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014FB8 nativeRVA=0x742330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPlayerStashView__BackingField = value;
        }
    }

    [Token(Token = "0x170036F5")]
    public override bool DragAvailable
    {
        [Token(Token = "0x6014FB9")]
        [Address(RVA = "0x1453AF0", Offset = "0x14524F0", VA = "0x181453AF0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FB9 token=0x6014FB9 RVA=0x1453AF0"); }
    }

    [Token(Token = "0x170036F6")]
    public override bool MergeAvailable
    {
        [Token(Token = "0x6014FBA")]
        [Address(RVA = "0x1453AF0", Offset = "0x14524F0", VA = "0x181453AF0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FBA token=0x6014FBA RVA=0x1453AF0"); }
    }

    [Token(Token = "0x170036F7")]
    public override bool SplitAvailable
    {
        [Token(Token = "0x6014FBB")]
        [Address(RVA = "0x1453AF0", Offset = "0x14524F0", VA = "0x181453AF0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FBB token=0x6014FBB RVA=0x1453AF0"); }
    }

    [Token(Token = "0x6014FBC")]
    [Address(RVA = "0x117D0C0", Offset = "0x117BAC0", VA = "0x18117D0C0")]
    public ReferenceItemContext(EItemViewType viewType, ISelectionContext selectionContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FBC token=0x6014FBC RVA=0x117D0C0");
    }

    [Token(Token = "0x6014FBD")]
    [Address(RVA = "0x117D0E0", Offset = "0x117BAE0", VA = "0x18117D0E0")]
    private ReferenceItemContext(Item item, SelectableItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FBD token=0x6014FBD RVA=0x117D0E0");
    }

    [Token(Token = "0x6014FBE")]
    [Address(RVA = "0x1453B20", Offset = "0x1452520", VA = "0x181453B20", Slot = "22")]
    public override void CheckAccept(DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FBE token=0x6014FBE RVA=0x1453B20");
    }

    [Token(Token = "0x6014FBF")]
    [Address(RVA = "0x1453BA0", Offset = "0x14525A0", VA = "0x181453BA0", Slot = "18")]
    public override bool IsDropAvailable(DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FBF token=0x6014FBF RVA=0x1453BA0");
    }

    [Token(Token = "0x6014FC0")]
    [Address(RVA = "0x1453C40", Offset = "0x1452640", VA = "0x181453C40")]
    public ReferenceItemContext CreatePlayerSideChild(Item item, bool clickOnly = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FC0 token=0x6014FC0 RVA=0x1453C40");
    }

    [Token(Token = "0x6014FC1")]
    [Address(RVA = "0x1453CE0", Offset = "0x14526E0", VA = "0x181453CE0", Slot = "28")]
    public override SelectableItemContext CreateSelectableChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FC1 token=0x6014FC1 RVA=0x1453CE0");
    }

    [Token(Token = "0x6014FC2")]
    [Address(RVA = "0x1453D70", Offset = "0x1452770", VA = "0x181453D70", Slot = "15")]
    public override ContextInteractions<EItemInfoButton> GetItemContextInteractions(Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FC2 token=0x6014FC2 RVA=0x1453D70");
    }
}
