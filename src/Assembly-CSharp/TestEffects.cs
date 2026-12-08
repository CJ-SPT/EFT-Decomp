// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.AssetsManager;
using Il2CppDummyDll;
using Systems.Effects;
using UnityEngine;

[Token(Token = "0x2000E16")]
public class TestEffects : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000E17")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x40055D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40055DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40055DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TestEffects _003C_003E4__this;

        [Token(Token = "0x40055DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TasksExtensions.OperationAwaiter<IAssetsManager> _003C_003Eu__1;

        [Token(Token = "0x40055DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TasksExtensions.OperationAwaiter<object> _003C_003Eu__2;

        [Token(Token = "0x6005FDB")]
        [Address(RVA = "0x2008DC0", Offset = "0x20077C0", VA = "0x182008DC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FDB token=0x6005FDB RVA=0x2008DC0");
        }

        [Token(Token = "0x6005FDC")]
        [Address(RVA = "0x2009720", Offset = "0x2008120", VA = "0x182009720", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FDC token=0x6005FDC RVA=0x2009720");
        }
    }

    [Token(Token = "0x40055D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public int ID;

    [Token(Token = "0x40055D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Camera Camera;

    [Token(Token = "0x40055D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public Effects Effects;

    [Token(Token = "0x40055D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private LightPool _lightPool;

    [Token(Token = "0x6005FD8")]
    [Address(RVA = "0x2008800", Offset = "0x2007200", VA = "0x182008800")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__4))]
    private Task Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD8 token=0x6005FD8 RVA=0x2008800");
    }

    [Token(Token = "0x6005FD9")]
    [Address(RVA = "0x20089B0", Offset = "0x20073B0", VA = "0x1820089B0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FD9 token=0x6005FD9 RVA=0x20089B0");
    }

    [Token(Token = "0x6005FDA")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TestEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FDA token=0x6005FDA RVA=0x6C3700");
    }
}
