// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000247")]
public class TestSetNavMeshCutter : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000248")]
    [CompilerGenerated]
    private struct _003CDoTestAsync_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x4000BE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000BE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000BE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TestSetNavMeshCutter _003C_003E4__this;

        [Token(Token = "0x4000BE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private NavMeshPath _003Cpath_003E5__2;

        [Token(Token = "0x4000BE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000CE1")]
        [Address(RVA = "0x2149270", Offset = "0x2147C70", VA = "0x182149270", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CE1 token=0x6000CE1 RVA=0x2149270");
        }

        [Token(Token = "0x6000CE2")]
        [Address(RVA = "0x2149C80", Offset = "0x2148680", VA = "0x182149C80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CE2 token=0x6000CE2 RVA=0x2149C80");
        }
    }

    [Token(Token = "0x4000BDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Transform From;

    [Token(Token = "0x4000BE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Transform To;

    [Token(Token = "0x4000BE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public Transform CutterPlace;

    [Token(Token = "0x4000BE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public NavMeshObstacle LastObstacle;

    [Token(Token = "0x6000CDE")]
    [Address(RVA = "0x2148E80", Offset = "0x2147880", VA = "0x182148E80")]
    public void DoTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDE token=0x6000CDE RVA=0x2148E80");
    }

    [Token(Token = "0x6000CDF")]
    [Address(RVA = "0x21490C0", Offset = "0x2147AC0", VA = "0x1821490C0")]
    [AsyncStateMachine(typeof(_003CDoTestAsync_003Ed__5))]
    public Task DoTestAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CDF token=0x6000CDF RVA=0x21490C0");
    }

    [Token(Token = "0x6000CE0")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TestSetNavMeshCutter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CE0 token=0x6000CE0 RVA=0x6C3700");
    }
}
