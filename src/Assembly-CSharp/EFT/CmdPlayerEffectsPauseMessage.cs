// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016E5")]
public sealed class CmdPlayerEffectsPauseMessage : ISerializableMessage
{
    [Token(Token = "0x40088F7")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string PlayerProfileID__BackingField;

    [Token(Token = "0x40088F8")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsPaused__BackingField;

    [Token(Token = "0x17001633")]
    public string PlayerProfileID
    {
        [Token(Token = "0x6009524")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009524 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerProfileID__BackingField;
        }
        [Token(Token = "0x6009525")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009525 token=0x6009525 RVA=0x700780"); }
    }

    [Token(Token = "0x17001634")]
    public bool IsPaused
    {
        [Token(Token = "0x6009526")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009526 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPaused__BackingField;
        }
        [Token(Token = "0x6009527")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06009527 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPaused__BackingField = value;
        }
    }

    [Token(Token = "0x6009528")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CmdPlayerEffectsPauseMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009528 token=0x6009528 RVA=0x6C2000");
    }

    [Token(Token = "0x6009529")]
    [Address(RVA = "0x9624E0", Offset = "0x960EE0", VA = "0x1809624E0")]
    public CmdPlayerEffectsPauseMessage(string playerProfileID, bool isPaused)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009529 token=0x6009529 RVA=0x9624E0");
    }

    [Token(Token = "0x600952A")]
    [Address(RVA = "0xF0C630", Offset = "0xF0B030", VA = "0x180F0C630", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600952A token=0x600952A RVA=0xF0C630");
    }

    [Token(Token = "0x600952B")]
    [Address(RVA = "0xF0C6C0", Offset = "0xF0B0C0", VA = "0x180F0C6C0", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600952B token=0x600952B RVA=0xF0C6C0");
    }
}
