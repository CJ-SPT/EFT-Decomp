// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B1B")]
public class Pedometer
{
    [Token(Token = "0x2001B1C")]
    [CompilerGenerated]
    private sealed class _003CEngine_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4009DF7")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009DF8")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4009DF9")]
        [FieldOffset(Offset = "0x20")]
        public Pedometer _003C_003E4__this;

        [Token(Token = "0x17001AB9")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600B1EE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1EE token=0x600B1EE RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001ABA")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600B1F0")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1F0 token=0x600B1F0 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600B1EB")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CEngine_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1EB token=0x600B1EB RVA=0x6C2010");
        }

        [Token(Token = "0x600B1EC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1EC token=0x600B1EC RVA=0x6C2000");
        }

        [Token(Token = "0x600B1ED")]
        [Address(RVA = "0x8253A0", Offset = "0x823DA0", VA = "0x1808253A0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1ED token=0x600B1ED RVA=0x8253A0");
        }

        [Token(Token = "0x600B1EF")]
        [Address(RVA = "0x8255F0", Offset = "0x823FF0", VA = "0x1808255F0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1EF token=0x600B1EF RVA=0x8255F0");
        }
    }

    [Token(Token = "0x4009DF0")]
    private const float _updateTime = 1f;

    [Token(Token = "0x4009DF1")]
    [FieldOffset(Offset = "0x10")]
    private Player _player;

    [Token(Token = "0x4009DF2")]
    [FieldOffset(Offset = "0x18")]
    private readonly float[] _distances;

    [Token(Token = "0x4009DF3")]
    [FieldOffset(Offset = "0x20")]
    private readonly float[] _marks;

    [Token(Token = "0x4009DF4")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 _lastPosition;

    [Token(Token = "0x4009DF5")]
    [FieldOffset(Offset = "0x38")]
    private IEnumerator _engine;

    [Token(Token = "0x4009DF6")]
    [FieldOffset(Offset = "0x40")]
    public EPlayerState CurrentState;

    [Token(Token = "0x600B1E4")]
    [Address(RVA = "0x824D10", Offset = "0x823710", VA = "0x180824D10")]
    public Pedometer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E4 token=0x600B1E4 RVA=0x824D10");
    }

    [Token(Token = "0x600B1E5")]
    [Address(RVA = "0x824FC0", Offset = "0x8239C0", VA = "0x180824FC0")]
    [IteratorStateMachine(typeof(_003CEngine_003Ed__8))]
    private IEnumerator Engine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E5 token=0x600B1E5 RVA=0x824FC0");
    }

    [Token(Token = "0x600B1E6")]
    [Address(RVA = "0x825060", Offset = "0x823A60", VA = "0x180825060")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E6 token=0x600B1E6 RVA=0x825060");
    }

    [Token(Token = "0x600B1E7")]
    [Address(RVA = "0x825280", Offset = "0x823C80", VA = "0x180825280")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E7 token=0x600B1E7 RVA=0x825280");
    }

    [Token(Token = "0x600B1E8")]
    [Address(RVA = "0x8252B0", Offset = "0x823CB0", VA = "0x1808252B0")]
    public float GetDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E8 token=0x600B1E8 RVA=0x8252B0");
    }

    [Token(Token = "0x600B1E9")]
    [Address(RVA = "0x825300", Offset = "0x823D00", VA = "0x180825300")]
    public void MakeMark(EPlayerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E9 token=0x600B1E9 RVA=0x825300");
    }

    [Token(Token = "0x600B1EA")]
    [Address(RVA = "0x825350", Offset = "0x823D50", VA = "0x180825350")]
    public float GetDistanceFromMark(EPlayerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1EA token=0x600B1EA RVA=0x825350");
    }
}
