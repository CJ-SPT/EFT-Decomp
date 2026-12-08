// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016F9")]
public sealed class RpcSuccessAirdropFlareEventMessage : ISerializableMessage
{
    [Token(Token = "0x4008921")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool CanSendAirdrop__BackingField;

    [Token(Token = "0x1700165D")]
    public bool CanSendAirdrop
    {
        [Token(Token = "0x60095C7")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095C7 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanSendAirdrop__BackingField;
        }
        [Token(Token = "0x60095C8")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060095C8 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanSendAirdrop__BackingField = value;
        }
    }

    [Token(Token = "0x60095C9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcSuccessAirdropFlareEventMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095C9 token=0x60095C9 RVA=0x6C2000");
    }

    [Token(Token = "0x60095CA")]
    [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
    public RpcSuccessAirdropFlareEventMessage(bool canSendAirdrop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095CA token=0x60095CA RVA=0x805040");
    }

    [Token(Token = "0x60095CB")]
    [Address(RVA = "0xF0B6A0", Offset = "0xF0A0A0", VA = "0x180F0B6A0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095CB token=0x60095CB RVA=0xF0B6A0");
    }

    [Token(Token = "0x60095CC")]
    [Address(RVA = "0xF0B720", Offset = "0xF0A120", VA = "0x180F0B720", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095CC token=0x60095CC RVA=0xF0B720");
    }
}
