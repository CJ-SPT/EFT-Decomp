// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.AssetsManager;

[Token(Token = "0x2004107")]
public sealed class AssetsManagerCreateOperation : Operation<IAssetsManager>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004108")]
    [CompilerGenerated]
    private struct _003CCoroutine_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x4015276")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015277")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015278")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AssetsManagerSettings settings;

        [Token(Token = "0x4015279")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public AssetsManagerCreateOperation _003C_003E4__this;

        [Token(Token = "0x401527A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TasksExtensions.OperationAwaiter<BundlesManifestContainer> _003C_003Eu__1;

        [Token(Token = "0x6018CA9")]
        [Address(RVA = "0x19AC940", Offset = "0x19AB340", VA = "0x1819AC940", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA9 token=0x6018CA9 RVA=0x19AC940");
        }

        [Token(Token = "0x6018CAA")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CAA token=0x6018CAA RVA=0x9C8840");
        }
    }

    [Token(Token = "0x6018CA6")]
    [Address(RVA = "0x19AC620", Offset = "0x19AB020", VA = "0x1819AC620")]
    public static Operation<IAssetsManager> Run(AssetsManagerSettings managerSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA6 token=0x6018CA6 RVA=0x19AC620");
    }

    [Token(Token = "0x6018CA7")]
    [Address(RVA = "0x19AC6C0", Offset = "0x19AB0C0", VA = "0x1819AC6C0")]
    [AsyncStateMachine(typeof(_003CCoroutine_003Ed__1))]
    private void Coroutine(AssetsManagerSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA7 token=0x6018CA7 RVA=0x19AC6C0");
    }

    [Token(Token = "0x6018CA8")]
    [Address(RVA = "0x19AC910", Offset = "0x19AB310", VA = "0x1819AC910")]
    public AssetsManagerCreateOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CA8 token=0x6018CA8 RVA=0x19AC910");
    }
}
