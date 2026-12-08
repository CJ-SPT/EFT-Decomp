// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.DependencyManager;
using Diz.Resources;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001D7A")]
public class BundlesLoadApplication : AbstractApplication
{
    [Serializable]
    [Token(Token = "0x2001D7B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400ACAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400ACB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Action<float> _003C_003E9__18_0;

        [Token(Token = "0x400ACB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Action<float> _003C_003E9__18_1;

        [Token(Token = "0x400ACB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<JsonLootItem, Item> _003C_003E9__21_0;

        [Token(Token = "0x400ACB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<string, ItemPreset>, Item> _003C_003E9__21_1;

        [Token(Token = "0x400ACB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<Item, bool> _003C_003E9__21_3;

        [Token(Token = "0x400ACB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Item, IEnumerable<ResourceKey>> _003C_003E9__21_4;

        [Token(Token = "0x600C1F2")]
        [Address(RVA = "0x97C430", Offset = "0x97AE30", VA = "0x18097C430")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F2 token=0x600C1F2 RVA=0x97C430");
        }

        [Token(Token = "0x600C1F3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F3 token=0x600C1F3 RVA=0x6C2000");
        }

        [Token(Token = "0x600C1F4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CUpdate_003Eb__18_0(float f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F4 token=0x600C1F4 RVA=0x6C2000");
        }

        [Token(Token = "0x600C1F5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CUpdate_003Eb__18_1(float f)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F5 token=0x600C1F5 RVA=0x6C2000");
        }

        [Token(Token = "0x600C1F6")]
        [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
        internal Item _003CLoadLootRun_003Eb__21_0(JsonLootItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F6 token=0x600C1F6 RVA=0x76A280");
        }

        [Token(Token = "0x600C1F7")]
        [Address(RVA = "0x97C4D0", Offset = "0x97AED0", VA = "0x18097C4D0")]
        internal Item _003CLoadLootRun_003Eb__21_1(KeyValuePair<string, ItemPreset> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F7 token=0x600C1F7 RVA=0x97C4D0");
        }

        [Token(Token = "0x600C1F8")]
        [Address(RVA = "0x97C520", Offset = "0x97AF20", VA = "0x18097C520")]
        internal bool _003CLoadLootRun_003Eb__21_3(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F8 token=0x600C1F8 RVA=0x97C520");
        }

        [Token(Token = "0x600C1F9")]
        [Address(RVA = "0x97C5A0", Offset = "0x97AFA0", VA = "0x18097C5A0")]
        internal IEnumerable<ResourceKey> _003CLoadLootRun_003Eb__21_4(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F9 token=0x600C1F9 RVA=0x97C5A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D7C")]
    [CompilerGenerated]
    private struct _003CLoadBundles_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x400ACB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ACB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ACB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DependencyGraph<IEasyBundle>.Token poolBundles;

        [Token(Token = "0x400ACB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C1FA")]
        [Address(RVA = "0x97C5F0", Offset = "0x97AFF0", VA = "0x18097C5F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1FA token=0x600C1FA RVA=0x97C5F0");
        }

        [Token(Token = "0x600C1FB")]
        [Address(RVA = "0x97C950", Offset = "0x97B350", VA = "0x18097C950", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1FB token=0x600C1FB RVA=0x97C950");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D7D")]
    [CompilerGenerated]
    private struct _003CLoadLootRun_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x400ACBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ACBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ACBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BundlesLoadApplication _003C_003E4__this;

        [Token(Token = "0x400ACBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ClientBackEndEmulator _003Cbackend_003E5__2;

        [Token(Token = "0x400ACBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private ClientBackEndEmulator.ClientBackendSessionEmulator _003Csession_003E5__3;

        [Token(Token = "0x400ACBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private ItemFactory _003CitemFactory_003E5__4;

        [Token(Token = "0x400ACC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private GlobalConfigurationResponse _003CglobalConfiguration_003E5__5;

        [Token(Token = "0x400ACC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Result<ClientLoginResult>> _003C_003Eu__1;

        [Token(Token = "0x400ACC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x400ACC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<ItemFactory> _003C_003Eu__3;

        [Token(Token = "0x600C1FC")]
        [Address(RVA = "0x97C9B0", Offset = "0x97B3B0", VA = "0x18097C9B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1FC token=0x600C1FC RVA=0x97C9B0");
        }

        [Token(Token = "0x600C1FD")]
        [Address(RVA = "0x97E5C0", Offset = "0x97CFC0", VA = "0x18097E5C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1FD token=0x600C1FD RVA=0x97E5C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D7E")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400ACC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ACC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ACC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BundlesLoadApplication _003C_003E4__this;

        [Token(Token = "0x400ACC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IEasyAssets> _003C_003Eu__1;

        [Token(Token = "0x400ACC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TasksExtensions.OperationAwaiter<IAssetsManager> _003C_003Eu__2;

        [Token(Token = "0x400ACC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x600C1FE")]
        [Address(RVA = "0x97E620", Offset = "0x97D020", VA = "0x18097E620", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1FE token=0x600C1FE RVA=0x97E620");
        }

        [Token(Token = "0x600C1FF")]
        [Address(RVA = "0x97ED70", Offset = "0x97D770", VA = "0x18097ED70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1FF token=0x600C1FF RVA=0x97ED70");
        }
    }

    [Token(Token = "0x400ACA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public string BundleName;

    [Token(Token = "0x400ACA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public string BundleName1;

    [Token(Token = "0x400ACA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private IEasyAssets _easyAssets;

    [Token(Token = "0x400ACA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Task _loadJob;

    [Token(Token = "0x400ACA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private GameObject _item;

    [Token(Token = "0x400ACA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public string LocationLootFile;

    [Token(Token = "0x400ACA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public bool LoadAllLoot;

    [Token(Token = "0x400ACA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private string _labelString;

    [Token(Token = "0x400ACAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private int _maxConcurrentLoadOperations;

    [Token(Token = "0x400ACAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private BundleLock _bundleLock;

    [Token(Token = "0x400ACAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private LocationSettings.Location _location;

    [Token(Token = "0x400ACAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public bool LoadLootFromTheStart;

    [Token(Token = "0x400ACAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public string _itemTemplateId;

    [Token(Token = "0x17001CE3")]
    protected override EUpdateQueue PlayerUpdateQueue
    {
        [Token(Token = "0x600C1E4")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E4 token=0x600C1E4 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x600C1E5")]
    [Address(RVA = "0x97B080", Offset = "0x979A80", VA = "0x18097B080", Slot = "6")]
    protected override LogConfiguration CreateLogConfiguration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E5 token=0x600C1E5 RVA=0x97B080");
    }

    [Token(Token = "0x600C1E6")]
    [Address(RVA = "0x97B0D0", Offset = "0x979AD0", VA = "0x18097B0D0", Slot = "11")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__3))]
    protected virtual Task Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E6 token=0x600C1E6 RVA=0x97B0D0");
    }

    [Token(Token = "0x600C1E7")]
    [Address(RVA = "0x97B280", Offset = "0x979C80", VA = "0x18097B280")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E7 token=0x600C1E7 RVA=0x97B280");
    }

    [Token(Token = "0x600C1E8")]
    [Address(RVA = "0x97B370", Offset = "0x979D70", VA = "0x18097B370", Slot = "10")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E8 token=0x600C1E8 RVA=0x97B370");
    }

    [Token(Token = "0x600C1E9")]
    [Address(RVA = "0x97B930", Offset = "0x97A330", VA = "0x18097B930")]
    [AsyncStateMachine(typeof(_003CLoadBundles_003Ed__19))]
    private static Task LoadBundles(DependencyGraph<IEasyBundle>.Token poolBundles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1E9 token=0x600C1E9 RVA=0x97B930");
    }

    [Token(Token = "0x600C1EA")]
    [Address(RVA = "0x97BAE0", Offset = "0x97A4E0", VA = "0x18097BAE0")]
    protected void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1EA token=0x600C1EA RVA=0x97BAE0");
    }

    [Token(Token = "0x600C1EB")]
    [Address(RVA = "0x97BBE0", Offset = "0x97A5E0", VA = "0x18097BBE0")]
    [AsyncStateMachine(typeof(_003CLoadLootRun_003Ed__21))]
    private Task LoadLootRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1EB token=0x600C1EB RVA=0x97BBE0");
    }

    [Token(Token = "0x600C1EC")]
    [Address(RVA = "0x97BDA0", Offset = "0x97A7A0", VA = "0x18097BDA0")]
    private void Log(string log)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1EC token=0x600C1EC RVA=0x97BDA0");
    }

    [Token(Token = "0x600C1ED")]
    [Address(RVA = "0x97BE50", Offset = "0x97A850", VA = "0x18097BE50")]
    private void CreateItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1ED token=0x600C1ED RVA=0x97BE50");
    }

    [Token(Token = "0x600C1EE")]
    [Address(RVA = "0x97BFD0", Offset = "0x97A9D0", VA = "0x18097BFD0")]
    private void ReturnItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1EE token=0x600C1EE RVA=0x97BFD0");
    }

    [Token(Token = "0x600C1EF")]
    [Address(RVA = "0x97C120", Offset = "0x97AB20", VA = "0x18097C120")]
    public BundlesLoadApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1EF token=0x600C1EF RVA=0x97C120");
    }

    [Token(Token = "0x600C1F0")]
    [Address(RVA = "0x97C1F0", Offset = "0x97ABF0", VA = "0x18097C1F0")]
    [CompilerGenerated]
    private bool _003CLoadLootRun_003Eb__21_2(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F0 token=0x600C1F0 RVA=0x97C1F0");
    }

    [Token(Token = "0x600C1F1")]
    [Address(RVA = "0x97C330", Offset = "0x97AD30", VA = "0x18097C330")]
    [CompilerGenerated]
    private void _003CLoadLootRun_003Eb__21_5(InitLevelProgress p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1F1 token=0x600C1F1 RVA=0x97C330");
    }
}
