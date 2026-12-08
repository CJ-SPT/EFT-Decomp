// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Audio.RadioSystem;

[Token(Token = "0x2001619")]
public class RadioBroadcastController : MonoBehaviourSingleton<RadioBroadcastController>, IRadioBroadcastController, IDisposable
{
    [Serializable]
    [Token(Token = "0x200161A")]
    public class RadioStationsGridData : SerializableEnumDictionary<ERadioStation, RadioStationGridData>
    {
        [Token(Token = "0x6008E21")]
        [Address(RVA = "0x247D3B0", Offset = "0x247BDB0", VA = "0x18247D3B0")]
        public RadioStationsGridData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E21 token=0x6008E21 RVA=0x247D3B0");
        }
    }

    [Serializable]
    [Token(Token = "0x200161B")]
    public class RadioStationGridData
    {
        [Token(Token = "0x400849F")]
        [FieldOffset(Offset = "0x10")]
        public BroadcastItemsContainer BroadcastItemsContainer;

        [Token(Token = "0x40084A0")]
        [FieldOffset(Offset = "0x18")]
        public BroadcastRule BroadcastRule;

        [Token(Token = "0x6008E22")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RadioStationGridData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E22 token=0x6008E22 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4008498")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private RadioStationsGridData _radioStationsGridData;

    [Token(Token = "0x4008499")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<IRadioStation> _stations;

    [Token(Token = "0x400849A")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<BroadcastDataPacket> _syncData;

    [Token(Token = "0x400849B")]
    [FieldOffset(Offset = "0x38")]
    private bool _isBroadcastStarted;

    [Token(Token = "0x400849C")]
    [FieldOffset(Offset = "0x3C")]
    private EGameType _gameType;

    [Token(Token = "0x400849D")]
    [FieldOffset(Offset = "0x40")]
    private bool _isOffline;

    [Token(Token = "0x400849E")]
    [FieldOffset(Offset = "0x48")]
    private GlobalAudioSettings.RadioBroadcastSettings _globalSettings;

    [Token(Token = "0x170014AE")]
    private RadioStationsGridData RadioStationsGrid
    {
        [Token(Token = "0x6008E16")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06008E16 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._radioStationsGridData;
        }
        [Token(Token = "0x6008E17")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E17 token=0x6008E17 RVA=0x710A20"); }
    }

    [Token(Token = "0x6008E18")]
    [Address(RVA = "0x247BDF0", Offset = "0x247A7F0", VA = "0x18247BDF0", Slot = "4")]
    public override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E18 token=0x6008E18 RVA=0x247BDF0");
    }

    [Token(Token = "0x6008E19")]
    [Address(RVA = "0x247C080", Offset = "0x247AA80", VA = "0x18247C080")]
    private void CreateStations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E19 token=0x6008E19 RVA=0x247C080");
    }

    [Token(Token = "0x6008E1A")]
    [Address(RVA = "0x247C410", Offset = "0x247AE10", VA = "0x18247C410")]
    private void SyncStations(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E1A token=0x6008E1A RVA=0x247C410");
    }

    [Token(Token = "0x6008E1B")]
    [Address(RVA = "0x247C9D0", Offset = "0x247B3D0", VA = "0x18247C9D0")]
    public bool TryGetConcreteStationClipByIndex(ERadioStation station, EBroadcastItemType broadcastItemType, int index, out AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E1B token=0x6008E1B RVA=0x247C9D0");
    }

    [Token(Token = "0x6008E1C")]
    [Address(RVA = "0x247CAE0", Offset = "0x247B4E0", VA = "0x18247CAE0", Slot = "6")]
    public void StartBroadcast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E1C token=0x6008E1C RVA=0x247CAE0");
    }

    [Token(Token = "0x6008E1D")]
    [Address(RVA = "0x247CD50", Offset = "0x247B750", VA = "0x18247CD50", Slot = "7")]
    public void StopBroadcast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E1D token=0x6008E1D RVA=0x247CD50");
    }

    [Token(Token = "0x6008E1E")]
    [Address(RVA = "0x247CF40", Offset = "0x247B940", VA = "0x18247CF40", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E1E token=0x6008E1E RVA=0x247CF40");
    }

    [Token(Token = "0x6008E1F")]
    [Address(RVA = "0x247D160", Offset = "0x247BB60", VA = "0x18247D160", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E1F token=0x6008E1F RVA=0x247D160");
    }

    [Token(Token = "0x6008E20")]
    [Address(RVA = "0x247D210", Offset = "0x247BC10", VA = "0x18247D210")]
    public RadioBroadcastController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E20 token=0x6008E20 RVA=0x247D210");
    }
}
