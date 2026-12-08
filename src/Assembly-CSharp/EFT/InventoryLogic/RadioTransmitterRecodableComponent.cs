// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DA1")]
public sealed class RadioTransmitterRecodableComponent : RecodableComponent
{
    [Token(Token = "0x400F53C")]
    private const string BLOCKED = "RadioTransmitter/AttributeValues/Blocked";

    [Token(Token = "0x400F53D")]
    [FieldOffset(Offset = "0x30")]
    private RadioTransmitterStatus _status;

    [Token(Token = "0x400F53E")]
    [FieldOffset(Offset = "0x38")]
    private RadioTransmitterHandler _handler;

    [Token(Token = "0x400F53F")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<bool> m_OnRadioTransmitterStateChanged;

    [Token(Token = "0x400F540")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<RadioTransmitterStatus> m_OnRadioTransmitterStatusChanged;

    [Token(Token = "0x17002BA5")]
    public RadioTransmitterStatus Status
    {
        [Token(Token = "0x60119B6")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x060119B6 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._status;
        }
    }

    [Token(Token = "0x17002BA6")]
    public RadioTransmitterHandler Handler
    {
        [Token(Token = "0x60119B7")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060119B7 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handler;
        }
    }

    [Token(Token = "0x1400039C")]
    public event Action<bool> OnRadioTransmitterStateChanged
    {
        [Token(Token = "0x60119B8")]
        [Address(RVA = "0x1072060", Offset = "0x1070A60", VA = "0x181072060")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119B8 token=0x60119B8 RVA=0x1072060"); }
        [Token(Token = "0x60119B9")]
        [Address(RVA = "0x1072170", Offset = "0x1070B70", VA = "0x181072170")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119B9 token=0x60119B9 RVA=0x1072170"); }
    }

    [Token(Token = "0x1400039D")]
    public event Action<RadioTransmitterStatus> OnRadioTransmitterStatusChanged
    {
        [Token(Token = "0x60119BA")]
        [Address(RVA = "0x1072280", Offset = "0x1070C80", VA = "0x181072280")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119BA token=0x60119BA RVA=0x1072280"); }
        [Token(Token = "0x60119BB")]
        [Address(RVA = "0x1072390", Offset = "0x1070D90", VA = "0x181072390")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119BB token=0x60119BB RVA=0x1072390"); }
    }

    [Token(Token = "0x60119BC")]
    [Address(RVA = "0x10724A0", Offset = "0x1070EA0", VA = "0x1810724A0")]
    public RadioTransmitterRecodableComponent(Item item, IRecodableItemTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119BC token=0x60119BC RVA=0x10724A0");
    }

    [Token(Token = "0x60119BD")]
    [Address(RVA = "0x1072580", Offset = "0x1070F80", VA = "0x181072580", Slot = "7")]
    public override void SetEncoded(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119BD token=0x60119BD RVA=0x1072580");
    }

    [Token(Token = "0x60119BE")]
    [Address(RVA = "0x10725F0", Offset = "0x1070FF0", VA = "0x1810725F0")]
    public void SetStatus(RadioTransmitterStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119BE token=0x60119BE RVA=0x10725F0");
    }

    [Token(Token = "0x60119BF")]
    [Address(RVA = "0x1072610", Offset = "0x1071010", VA = "0x181072610")]
    public void InitializeHandler(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119BF token=0x60119BF RVA=0x1072610");
    }

    [Token(Token = "0x60119C0")]
    [Address(RVA = "0x1072730", Offset = "0x1071130", VA = "0x181072730", Slot = "6")]
    protected override string GetAttributeValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060119C0 token=0x60119C0 RVA=0x1072730");
    }
}
