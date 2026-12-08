// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001ACF")]
public sealed class EffectCoughLoop
{
    [Token(Token = "0x2001AD0")]
    [CompilerGenerated]
    private sealed class _003CCO_Loop_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4009C86")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009C87")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4009C88")]
        [FieldOffset(Offset = "0x20")]
        public float interval;

        [Token(Token = "0x4009C89")]
        [FieldOffset(Offset = "0x28")]
        public EffectCoughLoop _003C_003E4__this;

        [Token(Token = "0x4009C8A")]
        [FieldOffset(Offset = "0x30")]
        private WaitForSeconds _003Cwait_003E5__2;

        [Token(Token = "0x170019EE")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600AF9F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF9F token=0x600AF9F RVA=0x765DD0"); }
        }

        [Token(Token = "0x170019EF")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600AFA1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFA1 token=0x600AFA1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600AF9C")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCO_Loop_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF9C token=0x600AF9C RVA=0x6C2010");
        }

        [Token(Token = "0x600AF9D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF9D token=0x600AF9D RVA=0x6C2000");
        }

        [Token(Token = "0x600AF9E")]
        [Address(RVA = "0x8091D0", Offset = "0x807BD0", VA = "0x1808091D0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF9E token=0x600AF9E RVA=0x8091D0");
        }

        [Token(Token = "0x600AFA0")]
        [Address(RVA = "0x809380", Offset = "0x807D80", VA = "0x180809380", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AFA0 token=0x600AFA0 RVA=0x809380");
        }
    }

    [Token(Token = "0x4009C83")]
    [FieldOffset(Offset = "0x10")]
    private readonly Player _player;

    [Token(Token = "0x4009C84")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<IHealthEffect> _sources;

    [Token(Token = "0x4009C85")]
    [FieldOffset(Offset = "0x20")]
    private Coroutine _loop;

    [Token(Token = "0x600AF94")]
    [Address(RVA = "0x808A80", Offset = "0x807480", VA = "0x180808A80")]
    public EffectCoughLoop(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF94 token=0x600AF94 RVA=0x808A80");
    }

    [Token(Token = "0x600AF95")]
    [Address(RVA = "0x808BA0", Offset = "0x8075A0", VA = "0x180808BA0")]
    public static bool IsCoughCausingEffect(IHealthEffect healthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF95 token=0x600AF95 RVA=0x808BA0");
    }

    [Token(Token = "0x600AF96")]
    [Address(RVA = "0x808BF0", Offset = "0x8075F0", VA = "0x180808BF0")]
    public void OnEffectStarted(IHealthEffect healthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF96 token=0x600AF96 RVA=0x808BF0");
    }

    [Token(Token = "0x600AF97")]
    [Address(RVA = "0x808DF0", Offset = "0x8077F0", VA = "0x180808DF0")]
    public void OnEffectRemoved(IHealthEffect healthEffect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF97 token=0x600AF97 RVA=0x808DF0");
    }

    [Token(Token = "0x600AF98")]
    [Address(RVA = "0x808E80", Offset = "0x807880", VA = "0x180808E80")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF98 token=0x600AF98 RVA=0x808E80");
    }

    [Token(Token = "0x600AF99")]
    [Address(RVA = "0x808F20", Offset = "0x807920", VA = "0x180808F20")]
    private void TryStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF99 token=0x600AF99 RVA=0x808F20");
    }

    [Token(Token = "0x600AF9A")]
    [Address(RVA = "0x809090", Offset = "0x807A90", VA = "0x180809090")]
    private void StopLoop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF9A token=0x600AF9A RVA=0x809090");
    }

    [Token(Token = "0x600AF9B")]
    [Address(RVA = "0x809110", Offset = "0x807B10", VA = "0x180809110")]
    [IteratorStateMachine(typeof(_003CCO_Loop_003Ed__10))]
    private IEnumerator CO_Loop(float interval)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF9B token=0x600AF9B RVA=0x809110");
    }
}
