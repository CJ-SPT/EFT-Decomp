// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using EFT.Communications;
using EFT.GlobalEvents;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200358B")]
public class PlayersWithImmuneToSniperFireFlareCollector : PlayersWithImmuneToSniperFire
{
    [Token(Token = "0x200358C")]
    [CompilerGenerated]
    private sealed class _003CCooldownBetweenResponseFlare_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011233")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011234")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011235")]
        [FieldOffset(Offset = "0x20")]
        public PlayersWithImmuneToSniperFireFlareCollector _003C_003E4__this;

        [Token(Token = "0x170035A7")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014896")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014896 token=0x6014896 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170035A8")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014898")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014898 token=0x6014898 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014893")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCooldownBetweenResponseFlare_003Ed__19(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014893 token=0x6014893 RVA=0x6C2010");
        }

        [Token(Token = "0x6014894")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014894 token=0x6014894 RVA=0x6C2000");
        }

        [Token(Token = "0x6014895")]
        [Address(RVA = "0x139AA10", Offset = "0x1399410", VA = "0x18139AA10", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014895 token=0x6014895 RVA=0x139AA10");
        }

        [Token(Token = "0x6014897")]
        [Address(RVA = "0x139AB20", Offset = "0x1399520", VA = "0x18139AB20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014897 token=0x6014897 RVA=0x139AB20");
        }
    }

    [Token(Token = "0x4011227")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private FlareEventType flareTypeForImmune;

    [Token(Token = "0x4011228")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private SceneFlareLauncher _sceneFlareLauncher;

    [Token(Token = "0x4011229")]
    [FieldOffset(Offset = "0x38")]
    private readonly float SECONDS_BETWEEN_RESPONSE_FLARES;

    [Token(Token = "0x401122A")]
    [FieldOffset(Offset = "0x40")]
    private FireFlareForExitNotification _flareExitNotif;

    [Token(Token = "0x401122B")]
    [FieldOffset(Offset = "0x48")]
    private SniperFlareZoneDisabledNotification _flareExitSucceedNotification;

    [Token(Token = "0x401122C")]
    [FieldOffset(Offset = "0x50")]
    private FireFlareForExitNotification _currentNotification;

    [Token(Token = "0x401122D")]
    [FieldOffset(Offset = "0x58")]
    private bool _flareToNotifSucceedShot;

    [Token(Token = "0x401122E")]
    [FieldOffset(Offset = "0x60")]
    private Player _trackedPlayer;

    [Token(Token = "0x401122F")]
    [FieldOffset(Offset = "0x68")]
    private Coroutine _cooldownBetweenResponseFlareCoroutine;

    [Token(Token = "0x4011230")]
    [FieldOffset(Offset = "0x70")]
    private WaitForSeconds _cooldownBetweenResponseFlareWait;

    [Token(Token = "0x4011231")]
    [FieldOffset(Offset = "0x78")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4011232")]
    [FieldOffset(Offset = "0x80")]
    private bool _isShowingNotification;

    [Token(Token = "0x6014886")]
    [Address(RVA = "0x13991B0", Offset = "0x1397BB0", VA = "0x1813991B0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014886 token=0x6014886 RVA=0x13991B0");
    }

    [Token(Token = "0x6014887")]
    [Address(RVA = "0x13993A0", Offset = "0x1397DA0", VA = "0x1813993A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014887 token=0x6014887 RVA=0x13993A0");
    }

    [Token(Token = "0x6014888")]
    [Address(RVA = "0x13994E0", Offset = "0x1397EE0", VA = "0x1813994E0")]
    private void OnFlareShootZoneEvent(FlareShootZoneEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014888 token=0x6014888 RVA=0x13994E0");
    }

    [Token(Token = "0x6014889")]
    [Address(RVA = "0x1399920", Offset = "0x1398320", VA = "0x181399920")]
    private void ProcessPlayerEnteredZone(FlareShootZoneEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014889 token=0x6014889 RVA=0x1399920");
    }

    [Token(Token = "0x601488A")]
    [Address(RVA = "0x1399AB0", Offset = "0x13984B0", VA = "0x181399AB0")]
    private void ProcessPlayerExitedZone(FlareShootZoneEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601488A token=0x601488A RVA=0x1399AB0");
    }

    [Token(Token = "0x601488B")]
    [Address(RVA = "0x1399C40", Offset = "0x1398640", VA = "0x181399C40")]
    private void PlayerAddedInShotList(FlareShootZoneEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601488B token=0x601488B RVA=0x1399C40");
    }

    [Token(Token = "0x601488C")]
    [Address(RVA = "0x139A060", Offset = "0x1398A60", VA = "0x18139A060")]
    public void ProcessReconnectedPlayer(FlareShootZoneEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601488C token=0x601488C RVA=0x139A060");
    }

    [Token(Token = "0x601488D")]
    [Address(RVA = "0x139A2A0", Offset = "0x1398CA0", VA = "0x18139A2A0")]
    [IteratorStateMachine(typeof(_003CCooldownBetweenResponseFlare_003Ed__19))]
    private IEnumerator CooldownBetweenResponseFlare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601488D token=0x601488D RVA=0x139A2A0");
    }

    [Token(Token = "0x601488E")]
    [Address(RVA = "0x139A340", Offset = "0x1398D40", VA = "0x18139A340")]
    private void SubscribePlayerDeath(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601488E token=0x601488E RVA=0x139A340");
    }

    [Token(Token = "0x601488F")]
    [Address(RVA = "0x139A530", Offset = "0x1398F30", VA = "0x18139A530")]
    private void UnsubscribePlayerDeath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601488F token=0x601488F RVA=0x139A530");
    }

    [Token(Token = "0x6014890")]
    [Address(RVA = "0x139A6D0", Offset = "0x13990D0", VA = "0x18139A6D0")]
    private void OnPlayerDead(Player player, IPlayer lastAggressor, DamageInfo damageInfo, EBodyPart part)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014890 token=0x6014890 RVA=0x139A6D0");
    }

    [Token(Token = "0x6014891")]
    [Address(RVA = "0x139A830", Offset = "0x1399230", VA = "0x18139A830")]
    public PlayersWithImmuneToSniperFireFlareCollector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014891 token=0x6014891 RVA=0x139A830");
    }

    [Token(Token = "0x6014892")]
    [Address(RVA = "0x139AA00", Offset = "0x1399400", VA = "0x18139AA00")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__12_0(FlareShootZoneEvent callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014892 token=0x6014892 RVA=0x139AA00");
    }
}
