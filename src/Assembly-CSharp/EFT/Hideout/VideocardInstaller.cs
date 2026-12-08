// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.DependencyManager;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200258F")]
public sealed class VideocardInstaller : MonoBehaviour
{
    [Token(Token = "0x2002590")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x400D383")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> source;

        [Token(Token = "0x600EC79")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC79 token=0x600EC79 RVA=0x6C2000");
        }

        [Token(Token = "0x600EC7A")]
        [Address(RVA = "0xD49840", Offset = "0xD48240", VA = "0x180D49840")]
        internal void _003CInit_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC7A token=0x600EC7A RVA=0xD49840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002591")]
    [CompilerGenerated]
    private struct _003CAttachCard_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x400D384")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D385")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D386")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int count;

        [Token(Token = "0x400D387")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public VideocardInstaller _003C_003E4__this;

        [Token(Token = "0x400D388")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<GameObject[]> _003C_003Eu__1;

        [Token(Token = "0x600EC7B")]
        [Address(RVA = "0xD498B0", Offset = "0xD482B0", VA = "0x180D498B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC7B token=0x600EC7B RVA=0xD498B0");
        }

        [Token(Token = "0x600EC7C")]
        [Address(RVA = "0xD4A060", Offset = "0xD48A60", VA = "0x180D4A060", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC7C token=0x600EC7C RVA=0xD4A060");
        }
    }

    [Token(Token = "0x400D37E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform[] _points;

    [Token(Token = "0x400D37F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static bool IsInited__BackingField;

    [Token(Token = "0x400D380")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly List<GameObject> _installedCards;

    [Token(Token = "0x400D381")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static Item _itemTemplate;

    [Token(Token = "0x400D382")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static DependencyGraph<Diz.Resources.IEasyBundle>.Token _videocardBundle;

    [Token(Token = "0x17002229")]
    public static bool IsInited
    {
        [Token(Token = "0x600EC6E")]
        [Address(RVA = "0xD48930", Offset = "0xD47330", VA = "0x180D48930")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC6E token=0x600EC6E RVA=0xD48930"); }
        [Token(Token = "0x600EC6F")]
        [Address(RVA = "0xD48970", Offset = "0xD47370", VA = "0x180D48970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC6F token=0x600EC6F RVA=0xD48970"); }
    }

    [Token(Token = "0x1700222A")]
    private int InstalledCardsCount
    {
        [Token(Token = "0x600EC70")]
        [Address(RVA = "0xD489B0", Offset = "0xD473B0", VA = "0x180D489B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC70 token=0x600EC70 RVA=0xD489B0"); }
    }

    [Token(Token = "0x1700222B")]
    private ObjectsFactory Factory
    {
        [Token(Token = "0x600EC71")]
        [Address(RVA = "0xD48A00", Offset = "0xD47400", VA = "0x180D48A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC71 token=0x600EC71 RVA=0xD48A00"); }
    }

    [Token(Token = "0x600EC72")]
    [Address(RVA = "0xD48A60", Offset = "0xD47460", VA = "0x180D48A60")]
    public void GetFromOther(VideocardInstaller oldInstaller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC72 token=0x600EC72 RVA=0xD48A60");
    }

    [Token(Token = "0x600EC73")]
    [Address(RVA = "0xD48D70", Offset = "0xD47770", VA = "0x180D48D70")]
    [AsyncStateMachine(typeof(_003CAttachCard_003Ed__13))]
    public Task AttachCard(int count = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC73 token=0x600EC73 RVA=0xD48D70");
    }

    [Token(Token = "0x600EC74")]
    [Address(RVA = "0xD48F30", Offset = "0xD47930", VA = "0x180D48F30")]
    public void DetachCard()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC74 token=0x600EC74 RVA=0xD48F30");
    }

    [Token(Token = "0x600EC75")]
    [Address(RVA = "0xD490F0", Offset = "0xD47AF0", VA = "0x180D490F0")]
    public static Task Init(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC75 token=0x600EC75 RVA=0xD490F0");
    }

    [Token(Token = "0x600EC76")]
    [Address(RVA = "0xD495C0", Offset = "0xD47FC0", VA = "0x180D495C0")]
    public static void ReleaseBundles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC76 token=0x600EC76 RVA=0xD495C0");
    }

    [Token(Token = "0x600EC77")]
    [Address(RVA = "0xD496D0", Offset = "0xD480D0", VA = "0x180D496D0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC77 token=0x600EC77 RVA=0xD496D0");
    }

    [Token(Token = "0x600EC78")]
    [Address(RVA = "0xD49740", Offset = "0xD48140", VA = "0x180D49740")]
    public VideocardInstaller()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC78 token=0x600EC78 RVA=0xD49740");
    }
}
