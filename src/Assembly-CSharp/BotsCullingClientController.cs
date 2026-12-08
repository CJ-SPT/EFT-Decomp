// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B8F")]
public class BotsCullingClientController : MonoBehaviour
{
    [Token(Token = "0x2000B90")]
    [CompilerGenerated]
    private sealed class _003CWaitForSync_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400458C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400458D")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400458E")]
        [FieldOffset(Offset = "0x20")]
        public BotsCullingClientController _003C_003E4__this;

        [Token(Token = "0x17000CB9")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005232")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005232 token=0x6005232 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000CBA")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005234")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005234 token=0x6005234 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600522F")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWaitForSync_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600522F token=0x600522F RVA=0x6C2010");
        }

        [Token(Token = "0x6005230")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005230 token=0x6005230 RVA=0x6C2000");
        }

        [Token(Token = "0x6005231")]
        [Address(RVA = "0x1EA3B90", Offset = "0x1EA2590", VA = "0x181EA3B90", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005231 token=0x6005231 RVA=0x1EA3B90");
        }

        [Token(Token = "0x6005233")]
        [Address(RVA = "0x1EA3D20", Offset = "0x1EA2720", VA = "0x181EA3D20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005233 token=0x6005233 RVA=0x1EA3D20");
        }
    }

    [Token(Token = "0x400458A")]
    [FieldOffset(Offset = "0x20")]
    private Action _unsubscribeFromEvent;

    [Token(Token = "0x400458B")]
    [FieldOffset(Offset = "0x28")]
    private HashSet<int> _lastForceHidden;

    [Token(Token = "0x17000CB8")]
    private BotsCulling Sync
    {
        [Token(Token = "0x6005226")]
        [Address(RVA = "0x1EA3040", Offset = "0x1EA1A40", VA = "0x181EA3040")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005226 token=0x6005226 RVA=0x1EA3040"); }
    }

    [Token(Token = "0x6005227")]
    [Address(RVA = "0x1EA30B0", Offset = "0x1EA1AB0", VA = "0x181EA30B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005227 token=0x6005227 RVA=0x1EA30B0");
    }

    [Token(Token = "0x6005228")]
    [Address(RVA = "0x1EA3250", Offset = "0x1EA1C50", VA = "0x181EA3250")]
    [IteratorStateMachine(typeof(_003CWaitForSync_003Ed__5))]
    private IEnumerator WaitForSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005228 token=0x6005228 RVA=0x1EA3250");
    }

    [Token(Token = "0x6005229")]
    [Address(RVA = "0x1EA32F0", Offset = "0x1EA1CF0", VA = "0x181EA32F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005229 token=0x6005229 RVA=0x1EA32F0");
    }

    [Token(Token = "0x600522A")]
    [Address(RVA = "0x1EA3370", Offset = "0x1EA1D70", VA = "0x181EA3370")]
    private void OnSetModeEvent(BotCullingStateSyncEvent syncEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600522A token=0x600522A RVA=0x1EA3370");
    }

    [Token(Token = "0x600522B")]
    [Address(RVA = "0x1EA3420", Offset = "0x1EA1E20", VA = "0x181EA3420")]
    private void Apply(HashSet<int> actualForceHidden)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600522B token=0x600522B RVA=0x1EA3420");
    }

    [Token(Token = "0x600522C")]
    [Address(RVA = "0x1EA38C0", Offset = "0x1EA22C0", VA = "0x181EA38C0")]
    public static void Reapply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600522C token=0x600522C RVA=0x1EA38C0");
    }

    [Token(Token = "0x600522D")]
    [Address(RVA = "0x1EA3970", Offset = "0x1EA2370", VA = "0x181EA3970")]
    private static void Apply(int playerId, bool forcedHidden)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600522D token=0x600522D RVA=0x1EA3970");
    }

    [Token(Token = "0x600522E")]
    [Address(RVA = "0x1EA3A90", Offset = "0x1EA2490", VA = "0x181EA3A90")]
    public BotsCullingClientController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600522E token=0x600522E RVA=0x1EA3A90");
    }
}
