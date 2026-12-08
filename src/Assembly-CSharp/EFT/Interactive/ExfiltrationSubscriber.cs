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

namespace EFT.Interactive;

[Token(Token = "0x2003529")]
public class ExfiltrationSubscriber : MonoBehaviour
{
    [Token(Token = "0x200352A")]
    [CompilerGenerated]
    private sealed class _003CWait_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011012")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011013")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011014")]
        [FieldOffset(Offset = "0x20")]
        public ExfiltrationSubscriber _003C_003E4__this;

        [Token(Token = "0x17003521")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60145C8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C8 token=0x60145C8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003522")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60145CA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145CA token=0x60145CA RVA=0x765DD0"); }
        }

        [Token(Token = "0x60145C5")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWait_003Ed__4(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C5 token=0x60145C5 RVA=0x6C2010");
        }

        [Token(Token = "0x60145C6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C6 token=0x60145C6 RVA=0x6C2000");
        }

        [Token(Token = "0x60145C7")]
        [Address(RVA = "0x1368EA0", Offset = "0x13678A0", VA = "0x181368EA0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C7 token=0x60145C7 RVA=0x1368EA0");
        }

        [Token(Token = "0x60145C9")]
        [Address(RVA = "0x1368FA0", Offset = "0x13679A0", VA = "0x181368FA0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C9 token=0x60145C9 RVA=0x1368FA0");
        }
    }

    [Token(Token = "0x4011010")]
    [FieldOffset(Offset = "0x20")]
    public ExfiltrationPoint Subscribee;

    [Token(Token = "0x4011011")]
    [FieldOffset(Offset = "0x28")]
    public float Delay;

    [Token(Token = "0x60145BF")]
    [Address(RVA = "0x13688B0", Offset = "0x13672B0", VA = "0x1813688B0", Slot = "4")]
    public virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145BF token=0x60145BF RVA=0x13688B0");
    }

    [Token(Token = "0x60145C0")]
    [Address(RVA = "0x1368AD0", Offset = "0x13674D0", VA = "0x181368AD0", Slot = "5")]
    protected virtual void OnStatusChangedHandler(ExfiltrationPoint point, EExfiltrationStatus prevStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C0 token=0x60145C0 RVA=0x1368AD0");
    }

    [Token(Token = "0x60145C1")]
    [Address(RVA = "0x1368BE0", Offset = "0x13675E0", VA = "0x181368BE0")]
    [IteratorStateMachine(typeof(_003CWait_003Ed__4))]
    public IEnumerator Wait()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C1 token=0x60145C1 RVA=0x1368BE0");
    }

    [Token(Token = "0x60145C2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void Play(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C2 token=0x60145C2 RVA=0x6C2000");
    }

    [Token(Token = "0x60145C3")]
    [Address(RVA = "0x1368C80", Offset = "0x1367680", VA = "0x181368C80", Slot = "7")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C3 token=0x60145C3 RVA=0x1368C80");
    }

    [Token(Token = "0x60145C4")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ExfiltrationSubscriber()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060145C4 token=0x60145C4 RVA=0x6C3700");
    }
}
