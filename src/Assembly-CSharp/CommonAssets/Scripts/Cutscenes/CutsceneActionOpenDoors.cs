// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015B9")]
public class CutsceneActionOpenDoors : CutsceneBaseAction
{
    [Token(Token = "0x20015BA")]
    [CompilerGenerated]
    private sealed class _003CNotifyPlayers_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400830B")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400830C")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400830D")]
        [FieldOffset(Offset = "0x20")]
        public CutsceneActionOpenDoors _003C_003E4__this;

        [Token(Token = "0x17001471")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6008C48")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C48 token=0x6008C48 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001472")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008C4A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C4A token=0x6008C4A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008C45")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CNotifyPlayers_003Ed__4(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C45 token=0x6008C45 RVA=0x6C2010");
        }

        [Token(Token = "0x6008C46")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C46 token=0x6008C46 RVA=0x6C2000");
        }

        [Token(Token = "0x6008C47")]
        [Address(RVA = "0x243B130", Offset = "0x2439B30", VA = "0x18243B130", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C47 token=0x6008C47 RVA=0x243B130");
        }

        [Token(Token = "0x6008C49")]
        [Address(RVA = "0x243B2C0", Offset = "0x2439CC0", VA = "0x18243B2C0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C49 token=0x6008C49 RVA=0x243B2C0");
        }
    }

    [Token(Token = "0x4008308")]
    [FieldOffset(Offset = "0x40")]
    public List<string> doorsId;

    [Token(Token = "0x4008309")]
    private const string WAIT_ROOM_OPEN_MESSAGE_KEY = "WaitRoomOpenMessage";

    [Token(Token = "0x400830A")]
    [FieldOffset(Offset = "0x48")]
    public float waitNotifyTime;

    [Token(Token = "0x6008C42")]
    [Address(RVA = "0x243AFD0", Offset = "0x24399D0", VA = "0x18243AFD0", Slot = "4")]
    public override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C42 token=0x6008C42 RVA=0x243AFD0");
    }

    [Token(Token = "0x6008C43")]
    [Address(RVA = "0x243B080", Offset = "0x2439A80", VA = "0x18243B080")]
    [IteratorStateMachine(typeof(_003CNotifyPlayers_003Ed__4))]
    private IEnumerator NotifyPlayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C43 token=0x6008C43 RVA=0x243B080");
    }

    [Token(Token = "0x6008C44")]
    [Address(RVA = "0x243B120", Offset = "0x2439B20", VA = "0x18243B120")]
    public CutsceneActionOpenDoors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008C44 token=0x6008C44 RVA=0x243B120");
    }
}
