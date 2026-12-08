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

[Token(Token = "0x2004109")]
public sealed class LoadBundleManifestWithUpdateOperation : Operation<BundlesManifestContainer>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200410A")]
    [CompilerGenerated]
    private struct _003CCoroutine_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x401527B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401527C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401527D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string downloadingUrl;

        [Token(Token = "0x401527E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string bundleName;

        [Token(Token = "0x401527F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string assetName;

        [Token(Token = "0x4015280")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public string updateUrl;

        [Token(Token = "0x4015281")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public LoadBundleManifestWithUpdateOperation _003C_003E4__this;

        [Token(Token = "0x4015282")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TasksExtensions.OperationAwaiter<BundlesManifestContainer> _003C_003Eu__1;

        [Token(Token = "0x4015283")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private BundlesManifestContainer _003Cmanifest_003E5__2;

        [Token(Token = "0x4015284")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private BundlesManifestContainer _003CupdateManifest_003E5__3;

        [Token(Token = "0x4015285")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__2;

        [Token(Token = "0x6018CAE")]
        [Address(RVA = "0x19AD230", Offset = "0x19ABC30", VA = "0x1819AD230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CAE token=0x6018CAE RVA=0x19AD230");
        }

        [Token(Token = "0x6018CAF")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CAF token=0x6018CAF RVA=0x9C8840");
        }
    }

    [Token(Token = "0x6018CAB")]
    [Address(RVA = "0x19ACDE0", Offset = "0x19AB7E0", VA = "0x1819ACDE0")]
    public static Operation<BundlesManifestContainer> Run(AssetsManagerSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CAB token=0x6018CAB RVA=0x19ACDE0");
    }

    [Token(Token = "0x6018CAC")]
    [Address(RVA = "0x19ACED0", Offset = "0x19AB8D0", VA = "0x1819ACED0")]
    [AsyncStateMachine(typeof(_003CCoroutine_003Ed__1))]
    private void Coroutine(string downloadingUrl, string bundleName, string assetName, string updateUrl)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CAC token=0x6018CAC RVA=0x19ACED0");
    }

    [Token(Token = "0x6018CAD")]
    [Address(RVA = "0x19AD200", Offset = "0x19ABC00", VA = "0x1819AD200")]
    public LoadBundleManifestWithUpdateOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CAD token=0x6018CAD RVA=0x19AD200");
    }
}
