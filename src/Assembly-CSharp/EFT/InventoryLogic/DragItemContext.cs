// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030FD")]
public sealed class DragItemContext : ItemContext
{
    [Token(Token = "0x400FFC7")]
    [FieldOffset(Offset = "0x68")]
    public ItemRotation ItemRotation;

    [Token(Token = "0x400FFC8")]
    [FieldOffset(Offset = "0x70")]
    public readonly ItemAddress ItemAddress;

    [Token(Token = "0x400FFC9")]
    [FieldOffset(Offset = "0x78")]
    public readonly bool IgnoreLocation;

    [Token(Token = "0x400FFCA")]
    [FieldOffset(Offset = "0x7C")]
    [CompilerGenerated]
    private Vector2 CursorPosition__BackingField;

    [Token(Token = "0x400FFCB")]
    [FieldOffset(Offset = "0x84")]
    [CompilerGenerated]
    private Vector2 ItemPosition__BackingField;

    [Token(Token = "0x400FFCC")]
    [FieldOffset(Offset = "0x8C")]
    [CompilerGenerated]
    private bool Cancelled__BackingField;

    [Token(Token = "0x17003013")]
    public Vector2 CursorPosition
    {
        [Token(Token = "0x6012B20")]
        [Address(RVA = "0x1180830", Offset = "0x117F230", VA = "0x181180830")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B20 token=0x6012B20 RVA=0x1180830"); }
        [Token(Token = "0x6012B21")]
        [Address(RVA = "0x1180850", Offset = "0x117F250", VA = "0x181180850")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B21 token=0x6012B21 RVA=0x1180850"); }
    }

    [Token(Token = "0x17003014")]
    public Vector2 ItemPosition
    {
        [Token(Token = "0x6012B22")]
        [Address(RVA = "0x1180860", Offset = "0x117F260", VA = "0x181180860")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B22 token=0x6012B22 RVA=0x1180860"); }
        [Token(Token = "0x6012B23")]
        [Address(RVA = "0x1180880", Offset = "0x117F280", VA = "0x181180880")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B23 token=0x6012B23 RVA=0x1180880"); }
    }

    [Token(Token = "0x17003015")]
    public bool Cancelled
    {
        [Token(Token = "0x6012B24")]
        [Address(RVA = "0x8958C0", Offset = "0x8942C0", VA = "0x1808958C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012B24 nativeRVA=0x8958C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Cancelled__BackingField;
        }
        [Token(Token = "0x6012B25")]
        [Address(RVA = "0x8958D0", Offset = "0x8942D0", VA = "0x1808958D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06012B25 nativeRVA=0x8958D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Cancelled__BackingField = value;
        }
    }

    [Token(Token = "0x17003016")]
    public override bool SplitAvailable
    {
        [Token(Token = "0x6012B26")]
        [Address(RVA = "0x1180890", Offset = "0x117F290", VA = "0x181180890", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B26 token=0x6012B26 RVA=0x1180890"); }
    }

    [Token(Token = "0x17003017")]
    public override bool MergeAvailable
    {
        [Token(Token = "0x6012B27")]
        [Address(RVA = "0x11808B0", Offset = "0x117F2B0", VA = "0x1811808B0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B27 token=0x6012B27 RVA=0x11808B0"); }
    }

    [Token(Token = "0x17003018")]
    public override bool DragAvailable
    {
        [Token(Token = "0x6012B28")]
        [Address(RVA = "0x11808D0", Offset = "0x117F2D0", VA = "0x1811808D0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B28 token=0x6012B28 RVA=0x11808D0"); }
    }

    [Token(Token = "0x6012B29")]
    [Address(RVA = "0x11808F0", Offset = "0x117F2F0", VA = "0x1811808F0")]
    public DragItemContext(ItemContext itemContext, ItemRotation rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B29 token=0x6012B29 RVA=0x11808F0");
    }

    [Token(Token = "0x6012B2A")]
    [Address(RVA = "0x11809F0", Offset = "0x117F3F0", VA = "0x1811809F0")]
    public DragItemContext(DragItemContext source, Item newItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B2A token=0x6012B2A RVA=0x11809F0");
    }

    [Token(Token = "0x6012B2B")]
    [Address(RVA = "0x1180AF0", Offset = "0x117F4F0", VA = "0x181180AF0", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B2B token=0x6012B2B RVA=0x1180AF0");
    }

    [Token(Token = "0x6012B2C")]
    [Address(RVA = "0x1180B30", Offset = "0x117F530", VA = "0x181180B30")]
    public bool CanAccept(Slot slot, ItemController itemController, out OperationResult operation, bool simulate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B2C token=0x6012B2C RVA=0x1180B30");
    }

    [Token(Token = "0x6012B2D")]
    [Address(RVA = "0x1181020", Offset = "0x117FA20", VA = "0x181181020", Slot = "18")]
    public override bool IsDropAvailable(DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B2D token=0x6012B2D RVA=0x1181020");
    }

    [Token(Token = "0x6012B2E")]
    [Address(RVA = "0x1181040", Offset = "0x117FA40", VA = "0x181181040", Slot = "24")]
    public override void CloseDependentWindows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B2E token=0x6012B2E RVA=0x1181040");
    }

    [Token(Token = "0x6012B2F")]
    [Address(RVA = "0x1181120", Offset = "0x117FB20", VA = "0x181181120")]
    public void SetPosition(Vector2 globalPosition, Vector2 itemPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B2F token=0x6012B2F RVA=0x1181120");
    }

    [Token(Token = "0x6012B30")]
    [Address(RVA = "0x1181130", Offset = "0x117FB30", VA = "0x181181130", Slot = "23")]
    public override void UpdateView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B30 token=0x6012B30 RVA=0x1181130");
    }

    [Token(Token = "0x6012B31")]
    [Address(RVA = "0x1181150", Offset = "0x117FB50", VA = "0x181181150", Slot = "20")]
    public override void DragStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B31 token=0x6012B31 RVA=0x1181150");
    }

    [Token(Token = "0x6012B32")]
    [Address(RVA = "0x1181170", Offset = "0x117FB70", VA = "0x181181170", Slot = "21")]
    public override void DragCancelled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B32 token=0x6012B32 RVA=0x1181170");
    }

    [Token(Token = "0x6012B33")]
    [Address(RVA = "0x11811B0", Offset = "0x117FBB0", VA = "0x1811811B0", Slot = "22")]
    public override void CheckAccept(DragItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B33 token=0x6012B33 RVA=0x11811B0");
    }

    [Token(Token = "0x6012B34")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    protected override void InventoryErrorHandler(InventoryError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B34 token=0x6012B34 RVA=0x6C2000");
    }

    [Token(Token = "0x6012B35")]
    [Address(RVA = "0x11811D0", Offset = "0x117FBD0", VA = "0x1811811D0")]
    [CompilerGenerated]
    private Option _003CCanAccept_003Eg__CheckAction_007C24_0(Slot targetSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012B35 token=0x6012B35 RVA=0x11811D0");
    }
}
