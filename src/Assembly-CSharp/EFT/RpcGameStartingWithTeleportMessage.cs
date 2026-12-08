// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016ED")]
public sealed class RpcGameStartingWithTeleportMessage : ISerializableMessage
{
    [Token(Token = "0x4008907")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Vector3 Position__BackingField;

    [Token(Token = "0x4008908")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private int ExfiltrationId__BackingField;

    [Token(Token = "0x4008909")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string EntryPoint__BackingField;

    [Token(Token = "0x17001643")]
    public Vector3 Position
    {
        [Token(Token = "0x6009564")]
        [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009564 token=0x6009564 RVA=0xBDCA10"); }
        [Token(Token = "0x6009565")]
        [Address(RVA = "0x8220F0", Offset = "0x820AF0", VA = "0x1808220F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009565 token=0x6009565 RVA=0x8220F0"); }
    }

    [Token(Token = "0x17001644")]
    public int ExfiltrationId
    {
        [Token(Token = "0x6009566")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009566 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExfiltrationId__BackingField;
        }
        [Token(Token = "0x6009567")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009567 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExfiltrationId__BackingField = value;
        }
    }

    [Token(Token = "0x17001645")]
    public string EntryPoint
    {
        [Token(Token = "0x6009568")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009568 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EntryPoint__BackingField;
        }
        [Token(Token = "0x6009569")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009569 token=0x6009569 RVA=0x710A20"); }
    }

    [Token(Token = "0x600956A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcGameStartingWithTeleportMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600956A token=0x600956A RVA=0x6C2000");
    }

    [Token(Token = "0x600956B")]
    [Address(RVA = "0x24F5F40", Offset = "0x24F4940", VA = "0x1824F5F40")]
    public RpcGameStartingWithTeleportMessage(Vector3 position, int exfiltrationId, string entryPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600956B token=0x600956B RVA=0x24F5F40");
    }

    [Token(Token = "0x600956C")]
    [Address(RVA = "0x24F5FB0", Offset = "0x24F49B0", VA = "0x1824F5FB0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600956C token=0x600956C RVA=0x24F5FB0");
    }

    [Token(Token = "0x600956D")]
    [Address(RVA = "0x24F60B0", Offset = "0x24F4AB0", VA = "0x1824F60B0", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600956D token=0x600956D RVA=0x24F60B0");
    }
}
