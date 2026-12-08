// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032A9")]
public class HeadphonesUpdateEvent : BaseEvent
{
    [Token(Token = "0x40105AB")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private HeadphonesTemplate Template__BackingField;

    [Token(Token = "0x17003151")]
    public HeadphonesTemplate Template
    {
        [Token(Token = "0x601333F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601333F nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Template__BackingField;
        }
        [Token(Token = "0x6013340")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013340 token=0x6013340 RVA=0x759C30"); }
    }

    [Token(Token = "0x6013341")]
    [Address(RVA = "0x121D1C0", Offset = "0x121BBC0", VA = "0x18121D1C0")]
    public void Invoke(HeadphonesTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013341 token=0x6013341 RVA=0x121D1C0");
    }

    [Token(Token = "0x6013342")]
    [Address(RVA = "0xA46840", Offset = "0xA45240", VA = "0x180A46840", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013342 token=0x6013342 RVA=0xA46840");
    }

    [Token(Token = "0x6013343")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HeadphonesUpdateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013343 token=0x6013343 RVA=0x6C2000");
    }
}
