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

namespace Audio.AudioCulling;

[Token(Token = "0x2001221")]
public class AudioCullingController : IAudioCullingController, IDisposable
{
    [Token(Token = "0x2001222")]
    [CompilerGenerated]
    private sealed class _003CWork_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006F0A")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006F0B")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006F0C")]
        [FieldOffset(Offset = "0x20")]
        public AudioCullingController _003C_003E4__this;

        [Token(Token = "0x4006F0D")]
        [FieldOffset(Offset = "0x28")]
        private int _003CupdatedCount_003E5__2;

        [Token(Token = "0x4006F0E")]
        [FieldOffset(Offset = "0x2C")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x1700120E")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60076BD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076BD token=0x60076BD RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700120F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60076BF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076BF token=0x60076BF RVA=0x765DD0"); }
        }

        [Token(Token = "0x60076BA")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWork_003Ed__10(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076BA token=0x60076BA RVA=0x6C2010");
        }

        [Token(Token = "0x60076BB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076BB token=0x60076BB RVA=0x6C2000");
        }

        [Token(Token = "0x60076BC")]
        [Address(RVA = "0x22323B0", Offset = "0x2230DB0", VA = "0x1822323B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076BC token=0x60076BC RVA=0x22323B0");
        }

        [Token(Token = "0x60076BE")]
        [Address(RVA = "0x2232700", Offset = "0x2231100", VA = "0x182232700", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076BE token=0x60076BE RVA=0x2232700");
        }
    }

    [Token(Token = "0x4006F04")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _maxUpdatePerFrame;

    [Token(Token = "0x4006F05")]
    [FieldOffset(Offset = "0x14")]
    private readonly float _sqrCullDistanceOffset;

    [Token(Token = "0x4006F06")]
    [FieldOffset(Offset = "0x18")]
    private readonly Transform _listenerTransform;

    [Token(Token = "0x4006F07")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<IAudioCullingObject> _cullingObjects;

    [Token(Token = "0x4006F08")]
    [FieldOffset(Offset = "0x28")]
    private Coroutine _workCoroutine;

    [Token(Token = "0x4006F09")]
    [FieldOffset(Offset = "0x30")]
    private bool _isWorking;

    [Token(Token = "0x60076B3")]
    [Address(RVA = "0x2231CD0", Offset = "0x22306D0", VA = "0x182231CD0")]
    public AudioCullingController(Transform listenerTransform, int maxUpdatePerFrame = 10, float cullDistanceOffset = 25f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B3 token=0x60076B3 RVA=0x2231CD0");
    }

    [Token(Token = "0x60076B4")]
    [Address(RVA = "0x2231E20", Offset = "0x2230820", VA = "0x182231E20", Slot = "4")]
    public void Register(IAudioCullingObject cullingObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B4 token=0x60076B4 RVA=0x2231E20");
    }

    [Token(Token = "0x60076B5")]
    [Address(RVA = "0x2231F80", Offset = "0x2230980", VA = "0x182231F80", Slot = "5")]
    public void Unregister(IAudioCullingObject cullingObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B5 token=0x60076B5 RVA=0x2231F80");
    }

    [Token(Token = "0x60076B6")]
    [Address(RVA = "0x2231FE0", Offset = "0x22309E0", VA = "0x182231FE0")]
    private void StartWorkCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B6 token=0x60076B6 RVA=0x2231FE0");
    }

    [Token(Token = "0x60076B7")]
    [Address(RVA = "0x2232220", Offset = "0x2230C20", VA = "0x182232220")]
    [IteratorStateMachine(typeof(_003CWork_003Ed__10))]
    private IEnumerator Work()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B7 token=0x60076B7 RVA=0x2232220");
    }

    [Token(Token = "0x60076B8")]
    [Address(RVA = "0x22322C0", Offset = "0x2230CC0", VA = "0x1822322C0")]
    private void StopWorkCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B8 token=0x60076B8 RVA=0x22322C0");
    }

    [Token(Token = "0x60076B9")]
    [Address(RVA = "0x22322C0", Offset = "0x2230CC0", VA = "0x1822322C0", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060076B9 token=0x60076B9 RVA=0x22322C0");
    }
}
