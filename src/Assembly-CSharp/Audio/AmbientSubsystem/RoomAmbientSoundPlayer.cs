// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Serializable]
[Token(Token = "0x200124C")]
public class RoomAmbientSoundPlayer : ISoundPlayer
{
    [Token(Token = "0x4006F9D")]
    [FieldOffset(Offset = "0x10")]
    private readonly RoomAmbientData _ambientData;

    [Token(Token = "0x4006F9E")]
    [FieldOffset(Offset = "0x18")]
    private BetterSource _source;

    [Token(Token = "0x4006F9F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_Stopped;

    [Token(Token = "0x4006FA0")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_Played;

    [Token(Token = "0x4006FA1")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_StartPlay;

    [Token(Token = "0x4006FA2")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool IsPlaying__BackingField;

    [Token(Token = "0x17001233")]
    public Vector3 Position
    {
        [Token(Token = "0x60077FE")]
        [Address(RVA = "0x2241160", Offset = "0x223FB60", VA = "0x182241160", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077FE token=0x60077FE RVA=0x2241160"); }
        [Token(Token = "0x60077FF")]
        [Address(RVA = "0x22411A0", Offset = "0x223FBA0", VA = "0x1822411A0", Slot = "11")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077FF token=0x60077FF RVA=0x22411A0"); }
    }

    [Token(Token = "0x17001234")]
    public bool IsPlaying
    {
        [Token(Token = "0x6007800")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007800 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPlaying__BackingField;
        }
        [Token(Token = "0x6007801")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007801 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPlaying__BackingField = value;
        }
    }

    [Token(Token = "0x14000145")]
    public event Action Stopped
    {
        [Token(Token = "0x60077F8")]
        [Address(RVA = "0x2240BC0", Offset = "0x223F5C0", VA = "0x182240BC0", Slot = "4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F8 token=0x60077F8 RVA=0x2240BC0"); }
        [Token(Token = "0x60077F9")]
        [Address(RVA = "0x2240CB0", Offset = "0x223F6B0", VA = "0x182240CB0", Slot = "5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F9 token=0x60077F9 RVA=0x2240CB0"); }
    }

    [Token(Token = "0x14000146")]
    public event Action Played
    {
        [Token(Token = "0x60077FA")]
        [Address(RVA = "0x2240DA0", Offset = "0x223F7A0", VA = "0x182240DA0", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077FA token=0x60077FA RVA=0x2240DA0"); }
        [Token(Token = "0x60077FB")]
        [Address(RVA = "0x2240E90", Offset = "0x223F890", VA = "0x182240E90", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077FB token=0x60077FB RVA=0x2240E90"); }
    }

    [Token(Token = "0x14000147")]
    public event Action StartPlay
    {
        [Token(Token = "0x60077FC")]
        [Address(RVA = "0x2240F80", Offset = "0x223F980", VA = "0x182240F80", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077FC token=0x60077FC RVA=0x2240F80"); }
        [Token(Token = "0x60077FD")]
        [Address(RVA = "0x2241070", Offset = "0x223FA70", VA = "0x182241070", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077FD token=0x60077FD RVA=0x2241070"); }
    }

    [Token(Token = "0x60077F7")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public RoomAmbientSoundPlayer(RoomAmbientData ambientData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077F7 token=0x60077F7 RVA=0x700780");
    }

    [Token(Token = "0x6007802")]
    [Address(RVA = "0x22411E0", Offset = "0x223FBE0", VA = "0x1822411E0", Slot = "13")]
    public void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007802 token=0x6007802 RVA=0x22411E0");
    }

    [Token(Token = "0x6007803")]
    [Address(RVA = "0x2241790", Offset = "0x2240190", VA = "0x182241790", Slot = "14")]
    public void Stop(bool immediate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007803 token=0x6007803 RVA=0x2241790");
    }

    [Token(Token = "0x6007804")]
    [Address(RVA = "0x22419C0", Offset = "0x22403C0", VA = "0x1822419C0", Slot = "15")]
    public void FadeIn(float fadeInSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007804 token=0x6007804 RVA=0x22419C0");
    }

    [Token(Token = "0x6007805")]
    [Address(RVA = "0x2241AC0", Offset = "0x22404C0", VA = "0x182241AC0", Slot = "16")]
    public void FadeOut(float fadeOutSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007805 token=0x6007805 RVA=0x2241AC0");
    }

    [Token(Token = "0x6007806")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "17")]
    public void SetMute(bool muted, bool useFading = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007806 token=0x6007806 RVA=0x6C2000");
    }

    [Token(Token = "0x6007807")]
    [Address(RVA = "0x2241C10", Offset = "0x2240610", VA = "0x182241C10")]
    private void TryReleaseSourceIfNotNull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007807 token=0x6007807 RVA=0x2241C10");
    }
}
