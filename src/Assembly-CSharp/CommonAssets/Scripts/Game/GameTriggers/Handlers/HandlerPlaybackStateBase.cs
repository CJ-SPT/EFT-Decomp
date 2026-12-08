// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using CommonAssets.Scripts.Game.Syncable;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Game.GameTriggers.Handlers;

[Token(Token = "0x200158C")]
public abstract class HandlerPlaybackStateBase : HandlerStateBase
{
    [Token(Token = "0x17001460")]
    protected virtual bool IsPlaybackActive
    {
        [Token(Token = "0x6008B75")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06008B75 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6008B76")]
    [Address(RVA = "0x2426E20", Offset = "0x2425820", VA = "0x182426E20")]
    public void ApplyPlaybackSnapshot(in PlaybackSnapshot playbackSnapshot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B76 token=0x6008B76 RVA=0x2426E20");
    }

    [Token(Token = "0x6008B77")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    protected virtual void StopPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B77 token=0x6008B77 RVA=0x6C2000");
    }

    [Token(Token = "0x6008B78")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    protected virtual void ApplyPlaybackElapsed(double elapsedSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B78 token=0x6008B78 RVA=0x6C2000");
    }

    [Token(Token = "0x6008B79")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected HandlerPlaybackStateBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B79 token=0x6008B79 RVA=0x6C3700");
    }
}
