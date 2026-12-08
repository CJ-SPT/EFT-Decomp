// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Customization;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032B6")]
public sealed class PlayerCustomizationChanged : BaseEvent
{
    [Token(Token = "0x40105CA")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private CustomizationSuite Suite__BackingField;

    [Token(Token = "0x17003167")]
    public CustomizationSuite Suite
    {
        [Token(Token = "0x601338D")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601338D nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Suite__BackingField;
        }
        [Token(Token = "0x601338E")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601338E token=0x601338E RVA=0x759C30"); }
    }

    [Token(Token = "0x601338F")]
    [Address(RVA = "0x121D1C0", Offset = "0x121BBC0", VA = "0x18121D1C0")]
    public void Invoke(CustomizationSuite suite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601338F token=0x601338F RVA=0x121D1C0");
    }

    [Token(Token = "0x6013390")]
    [Address(RVA = "0xA46840", Offset = "0xA45240", VA = "0x180A46840", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013390 token=0x6013390 RVA=0xA46840");
    }

    [Token(Token = "0x6013391")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerCustomizationChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013391 token=0x6013391 RVA=0x6C2000");
    }
}
