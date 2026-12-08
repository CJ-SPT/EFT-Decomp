// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using EFT;
using EFT.ActiveHeadphones;
using EFT.GlobalEvents;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;

[Token(Token = "0x2000981")]
public sealed class SpectatorAudioController : ISpectatorAudio
{
    [Token(Token = "0x40037C5")]
    private const int INVALID_PLAYER_ID = -1;

    [Token(Token = "0x40037C6")]
    private const int INVALID_ROOM_ID = -1;

    [Token(Token = "0x40037C7")]
    [FieldOffset(Offset = "0x10")]
    private readonly Player _player;

    [Token(Token = "0x40037C8")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _myPlayerRaidId;

    [Token(Token = "0x40037C9")]
    [FieldOffset(Offset = "0x1C")]
    private int _targetPlayerId;

    [Token(Token = "0x40037CA")]
    [FieldOffset(Offset = "0x20")]
    private int _targetRaidId;

    [Token(Token = "0x40037CB")]
    [FieldOffset(Offset = "0x24")]
    private int _overrideRoomId;

    [Token(Token = "0x40037CC")]
    [FieldOffset(Offset = "0x28")]
    private HeadphonesApplyContext? _savedHeadphonesContext;

    [Token(Token = "0x40037CD")]
    [FieldOffset(Offset = "0x40")]
    private bool _acousticReflectionMuted;

    [Token(Token = "0x40037CE")]
    [FieldOffset(Offset = "0x48")]
    private Action _unsubscribe;

    [Token(Token = "0x60044B3")]
    [Address(RVA = "0x1D8C6F0", Offset = "0x1D8B0F0", VA = "0x181D8C6F0")]
    public SpectatorAudioController(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044B3 token=0x60044B3 RVA=0x1D8C6F0");
    }

    [Token(Token = "0x60044B4")]
    [Address(RVA = "0x1D8C770", Offset = "0x1D8B170", VA = "0x181D8C770")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044B4 token=0x60044B4 RVA=0x1D8C770");
    }

    [Token(Token = "0x60044B5")]
    [Address(RVA = "0x1D8CC60", Offset = "0x1D8B660", VA = "0x181D8CC60")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044B5 token=0x60044B5 RVA=0x1D8CC60");
    }

    [Token(Token = "0x60044B6")]
    [Address(RVA = "0x1D8CE30", Offset = "0x1D8B830", VA = "0x181D8CE30", Slot = "4")]
    public void SetMuted(bool muted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044B6 token=0x60044B6 RVA=0x1D8CE30");
    }

    [Token(Token = "0x60044B7")]
    [Address(RVA = "0x1D8CFB0", Offset = "0x1D8B9B0", VA = "0x181D8CFB0", Slot = "5")]
    public void Restore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044B7 token=0x60044B7 RVA=0x1D8CFB0");
    }

    [Token(Token = "0x60044B8")]
    [Address(RVA = "0x1D8D100", Offset = "0x1D8BB00", VA = "0x181D8D100")]
    private void ApplyHeadphonesTemplate(HeadphonesApplyContext headphonesApplyContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044B8 token=0x60044B8 RVA=0x1D8D100");
    }

    [Token(Token = "0x60044B9")]
    [Address(RVA = "0x1D8D2F0", Offset = "0x1D8BCF0", VA = "0x181D8D2F0")]
    private void RestoreHeadphones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044B9 token=0x60044B9 RVA=0x1D8D2F0");
    }

    [Token(Token = "0x60044BA")]
    [Address(RVA = "0x1D8D430", Offset = "0x1D8BE30", VA = "0x181D8D430")]
    private void ApplyAcousticReflectionMute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044BA token=0x60044BA RVA=0x1D8D430");
    }

    [Token(Token = "0x60044BB")]
    [Address(RVA = "0x1D8D480", Offset = "0x1D8BE80", VA = "0x181D8D480")]
    private void ReapplyAcousticReflectionMuteIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044BB token=0x60044BB RVA=0x1D8D480");
    }

    [Token(Token = "0x60044BC")]
    [Address(RVA = "0x1D8D4E0", Offset = "0x1D8BEE0", VA = "0x181D8D4E0")]
    private void RefreshAcousticReflectionFromEnvironment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044BC token=0x60044BC RVA=0x1D8D4E0");
    }

    [Token(Token = "0x60044BD")]
    [Address(RVA = "0x1D8D5B0", Offset = "0x1D8BFB0", VA = "0x181D8D5B0")]
    private void OnStartSpectating(StartSpectatingForTeammateEvent eventFromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044BD token=0x60044BD RVA=0x1D8D5B0");
    }

    [Token(Token = "0x60044BE")]
    [Address(RVA = "0x1D8D5B0", Offset = "0x1D8BFB0", VA = "0x181D8D5B0")]
    private void OnChangeSpectating(ChangeSpectatingTeammateEventFromServer eventFromServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044BE token=0x60044BE RVA=0x1D8D5B0");
    }

    [Token(Token = "0x60044BF")]
    [Address(RVA = "0x1D8D5F0", Offset = "0x1D8BFF0", VA = "0x181D8D5F0")]
    private void OnTargetChanged(LocalSpectatorTargetChangedEvent targetEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044BF token=0x60044BF RVA=0x1D8D5F0");
    }

    [Token(Token = "0x60044C0")]
    [Address(RVA = "0x1D8D630", Offset = "0x1D8C030", VA = "0x181D8D630")]
    private void OnOtherPlayerSpatialRoomChanged(OtherPlayerSpatialRoomChangedEvent roomChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C0 token=0x60044C0 RVA=0x1D8D630");
    }

    [Token(Token = "0x60044C1")]
    [Address(RVA = "0x1D8D6E0", Offset = "0x1D8C0E0", VA = "0x181D8D6E0")]
    private void BeginForTarget(int targetPlayerId, int targetRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C1 token=0x60044C1 RVA=0x1D8D6E0");
    }

    [Token(Token = "0x60044C2")]
    [Address(RVA = "0x1D8D8C0", Offset = "0x1D8C2C0", VA = "0x181D8D8C0")]
    private void ApplyListenerOverride(SpatialAudioSystem spatialAudio, ISpatialAudioRoom room, string source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C2 token=0x60044C2 RVA=0x1D8D8C0");
    }

    [Token(Token = "0x60044C3")]
    [Address(RVA = "0x1D8DA00", Offset = "0x1D8C400", VA = "0x181D8DA00")]
    private void ClearListenerOverride()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C3 token=0x60044C3 RVA=0x1D8DA00");
    }

    [Token(Token = "0x60044C4")]
    [Address(RVA = "0x1D8DB20", Offset = "0x1D8C520", VA = "0x181D8DB20")]
    private EnvironmentType ResolveTargetEnvironment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060044C4 token=0x60044C4 RVA=0x1D8DB20");
    }
}
