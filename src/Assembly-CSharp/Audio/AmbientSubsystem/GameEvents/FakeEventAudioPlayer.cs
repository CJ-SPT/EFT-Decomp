// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Audio.AmbientSubsystem.GameEvents;

[Token(Token = "0x2001296")]
public class FakeEventAudioPlayer : IGameEventAudioPlayer
{
    [Token(Token = "0x40070F7")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly bool IsRunning__BackingField;

    [Token(Token = "0x17001264")]
    public bool IsRunning
    {
        [Token(Token = "0x6007985")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007985 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsRunning__BackingField;
        }
    }

    [Token(Token = "0x6007984")]
    [Address(RVA = "0x2258CB0", Offset = "0x22576B0", VA = "0x182258CB0")]
    public FakeEventAudioPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007984 token=0x6007984 RVA=0x2258CB0");
    }

    [Token(Token = "0x6007986")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007986 token=0x6007986 RVA=0x6C2000");
    }

    [Token(Token = "0x6007987")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007987 token=0x6007987 RVA=0x6C2000");
    }
}
