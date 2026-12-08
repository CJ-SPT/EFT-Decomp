// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Audio.RadioSystem;

[Token(Token = "0x200161C")]
public class ServerRadioStation : IRadioStation
{
    [Token(Token = "0x200161D")]
    [CompilerGenerated]
    private sealed class _003CPlayBroadcast_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40084AC")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40084AD")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40084AE")]
        [FieldOffset(Offset = "0x20")]
        public ServerRadioStation _003C_003E4__this;

        [Token(Token = "0x170014B3")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008E32")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E32 token=0x6008E32 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170014B4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008E34")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E34 token=0x6008E34 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008E2F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlayBroadcast_003Ed__25(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E2F token=0x6008E2F RVA=0x6C2010");
        }

        [Token(Token = "0x6008E30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E30 token=0x6008E30 RVA=0x6C2000");
        }

        [Token(Token = "0x6008E31")]
        [Address(RVA = "0x247DA00", Offset = "0x247C400", VA = "0x18247DA00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E31 token=0x6008E31 RVA=0x247DA00");
        }

        [Token(Token = "0x6008E33")]
        [Address(RVA = "0x247DEC0", Offset = "0x247C8C0", VA = "0x18247DEC0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E33 token=0x6008E33 RVA=0x247DEC0");
        }
    }

    [Token(Token = "0x40084A1")]
    [FieldOffset(Offset = "0x10")]
    private readonly bool _restartAfterFinished;

    [Token(Token = "0x40084A2")]
    [FieldOffset(Offset = "0x18")]
    private readonly BroadcastGrid _broadcastGrid;

    [Token(Token = "0x40084A3")]
    [FieldOffset(Offset = "0x20")]
    private readonly MonoBehaviour _coroutineBehaviour;

    [Token(Token = "0x40084A4")]
    [FieldOffset(Offset = "0x28")]
    private readonly BroadcastRule _rule;

    [Token(Token = "0x40084A5")]
    [FieldOffset(Offset = "0x30")]
    private float _trackStartTime;

    [Token(Token = "0x40084A6")]
    [FieldOffset(Offset = "0x34")]
    private float _crossfadeDuration;

    [Token(Token = "0x40084A7")]
    [FieldOffset(Offset = "0x38")]
    private Coroutine _broadcastCoroutine;

    [Token(Token = "0x40084A8")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly ERadioStation Station__BackingField;

    [Token(Token = "0x40084A9")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private BroadcastItemData CurrentBroadcastItem__BackingField;

    [Token(Token = "0x40084AA")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float CurrentBroadcastTime__BackingField;

    [Token(Token = "0x40084AB")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private EBroadcastState BroadcastState__BackingField;

    [Token(Token = "0x170014AF")]
    public ERadioStation Station
    {
        [Token(Token = "0x6008E23")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008E23 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Station__BackingField;
        }
    }

    [Token(Token = "0x170014B0")]
    public BroadcastItemData CurrentBroadcastItem
    {
        [Token(Token = "0x6008E24")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008E24 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentBroadcastItem__BackingField;
        }
        [Token(Token = "0x6008E25")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E25 token=0x6008E25 RVA=0x718790"); }
    }

    [Token(Token = "0x170014B1")]
    public float CurrentBroadcastTime
    {
        [Token(Token = "0x6008E26")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008E26 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentBroadcastTime__BackingField;
        }
        [Token(Token = "0x6008E27")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008E27 nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentBroadcastTime__BackingField = value;
        }
    }

    [Token(Token = "0x170014B2")]
    public EBroadcastState BroadcastState
    {
        [Token(Token = "0x6008E28")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008E28 nativeRVA=0xDBE320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BroadcastState__BackingField;
        }
        [Token(Token = "0x6008E29")]
        [Address(RVA = "0xDBE330", Offset = "0xDBCD30", VA = "0x180DBE330")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06008E29 nativeRVA=0xDBE330.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BroadcastState__BackingField = value;
        }
    }

    [Token(Token = "0x6008E2A")]
    [Address(RVA = "0x247D3F0", Offset = "0x247BDF0", VA = "0x18247D3F0")]
    public ServerRadioStation(
        ERadioStation station,
        BroadcastItemsContainer container,
        BroadcastRule rule,
        MonoBehaviour coroutineBehaviour
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E2A token=0x6008E2A RVA=0x247D3F0");
    }

    [Token(Token = "0x6008E2B")]
    [Address(RVA = "0x247D730", Offset = "0x247C130", VA = "0x18247D730", Slot = "7")]
    public void StartBroadcast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E2B token=0x6008E2B RVA=0x247D730");
    }

    [Token(Token = "0x6008E2C")]
    [Address(RVA = "0x247D860", Offset = "0x247C260", VA = "0x18247D860", Slot = "8")]
    public void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E2C token=0x6008E2C RVA=0x247D860");
    }

    [Token(Token = "0x6008E2D")]
    [Address(RVA = "0x247D870", Offset = "0x247C270", VA = "0x18247D870")]
    [IteratorStateMachine(typeof(_003CPlayBroadcast_003Ed__25))]
    private IEnumerator PlayBroadcast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E2D token=0x6008E2D RVA=0x247D870");
    }

    [Token(Token = "0x6008E2E")]
    [Address(RVA = "0x247D910", Offset = "0x247C310", VA = "0x18247D910", Slot = "9")]
    public void StopBroadcast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E2E token=0x6008E2E RVA=0x247D910");
    }
}
