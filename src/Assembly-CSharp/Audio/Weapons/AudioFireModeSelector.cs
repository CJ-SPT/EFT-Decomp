// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010D2")]
public class AudioFireModeSelector : IAudioFireModeSelector
{
    [Token(Token = "0x4006796")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private EEmitterFireMode CurrentFireMode__BackingField;

    [Token(Token = "0x4006797")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<EEmitterFireMode> m_FireModeChanged;

    [Token(Token = "0x170010E1")]
    public static IAudioFireModeSelector Default
    {
        [Token(Token = "0x6006EEC")]
        [Address(RVA = "0x21AE360", Offset = "0x21ACD60", VA = "0x1821AE360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EEC token=0x6006EEC RVA=0x21AE360"); }
    }

    [Token(Token = "0x170010E2")]
    public EEmitterFireMode CurrentFireMode
    {
        [Token(Token = "0x6006EED")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006EED nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentFireMode__BackingField;
        }
        [Token(Token = "0x6006EEE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006EEE nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentFireMode__BackingField = value;
        }
    }

    [Token(Token = "0x1400012F")]
    public event Action<EEmitterFireMode> FireModeChanged
    {
        [Token(Token = "0x6006EEF")]
        [Address(RVA = "0x21AE3A0", Offset = "0x21ACDA0", VA = "0x1821AE3A0", Slot = "5")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EEF token=0x6006EEF RVA=0x21AE3A0"); }
        [Token(Token = "0x6006EF0")]
        [Address(RVA = "0x21AE4B0", Offset = "0x21ACEB0", VA = "0x1821AE4B0", Slot = "6")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EF0 token=0x6006EF0 RVA=0x21AE4B0"); }
    }

    [Token(Token = "0x6006EF1")]
    [Address(RVA = "0x21AE5C0", Offset = "0x21ACFC0", VA = "0x1821AE5C0", Slot = "7")]
    public void SetFireMode(EEmitterFireMode fireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EF1 token=0x6006EF1 RVA=0x21AE5C0");
    }

    [Token(Token = "0x6006EF2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AudioFireModeSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EF2 token=0x6006EF2 RVA=0x6C2000");
    }
}
