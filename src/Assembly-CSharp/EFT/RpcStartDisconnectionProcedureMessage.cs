// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016F7")]
public sealed class RpcStartDisconnectionProcedureMessage : ISerializableMessage
{
    [Token(Token = "0x400891E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private int DisconnectionCode__BackingField;

    [Token(Token = "0x400891F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string AdditionalInfo__BackingField;

    [Token(Token = "0x4008920")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private string TechnicalMessage__BackingField;

    [Token(Token = "0x1700165A")]
    public int DisconnectionCode
    {
        [Token(Token = "0x60095BA")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095BA nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DisconnectionCode__BackingField;
        }
        [Token(Token = "0x60095BB")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060095BB nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DisconnectionCode__BackingField = value;
        }
    }

    [Token(Token = "0x1700165B")]
    public string AdditionalInfo
    {
        [Token(Token = "0x60095BC")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095BC nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AdditionalInfo__BackingField;
        }
        [Token(Token = "0x60095BD")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095BD token=0x60095BD RVA=0x759C30"); }
    }

    [Token(Token = "0x1700165C")]
    public string TechnicalMessage
    {
        [Token(Token = "0x60095BE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095BE nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TechnicalMessage__BackingField;
        }
        [Token(Token = "0x60095BF")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095BF token=0x60095BF RVA=0x710A20"); }
    }

    [Token(Token = "0x60095C0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcStartDisconnectionProcedureMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095C0 token=0x60095C0 RVA=0x6C2000");
    }

    [Token(Token = "0x60095C1")]
    [Address(RVA = "0x7B29A0", Offset = "0x7B13A0", VA = "0x1807B29A0")]
    public RpcStartDisconnectionProcedureMessage(int disconnectionCode, string additionalInfo, string technicalMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095C1 token=0x60095C1 RVA=0x7B29A0");
    }

    [Token(Token = "0x60095C2")]
    [Address(RVA = "0x24F6F70", Offset = "0x24F5970", VA = "0x1824F6F70", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095C2 token=0x60095C2 RVA=0x24F6F70");
    }

    [Token(Token = "0x60095C3")]
    [Address(RVA = "0x24F7010", Offset = "0x24F5A10", VA = "0x1824F7010", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095C3 token=0x60095C3 RVA=0x24F7010");
    }
}
