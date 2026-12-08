// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029EE")]
public sealed class SpectatorBlindnessState
{
    [Token(Token = "0x400E7E9")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private SpectatorBlindnessCommandMessage.BurnEyesEntry[] Burns__BackingField;

    [Token(Token = "0x400E7EA")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private SpectatorBlindnessCommandMessage.StunEntry[] Stuns__BackingField;

    [Token(Token = "0x400E7EB")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float ReceivedTime__BackingField;

    [Token(Token = "0x170027A9")]
    public SpectatorBlindnessCommandMessage.BurnEyesEntry[] Burns
    {
        [Token(Token = "0x6010597")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010597 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Burns__BackingField;
        }
        [Token(Token = "0x6010598")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010598 token=0x6010598 RVA=0x700780"); }
    }

    [Token(Token = "0x170027AA")]
    public SpectatorBlindnessCommandMessage.StunEntry[] Stuns
    {
        [Token(Token = "0x6010599")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010599 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Stuns__BackingField;
        }
        [Token(Token = "0x601059A")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601059A token=0x601059A RVA=0x759C30"); }
    }

    [Token(Token = "0x170027AB")]
    public float ReceivedTime
    {
        [Token(Token = "0x601059B")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601059B nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReceivedTime__BackingField;
        }
        [Token(Token = "0x601059C")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601059C nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReceivedTime__BackingField = value;
        }
    }

    [Token(Token = "0x601059D")]
    [Address(RVA = "0xF156B0", Offset = "0xF140B0", VA = "0x180F156B0")]
    public void Update(SpectatorBlindnessCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601059D token=0x601059D RVA=0xF156B0");
    }

    [Token(Token = "0x601059E")]
    [Address(RVA = "0xF158B0", Offset = "0xF142B0", VA = "0x180F158B0")]
    public SpectatorBlindnessState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601059E token=0x601059E RVA=0xF158B0");
    }
}
