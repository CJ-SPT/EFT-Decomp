// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes;

[Serializable]
[Token(Token = "0x20015C8")]
public class CutsceneBaseAction : MonoBehaviour
{
    [Token(Token = "0x20015C9")]
    [CompilerGenerated]
    private sealed class _003CRegisterCoroutine_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4008322")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4008323")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4008324")]
        [FieldOffset(Offset = "0x20")]
        public CutsceneBaseAction _003C_003E4__this;

        [Token(Token = "0x4008325")]
        [FieldOffset(Offset = "0x28")]
        private GameWorld _003CgameWorld_003E5__2;

        [Token(Token = "0x17001473")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008C75")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C75 token=0x6008C75 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001474")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008C77")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C77 token=0x6008C77 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008C72")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CRegisterCoroutine_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C72 token=0x6008C72 RVA=0x6C2010");
        }

        [Token(Token = "0x6008C73")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C73 token=0x6008C73 RVA=0x6C2000");
        }

        [Token(Token = "0x6008C74")]
        [Address(RVA = "0x2462640", Offset = "0x2461040", VA = "0x182462640", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C74 token=0x6008C74 RVA=0x2462640");
        }

        [Token(Token = "0x6008C76")]
        [Address(RVA = "0x24629C0", Offset = "0x24613C0", VA = "0x1824629C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C76 token=0x6008C76 RVA=0x24629C0");
        }
    }

    [Token(Token = "0x400831E")]
    [FieldOffset(Offset = "0x20")]
    public string id;

    [Token(Token = "0x400831F")]
    [FieldOffset(Offset = "0x28")]
    [HideInInspector]
    public string cutsceneId;

    [Token(Token = "0x4008320")]
    [FieldOffset(Offset = "0x30")]
    public List<GameObject> objects;

    [Token(Token = "0x4008321")]
    [FieldOffset(Offset = "0x38")]
    [HideInInspector]
    public List<int> playersId;

    [Token(Token = "0x6008C6B")]
    [Address(RVA = "0x2462240", Offset = "0x2460C40", VA = "0x182462240")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C6B token=0x6008C6B RVA=0x2462240");
    }

    [Token(Token = "0x6008C6C")]
    [Address(RVA = "0x2462300", Offset = "0x2460D00", VA = "0x182462300")]
    [IteratorStateMachine(typeof(_003CRegisterCoroutine_003Ed__5))]
    private IEnumerator RegisterCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C6C token=0x6008C6C RVA=0x2462300");
    }

    [Token(Token = "0x6008C6D")]
    [Address(RVA = "0x24623A0", Offset = "0x2460DA0", VA = "0x1824623A0")]
    public void ReinitAfterFastReconnect(CutscenesClientController cutsceneController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C6D token=0x6008C6D RVA=0x24623A0");
    }

    [Token(Token = "0x6008C6E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C6E token=0x6008C6E RVA=0x6C2000");
    }

    [Token(Token = "0x6008C6F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C6F token=0x6008C6F RVA=0x6C2000");
    }

    [Token(Token = "0x6008C70")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void OnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C70 token=0x6008C70 RVA=0x6C2000");
    }

    [Token(Token = "0x6008C71")]
    [Address(RVA = "0x24623E0", Offset = "0x2460DE0", VA = "0x1824623E0")]
    public CutsceneBaseAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C71 token=0x6008C71 RVA=0x24623E0");
    }
}
