// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.HealthSystem;

[Token(Token = "0x2002C8A")]
public class SimpleBuffDescription
{
    [Token(Token = "0x400F261")]
    [FieldOffset(Offset = "0x10")]
    public string Text;

    [Token(Token = "0x17002A89")]
    public virtual string NameDisplay
    {
        [Token(Token = "0x601155D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x0601155D nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Text;
        }
    }

    [Token(Token = "0x17002A8A")]
    public virtual int TimeLeft
    {
        [Token(Token = "0x601155E")]
        [Address(RVA = "0x1034BB0", Offset = "0x10335B0", VA = "0x181034BB0", Slot = "5")]
        get
        {
            // Reimplemented token=0x0601155E nativeRVA=0x1034BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 2147483647;
        }
    }

    [Token(Token = "0x17002A8B")]
    public virtual string TimeLeftDisplay
    {
        [Token(Token = "0x601155F")]
        [Address(RVA = "0xB5A720", Offset = "0xB59120", VA = "0x180B5A720", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601155F token=0x601155F RVA=0xB5A720"); }
    }

    [Token(Token = "0x17002A8C")]
    public virtual string TimeLeftApproximatelyDisplay
    {
        [Token(Token = "0x6011560")]
        [Address(RVA = "0xB5A720", Offset = "0xB59120", VA = "0x180B5A720", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011560 token=0x6011560 RVA=0xB5A720"); }
    }

    [Token(Token = "0x601155C")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public SimpleBuffDescription(string effectName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601155C token=0x601155C RVA=0x700780");
    }
}
