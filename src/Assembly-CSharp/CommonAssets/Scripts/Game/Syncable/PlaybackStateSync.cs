// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Game.Syncable;

[Token(Token = "0x200157A")]
public class PlaybackStateSync : ISyncAble
{
    [Token(Token = "0x4008233")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private HandlerPlaybackStateBase[] _playbackHandlers;

    [Token(Token = "0x4008234")]
    [FieldOffset(Offset = "0x30")]
    private bool _hasPlaybackSnapshot;

    [Token(Token = "0x4008235")]
    [FieldOffset(Offset = "0x34")]
    private PlaybackSnapshot _playbackSnapshot;

    [Token(Token = "0x4008236")]
    [FieldOffset(Offset = "0x3C")]
    private bool _hasPlayStartAnchor;

    [Token(Token = "0x4008237")]
    [FieldOffset(Offset = "0x40")]
    private float _playStartAuthorityTime;

    [Token(Token = "0x6008B21")]
    [Address(RVA = "0x2423730", Offset = "0x2422130", VA = "0x182423730")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B21 token=0x6008B21 RVA=0x2423730");
    }

    [Token(Token = "0x6008B22")]
    [Address(RVA = "0x24238D0", Offset = "0x24222D0", VA = "0x1824238D0")]
    private void OnHandlerPlaybackChanged(bool isPlaying)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B22 token=0x6008B22 RVA=0x24238D0");
    }

    [Token(Token = "0x6008B23")]
    [Address(RVA = "0x2423940", Offset = "0x2422340", VA = "0x182423940", Slot = "4")]
    public override void Serialize(IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B23 token=0x6008B23 RVA=0x2423940");
    }

    [Token(Token = "0x6008B24")]
    [Address(RVA = "0x2423A00", Offset = "0x2422400", VA = "0x182423A00", Slot = "5")]
    public override void Deserialize(IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B24 token=0x6008B24 RVA=0x2423A00");
    }

    [Token(Token = "0x6008B25")]
    [Address(RVA = "0x2423BF0", Offset = "0x24225F0", VA = "0x182423BF0")]
    private void RestorePlaybackSnapshot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B25 token=0x6008B25 RVA=0x2423BF0");
    }

    [Token(Token = "0x6008B26")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PlaybackStateSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B26 token=0x6008B26 RVA=0x6C3700");
    }
}
