// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Resources;
using EFT;
using EFT.AssetsManager;
using EFT.InputSystem;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

[Token(Token = "0x2000ABA")]
public class UtilityApplication : ClientApplication<ClientBackEndEmulator.ClientBackendSessionEmulator>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000ABB")]
    [CompilerGenerated]
    private struct _003CStartJob_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x40040B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40040B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40040B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UtilityApplication _003C_003E4__this;

        [Token(Token = "0x40040B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ClientApplicationInitOperation _003CinitOperation_003E5__2;

        [Token(Token = "0x40040B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ClientLoginResult _003CloginResult_003E5__3;

        [Token(Token = "0x40040B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEasyAssets _003CeasyAssets_003E5__4;

        [Token(Token = "0x40040B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private ObjectsFactory _003CobjectsFactory_003E5__5;

        [Token(Token = "0x40040B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private ItemIconCreator _003CiconCreator_003E5__6;

        [Token(Token = "0x40040BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TasksExtensions.OperationAwaiter<IAssetsManager, InputTree> _003C_003Eu__1;

        [Token(Token = "0x40040BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<Result<ClientLoginResult>> _003C_003Eu__2;

        [Token(Token = "0x40040BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__3;

        [Token(Token = "0x40040BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter _003C_003Eu__4;

        [Token(Token = "0x40040BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<ItemFactory> _003C_003Eu__5;

        [Token(Token = "0x40040BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private TaskAwaiter<GlobalConfigurationResponse> _003C_003Eu__6;

        [Token(Token = "0x6004B62")]
        [Address(RVA = "0x1E16FE0", Offset = "0x1E159E0", VA = "0x181E16FE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B62 token=0x6004B62 RVA=0x1E16FE0");
        }

        [Token(Token = "0x6004B63")]
        [Address(RVA = "0x1E18690", Offset = "0x1E17090", VA = "0x181E18690", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B63 token=0x6004B63 RVA=0x1E18690");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000ABC")]
    [CompilerGenerated]
    private struct _003CStartTask_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x40040C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40040C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40040C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UtilityApplication _003C_003E4__this;

        [Token(Token = "0x40040C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6004B64")]
        [Address(RVA = "0x1E186F0", Offset = "0x1E170F0", VA = "0x181E186F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B64 token=0x6004B64 RVA=0x1E186F0");
        }

        [Token(Token = "0x6004B65")]
        [Address(RVA = "0x1E18CC0", Offset = "0x1E176C0", VA = "0x181E18CC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B65 token=0x6004B65 RVA=0x1E18CC0");
        }
    }

    [Token(Token = "0x40040AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private string _locale;

    [Token(Token = "0x40040AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private bool _loadTemplatesFromBackend;

    [Token(Token = "0x40040B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x61")]
    [SerializeField]
    private bool _dropCache;

    [Token(Token = "0x40040B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    protected ItemFactory ItemFactory;

    [Token(Token = "0x6004B5E")]
    [Address(RVA = "0x1E16B40", Offset = "0x1E15540", VA = "0x181E16B40", Slot = "11")]
    [AsyncStateMachine(typeof(_003CStartTask_003Ed__4))]
    protected override Task StartTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B5E token=0x6004B5E RVA=0x1E16B40");
    }

    [Token(Token = "0x6004B5F")]
    [Address(RVA = "0x1E16CF0", Offset = "0x1E156F0", VA = "0x181E16CF0")]
    [AsyncStateMachine(typeof(_003CStartJob_003Ed__5))]
    private Task StartJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B5F token=0x6004B5F RVA=0x1E16CF0");
    }

    [Token(Token = "0x6004B60")]
    [Address(RVA = "0x1E16EC0", Offset = "0x1E158C0", VA = "0x181E16EC0")]
    public UtilityApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B60 token=0x6004B60 RVA=0x1E16EC0");
    }

    [Token(Token = "0x6004B61")]
    [Address(RVA = "0x1E16FA0", Offset = "0x1E159A0", VA = "0x181E16FA0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B61 token=0x6004B61 RVA=0x1E16FA0");
    }
}
