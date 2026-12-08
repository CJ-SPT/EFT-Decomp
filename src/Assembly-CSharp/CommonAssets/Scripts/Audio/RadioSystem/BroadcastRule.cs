// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Audio.RadioSystem;

[Serializable]
[Token(Token = "0x2001611")]
[CreateAssetMenu(menuName = "Scriptable objects/Audio/BroadcastRule", fileName = "BroadcastRule")]
public class BroadcastRule : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x2001612")]
    public class CrossfadeDurationByType : SerializableEnumDictionary<EBroadcastItemType, float>
    {
        [Token(Token = "0x6008E08")]
        [Address(RVA = "0x247BC10", Offset = "0x247A610", VA = "0x18247BC10")]
        public CrossfadeDurationByType()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E08 token=0x6008E08 RVA=0x247BC10");
        }
    }

    [Token(Token = "0x4008477")]
    [FieldOffset(Offset = "0x18")]
    public int broadcastItemsCount;

    [Token(Token = "0x4008478")]
    [FieldOffset(Offset = "0x1C")]
    public Vector2 tracksBeforeJingle;

    [Token(Token = "0x4008479")]
    [FieldOffset(Offset = "0x24")]
    public Vector2 adsAfterTracks;

    [Token(Token = "0x400847A")]
    [FieldOffset(Offset = "0x2C")]
    public Vector2 showAfterTracks;

    [Token(Token = "0x400847B")]
    [FieldOffset(Offset = "0x34")]
    public Vector2 showsCount;

    [Token(Token = "0x400847C")]
    [FieldOffset(Offset = "0x3C")]
    public bool includeShow;

    [Token(Token = "0x400847D")]
    [FieldOffset(Offset = "0x3D")]
    public bool restartBroadcastAfterFinished;

    [Token(Token = "0x400847E")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private CrossfadeDurationByType _crossFadeDurationByType;

    [Token(Token = "0x6008E06")]
    [Address(RVA = "0x247B950", Offset = "0x247A350", VA = "0x18247B950")]
    public float GetCrossfadeDuration(EBroadcastItemType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E06 token=0x6008E06 RVA=0x247B950");
    }

    [Token(Token = "0x6008E07")]
    [Address(RVA = "0x247BA00", Offset = "0x247A400", VA = "0x18247BA00")]
    public BroadcastRule()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E07 token=0x6008E07 RVA=0x247BA00");
    }
}
