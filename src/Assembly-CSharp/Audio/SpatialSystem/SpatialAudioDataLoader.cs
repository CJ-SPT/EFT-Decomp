// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200116B")]
public class SpatialAudioDataLoader
{
    [Token(Token = "0x200116C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4006AF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool loadCompleted;

        [Token(Token = "0x4006AF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action onDone;

        [Token(Token = "0x4006AF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string path;

        [Token(Token = "0x4006AF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SpatialAudioDataContainer container;

        [Token(Token = "0x4006AF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SpatialAudioDataLoader _003C_003E4__this;

        [Token(Token = "0x60072FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072FB token=0x60072FB RVA=0x6C2000");
        }

        [Token(Token = "0x60072FC")]
        [Address(RVA = "0x21F2D90", Offset = "0x21F1790", VA = "0x1821F2D90")]
        internal void _003CLoadBakeDataAsync_003Eg__CompleteLoad_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072FC token=0x60072FC RVA=0x21F2D90");
        }

        [Token(Token = "0x60072FD")]
        [Address(RVA = "0x21F2DC0", Offset = "0x21F17C0", VA = "0x1821F2DC0")]
        internal void _003CLoadBakeDataAsync_003Eg__FailLoad_007C1(Exception ex)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072FD token=0x60072FD RVA=0x21F2DC0");
        }
    }

    [Token(Token = "0x200116D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4006AF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SpatialAudioDataLoader _003C_003E4__this;

        [Token(Token = "0x4006AF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SpatialAudioDataContainer dataContainer;

        [Token(Token = "0x60072FE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072FE token=0x60072FE RVA=0x6C2000");
        }

        [Token(Token = "0x60072FF")]
        [Address(RVA = "0x21F2FB0", Offset = "0x21F19B0", VA = "0x1821F2FB0")]
        internal void _003CLoadDataAsync_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072FF token=0x60072FF RVA=0x21F2FB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200116E")]
    [CompilerGenerated]
    private struct _003CLoadDataAsync_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x4006AF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4006AFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4006AFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpatialAudioDataLoader _003C_003E4__this;

        [Token(Token = "0x4006AFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x4006AFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6007300")]
        [Address(RVA = "0x21F2FE0", Offset = "0x21F19E0", VA = "0x1821F2FE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007300 token=0x6007300 RVA=0x21F2FE0");
        }

        [Token(Token = "0x6007301")]
        [Address(RVA = "0x21F36E0", Offset = "0x21F20E0", VA = "0x1821F36E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007301 token=0x6007301 RVA=0x21F36E0");
        }
    }

    [Token(Token = "0x4006AEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly string _fullPath;

    [Token(Token = "0x4006AED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly AudioBakeDataSerializer _bakeDataSerializer;

    [Token(Token = "0x4006AEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private TaskCompletionSource<bool> _dataLoadedTcs;

    [Token(Token = "0x4006AEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Coroutine _loadCoroutine;

    [Token(Token = "0x4006AF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly MonoBehaviour _runner;

    [Token(Token = "0x4006AF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_OnDataLoaded;

    [Token(Token = "0x14000138")]
    public event Action OnDataLoaded
    {
        [Token(Token = "0x60072F4")]
        [Address(RVA = "0x21F23E0", Offset = "0x21F0DE0", VA = "0x1821F23E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F4 token=0x60072F4 RVA=0x21F23E0"); }
        [Token(Token = "0x60072F5")]
        [Address(RVA = "0x21F24D0", Offset = "0x21F0ED0", VA = "0x1821F24D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F5 token=0x60072F5 RVA=0x21F24D0"); }
    }

    [Token(Token = "0x60072F3")]
    [Address(RVA = "0x21F2130", Offset = "0x21F0B30", VA = "0x1821F2130")]
    public SpatialAudioDataLoader(string dataPath, MonoBehaviour runner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F3 token=0x60072F3 RVA=0x21F2130");
    }

    [Token(Token = "0x60072F6")]
    [Address(RVA = "0x21F25C0", Offset = "0x21F0FC0", VA = "0x1821F25C0")]
    [AsyncStateMachine(typeof(_003CLoadDataAsync_003Ed__9))]
    public Task LoadDataAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F6 token=0x60072F6 RVA=0x21F25C0");
    }

    [Token(Token = "0x60072F7")]
    [Address(RVA = "0x21F27C0", Offset = "0x21F11C0", VA = "0x1821F27C0")]
    private void DataLoadedHandler(SpatialAudioDataContainer dataContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F7 token=0x60072F7 RVA=0x21F27C0");
    }

    [Token(Token = "0x60072F8")]
    [Address(RVA = "0x21F2950", Offset = "0x21F1350", VA = "0x1821F2950")]
    private void LoadRoomsAndPortals(SpatialAudioDataContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F8 token=0x60072F8 RVA=0x21F2950");
    }

    [Token(Token = "0x60072F9")]
    [Address(RVA = "0x21F2970", Offset = "0x21F1370", VA = "0x1821F2970")]
    private void LoadBakeDataAsync(
        string path,
        SpatialAudioDataContainer container,
        CancellationToken cancellationToken,
        [Optional] Action onDone
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072F9 token=0x60072F9 RVA=0x21F2970");
    }

    [Token(Token = "0x60072FA")]
    [Address(RVA = "0x21F2C80", Offset = "0x21F1680", VA = "0x1821F2C80")]
    public void StopLoadCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072FA token=0x60072FA RVA=0x21F2C80");
    }
}
