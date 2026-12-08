// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003338")]
public class HandlerExplosion : BaseTriggerHandler
{
    [Token(Token = "0x2003339")]
    [CompilerGenerated]
    private sealed class _003CExplosion_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401074C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401074D")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401074E")]
        [FieldOffset(Offset = "0x20")]
        public HandlerExplosion _003C_003E4__this;

        [Token(Token = "0x401074F")]
        [FieldOffset(Offset = "0x28")]
        public int playerRaidId;

        [Token(Token = "0x17003226")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6013679")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013679 token=0x6013679 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003227")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601367B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601367B token=0x601367B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013676")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CExplosion_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013676 token=0x6013676 RVA=0x6C2010");
        }

        [Token(Token = "0x6013677")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013677 token=0x6013677 RVA=0x6C2000");
        }

        [Token(Token = "0x6013678")]
        [Address(RVA = "0x1234E80", Offset = "0x1233880", VA = "0x181234E80", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013678 token=0x6013678 RVA=0x1234E80");
        }

        [Token(Token = "0x601367A")]
        [Address(RVA = "0x1235250", Offset = "0x1233C50", VA = "0x181235250", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601367A token=0x601367A RVA=0x1235250");
        }
    }

    [Token(Token = "0x4010749")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private MineDirectional.MineSettings _mineSettings;

    [Token(Token = "0x401074A")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private EDamageType _damageType;

    [Token(Token = "0x401074B")]
    [FieldOffset(Offset = "0x9C")]
    private bool _isDone;

    [Token(Token = "0x17003225")]
    private static IBallisticsCalculator Calculator
    {
        [Token(Token = "0x601366F")]
        [Address(RVA = "0x12346A0", Offset = "0x12330A0", VA = "0x1812346A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601366F token=0x601366F RVA=0x12346A0"); }
    }

    [Token(Token = "0x6013670")]
    [Address(RVA = "0x1234730", Offset = "0x1233130", VA = "0x181234730")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013670 token=0x6013670 RVA=0x1234730");
    }

    [Token(Token = "0x6013671")]
    [Address(RVA = "0x12347E0", Offset = "0x12331E0", VA = "0x1812347E0")]
    private void OnExplosionTriggerEvent(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013671 token=0x6013671 RVA=0x12347E0");
    }

    [Token(Token = "0x6013672")]
    [Address(RVA = "0x1234AC0", Offset = "0x12334C0", VA = "0x181234AC0")]
    [IteratorStateMachine(typeof(_003CExplosion_003Ed__7))]
    private IEnumerator Explosion(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013672 token=0x6013672 RVA=0x1234AC0");
    }

    [Token(Token = "0x6013673")]
    [Address(RVA = "0x1234B70", Offset = "0x1233570", VA = "0x181234B70")]
    private DamageInfo GetDamageInfo(MineDirectional.MineSettings mineSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013673 token=0x6013673 RVA=0x1234B70");
    }

    [Token(Token = "0x6013674")]
    [Address(RVA = "0x1234C60", Offset = "0x1233660", VA = "0x181234C60")]
    public HandlerExplosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013674 token=0x6013674 RVA=0x1234C60");
    }

    [Token(Token = "0x6013675")]
    [Address(RVA = "0x1234CB0", Offset = "0x12336B0", VA = "0x181234CB0")]
    [CompilerGenerated]
    private DamageInfo _003CExplosion_003Eb__7_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013675 token=0x6013675 RVA=0x1234CB0");
    }
}
