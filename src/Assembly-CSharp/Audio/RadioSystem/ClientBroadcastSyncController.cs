// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.AudioCulling;
using CommonAssets.Scripts.Audio.RadioSystem;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.RadioSystem;

[Token(Token = "0x200110A")]
public class ClientBroadcastSyncController : IBroadcastDataProvider, IDisposable
{
    [Token(Token = "0x40068AE")]
    [FieldOffset(Offset = "0x10")]
    private readonly IAudioCullingController _cullingController;

    [Token(Token = "0x40068AF")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<ERadioStation, AudioClip> _currentClipByStation;

    [Token(Token = "0x40068B0")]
    [FieldOffset(Offset = "0x20")]
    private readonly Dictionary<ERadioStation, double> _endClipTimeByStation;

    [Token(Token = "0x40068B1")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<ERadioStation, List<IBroadcastPlayer>> _playersByStation;

    [Token(Token = "0x40068B2")]
    [FieldOffset(Offset = "0x30")]
    private readonly ClientBroadcastPlayer[] _allClientBroadcastPlayers;

    [Token(Token = "0x40068B3")]
    [FieldOffset(Offset = "0x38")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x6007063")]
    [Address(RVA = "0x21C3940", Offset = "0x21C2340", VA = "0x1821C3940")]
    public ClientBroadcastSyncController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007063 token=0x6007063 RVA=0x21C3940");
    }

    [Token(Token = "0x6007064")]
    [Address(RVA = "0x21C4370", Offset = "0x21C2D70", VA = "0x1821C4370", Slot = "4")]
    public bool TryGetClipAndBroadcastTime(ERadioStation station, out AudioClip clip, out double broadcastTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007064 token=0x6007064 RVA=0x21C4370");
    }

    [Token(Token = "0x6007065")]
    [Address(RVA = "0x21C45D0", Offset = "0x21C2FD0", VA = "0x1821C45D0")]
    private void BroadcastItemChangedEventHandler(BroadcastItemChangedEvent changedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007065 token=0x6007065 RVA=0x21C45D0");
    }

    [Token(Token = "0x6007066")]
    [Address(RVA = "0x21C49F0", Offset = "0x21C33F0", VA = "0x1821C49F0")]
    private void RadioStationsSyncEventHandler(RadioStationsSyncEvent syncEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007066 token=0x6007066 RVA=0x21C49F0");
    }

    [Token(Token = "0x6007067")]
    [Address(RVA = "0x21C5080", Offset = "0x21C3A80", VA = "0x1821C5080")]
    public void RegisterBroadcastPlayer(IBroadcastPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007067 token=0x6007067 RVA=0x21C5080");
    }

    [Token(Token = "0x6007068")]
    [Address(RVA = "0x21C5260", Offset = "0x21C3C60", VA = "0x1821C5260")]
    public void ChangePlayerStation(IBroadcastPlayer player, ERadioStation newStation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007068 token=0x6007068 RVA=0x21C5260");
    }

    [Token(Token = "0x6007069")]
    [Address(RVA = "0x21C5370", Offset = "0x21C3D70", VA = "0x1821C5370")]
    private void AudibleStateChangedHandler(EAudibleState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007069 token=0x6007069 RVA=0x21C5370");
    }

    [Token(Token = "0x600706A")]
    [Address(RVA = "0x21C54D0", Offset = "0x21C3ED0", VA = "0x1821C54D0")]
    private void SyncPlayerBroadcast(IBroadcastPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600706A token=0x600706A RVA=0x21C54D0");
    }

    [Token(Token = "0x600706B")]
    [Address(RVA = "0x21C5590", Offset = "0x21C3F90", VA = "0x1821C5590", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600706B token=0x600706B RVA=0x21C5590");
    }
}
