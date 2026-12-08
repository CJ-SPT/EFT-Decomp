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
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Build.Pipeline;

namespace Diz.Resources;

[Token(Token = "0x2000008")]
public sealed class EasyAssets : MonoBehaviour, IEasyAssets
{
    [Token(Token = "0x2000009")]
    private struct IntermediateBundleDetails
    {
        [Token(Token = "0x4000008")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string FileName;

        [Token(Token = "0x4000009")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public uint Crc;

        [Token(Token = "0x400000A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string[] Dependencies;
    }

    [Serializable]
    [Token(Token = "0x200000A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400000B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400000C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<string, IntermediateBundleDetails>, string> _003C_003E9__9_0;

        [Token(Token = "0x400000D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<string, IntermediateBundleDetails>, BundleDetails> _003C_003E9__9_1;

        [Token(Token = "0x6000015")]
        [Address(RVA = "0x2811F00", Offset = "0x2810900", VA = "0x182811F00")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x2811F00");
        }

        [Token(Token = "0x6000016")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x6C2000");
        }

        [Token(Token = "0x6000017")]
        [Address(RVA = "0x2811FA0", Offset = "0x28109A0", VA = "0x182811FA0")]
        internal string _003CInit_003Eb__9_0(KeyValuePair<string, IntermediateBundleDetails> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x2811FA0");
        }

        [Token(Token = "0x6000018")]
        [Address(RVA = "0x2811FE0", Offset = "0x28109E0", VA = "0x182811FE0")]
        internal BundleDetails _003CInit_003Eb__9_1(KeyValuePair<string, IntermediateBundleDetails> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x2811FE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000B")]
    [CompilerGenerated]
    private struct _003CCreate_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x400000E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400000F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<EasyAssets> _003C_003Et__builder;

        [Token(Token = "0x4000010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameObject gameObject;

        [Token(Token = "0x4000011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IBundleLock bundleLock;

        [Token(Token = "0x4000012")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string defaultKey;

        [Token(Token = "0x4000013")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string rootPath;

        [Token(Token = "0x4000014")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public string platformName;

        [Token(Token = "0x4000015")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Func<string, bool> shouldExclude;

        [Token(Token = "0x4000016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Func<string, Task> bundleCheck;

        [Token(Token = "0x4000017")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private EasyAssets _003CeasyAssets_003E5__2;

        [Token(Token = "0x4000018")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000019")]
        [Address(RVA = "0x2812110", Offset = "0x2810B10", VA = "0x182812110", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x2812110");
        }

        [Token(Token = "0x600001A")]
        [Address(RVA = "0x28124F0", Offset = "0x2810EF0", VA = "0x1828124F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x28124F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000C")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x4000019")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400001A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400001B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string rootPath;

        [Token(Token = "0x400001C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string platformName;

        [Token(Token = "0x400001D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EasyAssets _003C_003E4__this;

        [Token(Token = "0x400001E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public IBundleLock bundleLock;

        [Token(Token = "0x400001F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Func<string, Task> bundleCheck;

        [Token(Token = "0x4000020")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public string defaultKey;

        [Token(Token = "0x4000021")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Func<string, bool> shouldExclude;

        [Token(Token = "0x4000022")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private string _003Cpath_003E5__2;

        [Token(Token = "0x4000023")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private string[] _003CbundleNames_003E5__3;

        [Token(Token = "0x4000024")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private int _003Ci_003E5__4;

        [Token(Token = "0x4000025")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private object _003C_003Eu__1;

        [Token(Token = "0x600001B")]
        [Address(RVA = "0x2812560", Offset = "0x2810F60", VA = "0x182812560", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x2812560");
        }

        [Token(Token = "0x600001C")]
        [Address(RVA = "0x2813320", Offset = "0x2811D20", VA = "0x182813320", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x2813320");
        }
    }

    [Token(Token = "0x4000004")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public List<string> Log;

    [Token(Token = "0x4000005")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private DependencyGraph<IEasyBundle> System__BackingField;

    [Token(Token = "0x4000006")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private EasyBundle[] _bundles;

    [Token(Token = "0x4000007")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public CompatibilityAssetBundleManifest Manifest;

    [Token(Token = "0x17000007")]
    public DependencyGraph<IEasyBundle> System
    {
        [Token(Token = "0x600000F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x7246A0"); }
        [Token(Token = "0x6000010")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x7246B0"); }
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x2811640", Offset = "0x2810040", VA = "0x182811640")]
    [AsyncStateMachine(typeof(_003CCreate_003Ed__8))]
    public static Task<EasyAssets> Create(
        GameObject gameObject,
        [CanBeNull] IBundleLock bundleLock,
        string defaultKey,
        string rootPath,
        string platformName,
        [CanBeNull] Func<string, bool> shouldExclude,
        [CanBeNull] Func<string, Task> bundleCheck
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x2811640");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x28119F0", Offset = "0x28103F0", VA = "0x1828119F0")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__9))]
    private Task Init(
        [CanBeNull] IBundleLock bundleLock,
        string defaultKey,
        string rootPath,
        string platformName,
        [CanBeNull] Func<string, bool> shouldExclude,
        [CanBeNull] Func<string, Task> bundleCheck
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x28119F0");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x2811DB0", Offset = "0x28107B0", VA = "0x182811DB0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x2811DB0");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x2811E00", Offset = "0x2810800", VA = "0x182811E00")]
    public EasyAssets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x2811E00");
    }
}
