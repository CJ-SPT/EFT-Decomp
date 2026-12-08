// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AE6")]
public sealed class PooledBetterSourceHandle : MonoBehaviour
{
    [Token(Token = "0x2000AE7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x40041CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BetterAudio betterAudio;

        [Token(Token = "0x40041CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public PooledBetterSourceHandle _003C_003E4__this;

        [Token(Token = "0x6004CC3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC3 token=0x6004CC3 RVA=0x6C2000");
        }

        [Token(Token = "0x6004CC4")]
        [Address(RVA = "0x1E31270", Offset = "0x1E2FC70", VA = "0x181E31270")]
        internal void _003CRequestRelease_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC4 token=0x6004CC4 RVA=0x1E31270");
        }
    }

    [Token(Token = "0x2000AE8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x40041CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BetterSource source;

        [Token(Token = "0x6004CC5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC5 token=0x6004CC5 RVA=0x6C2000");
        }

        [Token(Token = "0x6004CC6")]
        [Address(RVA = "0x1E312B0", Offset = "0x1E2FCB0", VA = "0x181E312B0")]
        internal void _003CHandleNonPooledSourceRelease_003Eg__DeactivateSource_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC6 token=0x6004CC6 RVA=0x1E312B0");
        }
    }

    [Token(Token = "0x40041C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private BetterSource Source__BackingField;

    [Token(Token = "0x40041C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ISourceReleaseListener SourceListener__BackingField;

    [Token(Token = "0x40041C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public bool IsHotResident;

    [Token(Token = "0x40041C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x31")]
    public bool StopPending;

    [Token(Token = "0x40041C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public uint Generation;

    [Token(Token = "0x17000BEF")]
    public BetterSource Source
    {
        [Token(Token = "0x6004CB6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CB6 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Source__BackingField;
        }
        [Token(Token = "0x6004CB7")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CB7 token=0x6004CB7 RVA=0x710A20"); }
    }

    [Token(Token = "0x17000BF0")]
    private ISourceReleaseListener SourceListener
    {
        [Token(Token = "0x6004CB8")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004CB8 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SourceListener__BackingField;
        }
        [Token(Token = "0x6004CB9")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CB9 token=0x6004CB9 RVA=0x7246B0"); }
    }

    [Token(Token = "0x6004CBA")]
    [Address(RVA = "0x1E30750", Offset = "0x1E2F150", VA = "0x181E30750")]
    public void Init(BetterSource source, [Optional] ISourceReleaseListener sourceListener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CBA token=0x6004CBA RVA=0x1E30750");
    }

    [Token(Token = "0x6004CBB")]
    [Address(RVA = "0x1E30950", Offset = "0x1E2F350", VA = "0x181E30950")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CBB token=0x6004CBB RVA=0x1E30950");
    }

    [Token(Token = "0x6004CBC")]
    [Address(RVA = "0x1E30A90", Offset = "0x1E2F490", VA = "0x181E30A90")]
    public void OnBorrow(bool needUpdate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CBC token=0x6004CBC RVA=0x1E30A90");
    }

    [Token(Token = "0x6004CBD")]
    [Address(RVA = "0x1E30AA0", Offset = "0x1E2F4A0", VA = "0x181E30AA0")]
    public void RequestRelease(float stopFadeSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CBD token=0x6004CBD RVA=0x1E30AA0");
    }

    [Token(Token = "0x6004CBE")]
    [Address(RVA = "0x1E30D00", Offset = "0x1E2F700", VA = "0x181E30D00")]
    private void SourceReleaseRequestedHandler(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CBE token=0x6004CBE RVA=0x1E30D00");
    }

    [Token(Token = "0x6004CBF")]
    [Address(RVA = "0x1E30F50", Offset = "0x1E2F950", VA = "0x181E30F50")]
    private void HandleNonPooledSourceRelease(BetterSource source, float fadeSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CBF token=0x6004CBF RVA=0x1E30F50");
    }

    [Token(Token = "0x6004CC0")]
    [Address(RVA = "0x1E310E0", Offset = "0x1E2FAE0", VA = "0x181E310E0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC0 token=0x6004CC0 RVA=0x1E310E0");
    }

    [Token(Token = "0x6004CC1")]
    [Address(RVA = "0x1E31220", Offset = "0x1E2FC20", VA = "0x181E31220")]
    public void NotifyReleased()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC1 token=0x6004CC1 RVA=0x1E31220");
    }

    [Token(Token = "0x6004CC2")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PooledBetterSourceHandle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004CC2 token=0x6004CC2 RVA=0x6C3700");
    }
}
