// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.GlobalEvents;
using EFT.GlobalEvents.ArtilleryShellingEcents;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling.Client;

[Token(Token = "0x2001628")]
public class ArtilleryAlarmLogic : IDisposable
{
    [Serializable]
    [Token(Token = "0x2001629")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4008510")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4008511")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ArtilleryShellingZone, bool> _003C_003E9__16_0;

        [Token(Token = "0x6008E6F")]
        [Address(RVA = "0x2481B70", Offset = "0x2480570", VA = "0x182481B70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E6F token=0x6008E6F RVA=0x2481B70");
        }

        [Token(Token = "0x6008E70")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E70 token=0x6008E70 RVA=0x6C2000");
        }

        [Token(Token = "0x6008E71")]
        [Address(RVA = "0x1C15B50", Offset = "0x1C14550", VA = "0x181C15B50")]
        internal bool _003CReceiveChangeAlertPlayerState_003Eb__16_0(ArtilleryShellingZone x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E71 token=0x6008E71 RVA=0x1C15B50");
        }
    }

    [Token(Token = "0x4008503")]
    private const string ALARM_SIGNAL_PATH = "Audio/item_mobile_phone_vibration_oneshot";

    [Token(Token = "0x4008504")]
    private const int ALARM_SOUND_ROLLOFF = 15;

    [Token(Token = "0x4008505")]
    private const float ALARM_SOUND_VOLUME = 0.3f;

    [Token(Token = "0x4008506")]
    private const string SHELLING_WARNING_MESSAGE_KEY = "ShellingWarningMessage";

    [Token(Token = "0x4008507")]
    private const string SHELLING_BUSY_MESSAGE_KEY = "ShellingBusy";

    [Token(Token = "0x4008508")]
    private const float SHELLING_NOTIFY_HOLD_TIME = 1f;

    [Token(Token = "0x4008509")]
    [FieldOffset(Offset = "0x10")]
    private AudioClip _alarmSound;

    [Token(Token = "0x400850A")]
    [FieldOffset(Offset = "0x18")]
    private ArtilleryShellingControllerClient _shellingController;

    [Token(Token = "0x400850B")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<int, PlayerAlarmStage> _currentPlayersAlarmStages;

    [Token(Token = "0x400850C")]
    [FieldOffset(Offset = "0x28")]
    private float _elapsedAlarmTime;

    [Token(Token = "0x400850D")]
    [FieldOffset(Offset = "0x2C")]
    private float _elapseNotifyTime;

    [Token(Token = "0x400850E")]
    [FieldOffset(Offset = "0x30")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x400850F")]
    [FieldOffset(Offset = "0x38")]
    private Queue<string> _notifyMessageQueue;

    [Token(Token = "0x6008E5E")]
    [Address(RVA = "0x247F980", Offset = "0x247E380", VA = "0x18247F980")]
    public void Init(ArtilleryShellingControllerClient controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E5E token=0x6008E5E RVA=0x247F980");
    }

    [Token(Token = "0x6008E5F")]
    [Address(RVA = "0x247FAE0", Offset = "0x247E4E0", VA = "0x18247FAE0")]
    public void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E5F token=0x6008E5F RVA=0x247FAE0");
    }

    [Token(Token = "0x6008E60")]
    [Address(RVA = "0x247FB00", Offset = "0x247E500", VA = "0x18247FB00")]
    public void ReceiveShellingNotificationToPlayers(string zoneId, int[] playersToNotify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E60 token=0x6008E60 RVA=0x247FB00");
    }

    [Token(Token = "0x6008E61")]
    [Address(RVA = "0x247FBD0", Offset = "0x247E5D0", VA = "0x18247FBD0")]
    public void ReceiveChangeAlertPlayerState(int playerRaidId, string zoneId, Vector3 nearestPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E61 token=0x6008E61 RVA=0x247FBD0");
    }

    [Token(Token = "0x6008E62")]
    [Address(RVA = "0x2480260", Offset = "0x247EC60", VA = "0x182480260")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E62 token=0x6008E62 RVA=0x2480260");
    }

    [Token(Token = "0x6008E63")]
    [Address(RVA = "0x2480640", Offset = "0x247F040", VA = "0x182480640")]
    private void OnNotifyEvent(NotifyEvent notifyEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E63 token=0x6008E63 RVA=0x2480640");
    }

    [Token(Token = "0x6008E64")]
    [Address(RVA = "0x2480770", Offset = "0x247F170", VA = "0x182480770")]
    private void OnReceiveShellingNotify(ShellingNotifyEvent notifyEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E64 token=0x6008E64 RVA=0x2480770");
    }

    [Token(Token = "0x6008E65")]
    [Address(RVA = "0x2480840", Offset = "0x247F240", VA = "0x182480840")]
    private void OnChangePlayerShellingAlertStateEvent(ChangePlayerShellingAlertStateEvent changeStateEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E65 token=0x6008E65 RVA=0x2480840");
    }

    [Token(Token = "0x6008E66")]
    [Address(RVA = "0x2480880", Offset = "0x247F280", VA = "0x182480880")]
    private void NotifyProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E66 token=0x6008E66 RVA=0x2480880");
    }

    [Token(Token = "0x6008E67")]
    [Address(RVA = "0x2480AA0", Offset = "0x247F4A0", VA = "0x182480AA0")]
    private void AlarmTimer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E67 token=0x6008E67 RVA=0x2480AA0");
    }

    [Token(Token = "0x6008E68")]
    [Address(RVA = "0x2480EB0", Offset = "0x247F8B0", VA = "0x182480EB0")]
    private void AddOrUpdateAlarmDeviceStage(
        int playerRaidId,
        Vector2 alarmStage,
        IPlayer player,
        ArtilleryShellingZone zone,
        Vector3 nearestPoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E68 token=0x6008E68 RVA=0x2480EB0");
    }

    [Token(Token = "0x6008E69")]
    [Address(RVA = "0x24811E0", Offset = "0x247FBE0", VA = "0x1824811E0")]
    private void StopAlarmStage(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E69 token=0x6008E69 RVA=0x24811E0");
    }

    [Token(Token = "0x6008E6A")]
    [Address(RVA = "0x24812E0", Offset = "0x247FCE0", VA = "0x1824812E0")]
    private bool GetZoneById(string zoneId, out ArtilleryShellingZone foundZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E6A token=0x6008E6A RVA=0x24812E0");
    }

    [Token(Token = "0x6008E6B")]
    [Address(RVA = "0x24814A0", Offset = "0x247FEA0", VA = "0x1824814A0")]
    private void InvokeAlarmSignal(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E6B token=0x6008E6B RVA=0x24814A0");
    }

    [Token(Token = "0x6008E6C")]
    [Address(RVA = "0x24818D0", Offset = "0x24802D0", VA = "0x1824818D0")]
    private void ShowNotifyMessage(string zoneId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E6C token=0x6008E6C RVA=0x24818D0");
    }

    [Token(Token = "0x6008E6D")]
    [Address(RVA = "0xC7D870", Offset = "0xC7C270", VA = "0x180C7D870", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E6D token=0x6008E6D RVA=0xC7D870");
    }

    [Token(Token = "0x6008E6E")]
    [Address(RVA = "0x2481A10", Offset = "0x2480410", VA = "0x182481A10")]
    public ArtilleryAlarmLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E6E token=0x6008E6E RVA=0x2481A10");
    }
}
