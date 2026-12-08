// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using CommonAssets.Scripts.Cutscenes.Client.Audio;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Timeline;

namespace CommonAssets.Scripts.Cutscenes;

[Serializable]
[Token(Token = "0x200159E")]
public struct MapTimelineData
{
    [Token(Token = "0x40082CE")]
    [FieldOffset(Offset = "0x0")]
    public string cutsceneId;

    [Token(Token = "0x40082CF")]
    [FieldOffset(Offset = "0x8")]
    public string sceneName;

    [Token(Token = "0x40082D0")]
    [FieldOffset(Offset = "0x10")]
    public float timelineDuration;

    [Token(Token = "0x40082D1")]
    [FieldOffset(Offset = "0x18")]
    public string[] startActionsId;

    [Token(Token = "0x40082D2")]
    [FieldOffset(Offset = "0x20")]
    public string[] endActionsId;

    [Token(Token = "0x40082D3")]
    [FieldOffset(Offset = "0x28")]
    public bool canSkip;

    [Token(Token = "0x40082D4")]
    [FieldOffset(Offset = "0x29")]
    public bool hasSubtitles;

    [Token(Token = "0x40082D5")]
    [FieldOffset(Offset = "0x30")]
    public string subtitleId;

    [Token(Token = "0x40082D6")]
    [FieldOffset(Offset = "0x38")]
    public TimelineAsset timeline;

    [Token(Token = "0x40082D7")]
    [FieldOffset(Offset = "0x40")]
    public List<string> timelineObjectsName;

    [Token(Token = "0x40082D8")]
    [FieldOffset(Offset = "0x48")]
    public List<GameObject> timelineObjects;

    [Token(Token = "0x40082D9")]
    [FieldOffset(Offset = "0x50")]
    public CutsceneAudioDataSO audioData;
}
