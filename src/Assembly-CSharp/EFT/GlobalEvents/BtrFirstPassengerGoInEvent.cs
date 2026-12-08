// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003285")]
public class BtrFirstPassengerGoInEvent : BaseEvent
{
    [Token(Token = "0x4010570")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EPlayerSide PlayerSide__BackingField;

    [Token(Token = "0x1700313B")]
    public EPlayerSide PlayerSide
    {
        [Token(Token = "0x60132AB")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060132AB nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerSide__BackingField;
        }
        [Token(Token = "0x60132AC")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060132AC nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerSide__BackingField = value;
        }
    }

    [Token(Token = "0x60132AD")]
    [Address(RVA = "0x121E840", Offset = "0x121D240", VA = "0x18121E840")]
    public void Invoke(EPlayerSide playerSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132AD token=0x60132AD RVA=0x121E840");
    }

    [Token(Token = "0x60132AE")]
    [Address(RVA = "0x121E910", Offset = "0x121D310", VA = "0x18121E910", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132AE token=0x60132AE RVA=0x121E910");
    }

    [Token(Token = "0x60132AF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BtrFirstPassengerGoInEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132AF token=0x60132AF RVA=0x6C2000");
    }
}
