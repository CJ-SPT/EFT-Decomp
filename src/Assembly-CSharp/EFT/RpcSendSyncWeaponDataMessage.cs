// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016FC")]
public sealed class RpcSendSyncWeaponDataMessage : ISerializableMessage
{
    [Token(Token = "0x4008925")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ItemDescriptor WeaponDescriptor__BackingField;

    [Token(Token = "0x1700165F")]
    public ItemDescriptor WeaponDescriptor
    {
        [Token(Token = "0x60095D3")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095D3 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponDescriptor__BackingField;
        }
        [Token(Token = "0x60095D4")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095D4 token=0x60095D4 RVA=0x700780"); }
    }

    [Token(Token = "0x60095D5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcSendSyncWeaponDataMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095D5 token=0x60095D5 RVA=0x6C2000");
    }

    [Token(Token = "0x60095D6")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public RpcSendSyncWeaponDataMessage(ItemDescriptor weaponDescriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095D6 token=0x60095D6 RVA=0x700780");
    }

    [Token(Token = "0x60095D7")]
    [Address(RVA = "0x24F7390", Offset = "0x24F5D90", VA = "0x1824F7390", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095D7 token=0x60095D7 RVA=0x24F7390");
    }

    [Token(Token = "0x60095D8")]
    [Address(RVA = "0x24F7400", Offset = "0x24F5E00", VA = "0x1824F7400", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095D8 token=0x60095D8 RVA=0x24F7400");
    }
}
