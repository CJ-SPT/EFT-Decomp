// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Timeline;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015B6")]
public class CutsceneActionManageTimelineAssetsByExistQuest : CutsceneBaseAction
{
    [Token(Token = "0x40082FF")]
    [FieldOffset(Offset = "0x40")]
    public TimelineAsset timelineAsset;

    [Token(Token = "0x4008300")]
    [FieldOffset(Offset = "0x48")]
    public List<ManageAssetsByQuestId> variantsByQuestManage;

    [Token(Token = "0x4008301")]
    [FieldOffset(Offset = "0x50")]
    public int defaultVariantIndex;

    [Token(Token = "0x6008C3A")]
    [Address(RVA = "0x2439290", Offset = "0x2437C90", VA = "0x182439290", Slot = "4")]
    public override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C3A token=0x6008C3A RVA=0x2439290");
    }

    [Token(Token = "0x6008C3B")]
    [Address(RVA = "0x2439910", Offset = "0x2438310", VA = "0x182439910")]
    private ManageAssetsByQuestId GetManageVariantByQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C3B token=0x6008C3B RVA=0x2439910");
    }

    [Token(Token = "0x6008C3C")]
    [Address(RVA = "0x2439D20", Offset = "0x2438720", VA = "0x182439D20")]
    private void ChangeMuteTrackState(string trackName, bool muteState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C3C token=0x6008C3C RVA=0x2439D20");
    }

    [Token(Token = "0x6008C3D")]
    [Address(RVA = "0x243A5A0", Offset = "0x2438FA0", VA = "0x18243A5A0")]
    private TrackAsset FindChildTrackByName(TrackAsset parentTrack, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C3D token=0x6008C3D RVA=0x243A5A0");
    }

    [Token(Token = "0x6008C3E")]
    [Address(RVA = "0x243A9C0", Offset = "0x24393C0", VA = "0x18243A9C0")]
    private void ChangeActiveObjectState(GameObject objectToChange, bool activeState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C3E token=0x6008C3E RVA=0x243A9C0");
    }

    [Token(Token = "0x6008C3F")]
    [Address(RVA = "0x243ACC0", Offset = "0x24396C0", VA = "0x18243ACC0")]
    public CutsceneActionManageTimelineAssetsByExistQuest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C3F token=0x6008C3F RVA=0x243ACC0");
    }
}
