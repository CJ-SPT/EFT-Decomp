// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT.AssetsManager;

[Token(Token = "0x200410B")]
public sealed class LoadBundleManifestOperation : Operation<BundlesManifestContainer>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200410C")]
    [CompilerGenerated]
    private struct _003CCoroutine_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x4015286")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015287")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015288")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LoadBundleManifestOperation _003C_003E4__this;

        [Token(Token = "0x4015289")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string path;

        [Token(Token = "0x401528A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string bundleName;

        [Token(Token = "0x401528B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public string assetName;

        [Token(Token = "0x401528C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private string _003Curl_003E5__2;

        [Token(Token = "0x401528D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private UnityWebRequest _003Cuwr_003E5__3;

        [Token(Token = "0x401528E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x401528F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private AssetBundleRequest _003Crequest_003E5__4;

        [Token(Token = "0x6018CB3")]
        [Address(RVA = "0x19ADC70", Offset = "0x19AC670", VA = "0x1819ADC70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB3 token=0x6018CB3 RVA=0x19ADC70");
        }

        [Token(Token = "0x6018CB4")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB4 token=0x6018CB4 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x6018CB0")]
    [Address(RVA = "0x19AD8B0", Offset = "0x19AC2B0", VA = "0x1819AD8B0")]
    public static Operation<BundlesManifestContainer> Run(string path, string bandleName, string assetName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB0 token=0x6018CB0 RVA=0x19AD8B0");
    }

    [Token(Token = "0x6018CB1")]
    [Address(RVA = "0x19AD960", Offset = "0x19AC360", VA = "0x1819AD960")]
    [AsyncStateMachine(typeof(_003CCoroutine_003Ed__1))]
    private void Coroutine(string path, string bundleName, string assetName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB1 token=0x6018CB1 RVA=0x19AD960");
    }

    [Token(Token = "0x6018CB2")]
    [Address(RVA = "0x19ADC40", Offset = "0x19AC640", VA = "0x1819ADC40")]
    public LoadBundleManifestOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB2 token=0x6018CB2 RVA=0x19ADC40");
    }
}
