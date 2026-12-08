// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.Data;
using Il2CppDummyDll;

namespace Audio.QueueSpeakerSystem;

[Token(Token = "0x2001111")]
public class QueueSpeakerBase : IQueueSpeaker, IDisposable
{
    [Token(Token = "0x40068C2")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool IsPlaying__BackingField;

    [Token(Token = "0x1700110F")]
    public virtual bool IsPlaying
    {
        [Token(Token = "0x6007083")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007083 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPlaying__BackingField;
        }
        [Token(Token = "0x6007084")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007084 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPlaying__BackingField = value;
        }
    }

    [Token(Token = "0x6007085")]
    [Address(RVA = "0x21C68C0", Offset = "0x21C52C0", VA = "0x1821C68C0", Slot = "5")]
    public void Play(SoundBankWithSettings bank, bool stereo = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007085 token=0x6007085 RVA=0x21C68C0");
    }

    [Token(Token = "0x6007086")]
    [Address(RVA = "0xBABFD0", Offset = "0xBAA9D0", VA = "0x180BABFD0", Slot = "6")]
    public void ManualUpdate(float dt = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007086 token=0x6007086 RVA=0xBABFD0");
    }

    [Token(Token = "0x6007087")]
    [Address(RVA = "0x21C68F0", Offset = "0x21C52F0", VA = "0x1821C68F0", Slot = "7")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007087 token=0x6007087 RVA=0x21C68F0");
    }

    [Token(Token = "0x6007088")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    protected virtual void OnPlay(SoundBankWithSettings bank, bool stereo = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007088 token=0x6007088 RVA=0x6C2000");
    }

    [Token(Token = "0x6007089")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    protected virtual void OnUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007089 token=0x6007089 RVA=0x6C2000");
    }

    [Token(Token = "0x600708A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected virtual void OnStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600708A token=0x600708A RVA=0x6C2000");
    }

    [Token(Token = "0x600708B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600708B token=0x600708B RVA=0x6C2000");
    }

    [Token(Token = "0x600708C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public QueueSpeakerBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600708C token=0x600708C RVA=0x6C2000");
    }
}
