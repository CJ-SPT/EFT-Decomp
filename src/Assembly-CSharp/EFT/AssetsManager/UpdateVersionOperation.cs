// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.AssetsManager;

[Token(Token = "0x200410D")]
public sealed class UpdateVersionOperation : Operation
{
    [Serializable]
    [Token(Token = "0x200410E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4015290")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4015291")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__1_0;

        [Token(Token = "0x4015292")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<string, string> _003C_003E9__1_2;

        [Token(Token = "0x6018CB9")]
        [Address(RVA = "0x19AF0F0", Offset = "0x19ADAF0", VA = "0x1819AF0F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB9 token=0x6018CB9 RVA=0x19AF0F0");
        }

        [Token(Token = "0x6018CBA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CBA token=0x6018CBA RVA=0x6C2000");
        }

        [Token(Token = "0x6018CBB")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal string _003CCoroutine_003Eb__1_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CBB token=0x6018CBB RVA=0x7BF0C0");
        }

        [Token(Token = "0x6018CBC")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal string _003CCoroutine_003Eb__1_2(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CBC token=0x6018CBC RVA=0x7BF0C0");
        }
    }

    [Token(Token = "0x200410F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x4015293")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BundlesManifestContainer primaryManifest;

        [Token(Token = "0x4015294")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BundlesManifestContainer updateManifest;

        [Token(Token = "0x6018CBD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CBD token=0x6018CBD RVA=0x6C2000");
        }

        [Token(Token = "0x6018CBE")]
        [Address(RVA = "0x19AF190", Offset = "0x19ADB90", VA = "0x1819AF190")]
        internal Hash128 _003CCoroutine_003Eb__1(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CBE token=0x6018CBE RVA=0x19AF190");
        }

        [Token(Token = "0x6018CBF")]
        [Address(RVA = "0x19AF240", Offset = "0x19ADC40", VA = "0x1819AF240")]
        internal Hash128 _003CCoroutine_003Eb__3(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CBF token=0x6018CBF RVA=0x19AF240");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2004110")]
    [CompilerGenerated]
    private struct _003CCoroutine_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x4015295")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4015296")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4015297")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BundlesManifestContainer primaryManifest;

        [Token(Token = "0x4015298")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BundlesManifestContainer updateManifest;

        [Token(Token = "0x4015299")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string primaryPath;

        [Token(Token = "0x401529A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public UpdateVersionOperation _003C_003E4__this;

        [Token(Token = "0x401529B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private _003C_003Ec__DisplayClass1_0 _003C_003E8__1;

        [Token(Token = "0x401529C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Dictionary<string, Hash128> _003CdiskBundles_003E5__2;

        [Token(Token = "0x401529D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private bool _003Cupdate_003E5__3;

        [Token(Token = "0x401529E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private Dictionary<string, Hash128>.Enumerator _003C_003E7__wrap3;

        [Token(Token = "0x401529F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private KeyValuePair<string, Hash128> _003CserverBundle_003E5__5;

        [Token(Token = "0x40152A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private TasksExtensions.OperationAwaiter<byte[]> _003C_003Eu__1;

        [Token(Token = "0x6018CC0")]
        [Address(RVA = "0x19AF2F0", Offset = "0x19ADCF0", VA = "0x1819AF2F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CC0 token=0x6018CC0 RVA=0x19AF2F0");
        }

        [Token(Token = "0x6018CC1")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CC1 token=0x6018CC1 RVA=0x9C8840");
        }
    }

    [Token(Token = "0x6018CB5")]
    [Address(RVA = "0x19AEBF0", Offset = "0x19AD5F0", VA = "0x1819AEBF0")]
    internal static Operation Run(
        BundlesManifestContainer primaryManifest,
        string primaryPath,
        BundlesManifestContainer updateManifest,
        string updatePath
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB5 token=0x6018CB5 RVA=0x19AEBF0");
    }

    [Token(Token = "0x6018CB6")]
    [Address(RVA = "0x19AEC90", Offset = "0x19AD690", VA = "0x1819AEC90")]
    [AsyncStateMachine(typeof(_003CCoroutine_003Ed__1))]
    private void Coroutine(
        BundlesManifestContainer primaryManifest,
        string primaryPath,
        BundlesManifestContainer updateManifest,
        string updatePath
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB6 token=0x6018CB6 RVA=0x19AEC90");
    }

    [Token(Token = "0x6018CB7")]
    [Address(RVA = "0x19AEF80", Offset = "0x19AD980", VA = "0x1819AEF80")]
    private void Save(string name, string primaryPath, byte[] bytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB7 token=0x6018CB7 RVA=0x19AEF80");
    }

    [Token(Token = "0x6018CB8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UpdateVersionOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018CB8 token=0x6018CB8 RVA=0x6C2000");
    }
}
