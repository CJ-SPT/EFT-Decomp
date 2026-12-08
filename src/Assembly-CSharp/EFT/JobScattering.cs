// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D59")]
public class JobScattering
{
    [Token(Token = "0x400ABFB")]
    [FieldOffset(Offset = "0x10")]
    private int _countFrames;

    [Token(Token = "0x400ABFC")]
    [FieldOffset(Offset = "0x14")]
    private int _currentFrameCount;

    [Token(Token = "0x400ABFD")]
    [FieldOffset(Offset = "0x18")]
    private bool _autoUpdate;

    [Token(Token = "0x400ABFE")]
    [FieldOffset(Offset = "0x1C")]
    private int _lastFrameNumber;

    [Token(Token = "0x17001CD1")]
    public int CountFrames
    {
        [Token(Token = "0x600C100")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x0600C100 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._countFrames;
        }
    }

    [Token(Token = "0x600C101")]
    [Address(RVA = "0x96A980", Offset = "0x969380", VA = "0x18096A980")]
    public JobScattering(int countFrames, bool autoUpdate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C101 token=0x600C101 RVA=0x96A980");
    }

    [Token(Token = "0x600C102")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    public void SetCountFrames(int countFrames)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C102 token=0x600C102 RVA=0x6C2010");
    }

    [Token(Token = "0x600C103")]
    [Address(RVA = "0x96A990", Offset = "0x969390", VA = "0x18096A990")]
    public void FrameTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C103 token=0x600C103 RVA=0x96A990");
    }

    [Token(Token = "0x600C104")]
    [Address(RVA = "0x96A9B0", Offset = "0x9693B0", VA = "0x18096A9B0")]
    private void AutoFrameTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C104 token=0x600C104 RVA=0x96A9B0");
    }

    [Token(Token = "0x600C105")]
    [Address(RVA = "0x96AA60", Offset = "0x969460", VA = "0x18096AA60")]
    public bool HasTimeCome()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C105 token=0x600C105 RVA=0x96AA60");
    }
}
