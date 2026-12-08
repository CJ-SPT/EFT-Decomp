// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Cutscene;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT.NPC;

[Token(Token = "0x2002306")]
public class Reaction
{
    [Token(Token = "0x400C8BF")]
    [FieldOffset(Offset = "0x10")]
    public string AudioReactionName;

    [Token(Token = "0x400C8C0")]
    [FieldOffset(Offset = "0x18")]
    private List<string> _animationBoolNames;

    [Token(Token = "0x400C8C1")]
    [FieldOffset(Offset = "0x20")]
    private List<string> _animationTriggerNames;

    [Token(Token = "0x400C8C2")]
    [FieldOffset(Offset = "0x28")]
    private NPCGlobalEventsReacting.AnimationInt _animationInt;

    [Token(Token = "0x400C8C3")]
    [FieldOffset(Offset = "0x30")]
    private AnimationTrack _lipSyncData;

    [Token(Token = "0x400C8C4")]
    [FieldOffset(Offset = "0x38")]
    private Action<string> _actionOnEndReaction;

    [Token(Token = "0x400C8C5")]
    [FieldOffset(Offset = "0x40")]
    private bool _animReactionEnded;

    [Token(Token = "0x400C8C6")]
    [FieldOffset(Offset = "0x41")]
    private bool _audioReactionEnded;

    [Token(Token = "0x400C8C7")]
    [FieldOffset(Offset = "0x42")]
    private bool _clearReactionQueue;

    [Token(Token = "0x17001FEC")]
    public List<string> AnimationBoolNames
    {
        [Token(Token = "0x600E016")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600E016 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animationBoolNames;
        }
    }

    [Token(Token = "0x17001FED")]
    public List<string> AnimationTriggerNames
    {
        [Token(Token = "0x600E017")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600E017 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animationTriggerNames;
        }
    }

    [Token(Token = "0x17001FEE")]
    public NPCGlobalEventsReacting.AnimationInt AnimationInt
    {
        [Token(Token = "0x600E018")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600E018 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animationInt;
        }
    }

    [Token(Token = "0x17001FEF")]
    public AnimationTrack LipSyncData
    {
        [Token(Token = "0x600E019")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600E019 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lipSyncData;
        }
    }

    [Token(Token = "0x17001FF0")]
    public bool AnimReactionEnded
    {
        [Token(Token = "0x600E01A")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x0600E01A nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animReactionEnded;
        }
    }

    [Token(Token = "0x17001FF1")]
    public bool AudioReactionEnded
    {
        [Token(Token = "0x600E01B")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140")]
        get
        {
            // Reimplemented token=0x0600E01B nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._audioReactionEnded;
        }
    }

    [Token(Token = "0x17001FF2")]
    public bool ClearReactionQueue
    {
        [Token(Token = "0x600E01C")]
        [Address(RVA = "0xC67430", Offset = "0xC65E30", VA = "0x180C67430")]
        get
        {
            // Reimplemented token=0x0600E01C nativeRVA=0xC67430.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clearReactionQueue;
        }
    }

    [Token(Token = "0x17001FF3")]
    public bool HaveAnyData
    {
        [Token(Token = "0x600E01D")]
        [Address(RVA = "0xC67440", Offset = "0xC65E40", VA = "0x180C67440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E01D token=0x600E01D RVA=0xC67440"); }
    }

    [Token(Token = "0x600E01E")]
    [Address(RVA = "0xC674B0", Offset = "0xC65EB0", VA = "0x180C674B0")]
    public void SetUp(
        Action<string> actionOnEndAnimation,
        List<string> boolNames,
        List<string> triggerNames,
        NPCGlobalEventsReacting.AnimationInt animationInt,
        AnimationTrack data,
        bool clearReactionQueue
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E01E token=0x600E01E RVA=0xC674B0");
    }

    [Token(Token = "0x600E01F")]
    [Address(RVA = "0xC678D0", Offset = "0xC662D0", VA = "0x180C678D0")]
    public bool OnEndAnimReaction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E01F token=0x600E01F RVA=0xC678D0");
    }

    [Token(Token = "0x600E020")]
    [Address(RVA = "0xC67910", Offset = "0xC66310", VA = "0x180C67910")]
    public bool OnEndAudioReaction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E020 token=0x600E020 RVA=0xC67910");
    }

    [Token(Token = "0x600E021")]
    [Address(RVA = "0xC67950", Offset = "0xC66350", VA = "0x180C67950")]
    private bool TryCallActionOnEndReaction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E021 token=0x600E021 RVA=0xC67950");
    }

    [Token(Token = "0x600E022")]
    [Address(RVA = "0xC67990", Offset = "0xC66390", VA = "0x180C67990")]
    public Reaction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E022 token=0x600E022 RVA=0xC67990");
    }
}
