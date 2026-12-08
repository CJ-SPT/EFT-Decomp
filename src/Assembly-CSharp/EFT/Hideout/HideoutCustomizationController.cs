// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.DependencyManager;
using Diz.LanguageExtensions;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024F2")]
public sealed class HideoutCustomizationController
{
    [Token(Token = "0x20024F3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x400D0A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MongoID itemId;

        [Token(Token = "0x600E888")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E888 token=0x600E888 RVA=0x6C2000");
        }

        [Token(Token = "0x600E889")]
        [Address(RVA = "0xCFC4B0", Offset = "0xCFAEB0", VA = "0x180CFC4B0")]
        internal bool _003CInstallCustomization_003Eb__0(HideoutCustomizationItem i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E889 token=0x600E889 RVA=0xCFC4B0");
        }
    }

    [Token(Token = "0x20024F4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass36_0
    {
        [Token(Token = "0x400D0A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutCustomizationController _003C_003E4__this;

        [Token(Token = "0x400D0A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public HideoutCustomizationGlobalOffer globalOffer;

        [Token(Token = "0x400D0A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MongoID? lastSelected;

        [Token(Token = "0x600E88A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E88A token=0x600E88A RVA=0x6C2000");
        }

        [Token(Token = "0x600E88B")]
        [Address(RVA = "0xCFC5A0", Offset = "0xCFAFA0", VA = "0x180CFC5A0")]
        internal void _003CInstallCustomization_003Eb__0(IResult res)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E88B token=0x600E88B RVA=0xCFC5A0");
        }
    }

    [Token(Token = "0x20024F5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [Token(Token = "0x400D0A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MongoID? foundItemId;

        [Token(Token = "0x600E88C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E88C token=0x600E88C RVA=0x6C2000");
        }

        [Token(Token = "0x600E88D")]
        [Address(RVA = "0xCFC750", Offset = "0xCFB150", VA = "0x180CFC750")]
        internal bool _003CGetStartupCustomizationAssetKey_003Eb__0(HideoutCustomizationGlobalOffer offer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E88D token=0x600E88D RVA=0xCFC750");
        }
    }

    [Token(Token = "0x20024F6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x400D0A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string id;

        [Token(Token = "0x600E88E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E88E token=0x600E88E RVA=0x6C2000");
        }

        [Token(Token = "0x600E88F")]
        [Address(RVA = "0xCFC870", Offset = "0xCFB270", VA = "0x180CFC870")]
        internal bool _003CGetSpawnPoint_003Eb__0(KeyValuePair<string, HideoutCustomizationItemModelSpawnPoint> p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E88F token=0x600E88F RVA=0xCFC870");
        }
    }

    [Token(Token = "0x20024F7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass41_0
    {
        [Token(Token = "0x400D0A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EHideoutCustomizationType customizationType;

        [Token(Token = "0x600E890")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass41_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E890 token=0x600E890 RVA=0x6C2000");
        }

        [Token(Token = "0x600E891")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CGetSlotOffers_003Eb__0(HideoutCustomizationSlotOffer o)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E891 token=0x600E891 RVA=0xCFC900");
        }
    }

    [Token(Token = "0x20024F8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_0
    {
        [Token(Token = "0x400D0A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EHideoutCustomizationType customizationType;

        [Token(Token = "0x600E892")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass42_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E892 token=0x600E892 RVA=0x6C2000");
        }

        [Token(Token = "0x600E893")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CGetGlobalOffers_003Eb__0(HideoutCustomizationGlobalOffer o)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E893 token=0x600E893 RVA=0xCFC900");
        }
    }

    [Token(Token = "0x20024F9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass50_0
    {
        [Token(Token = "0x400D0A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MongoID? itemId;

        [Token(Token = "0x600E894")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass50_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E894 token=0x600E894 RVA=0x6C2000");
        }

        [Token(Token = "0x600E895")]
        [Address(RVA = "0xCFC920", Offset = "0xCFB320", VA = "0x180CFC920")]
        internal bool _003CGetInstalledItemsPack_003Eb__0(HideoutCustomizationItem i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E895 token=0x600E895 RVA=0xCFC920");
        }
    }

    [Token(Token = "0x20024FA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_0
    {
        [Token(Token = "0x400D0A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MongoID? itemId;

        [Token(Token = "0x600E896")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E896 token=0x600E896 RVA=0x6C2000");
        }

        [Token(Token = "0x600E897")]
        [Address(RVA = "0xCFCA40", Offset = "0xCFB440", VA = "0x180CFCA40")]
        internal bool _003CFindBundleKey_003Eb__0(HideoutCustomizationItem i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E897 token=0x600E897 RVA=0xCFCA40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024FB")]
    [CompilerGenerated]
    private struct _003CClear_003Ed__56 : IAsyncStateMachine
    {
        [Token(Token = "0x400D0AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D0AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D0AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutCustomizationController _003C_003E4__this;

        [Token(Token = "0x400D0AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E898")]
        [Address(RVA = "0xCFCB60", Offset = "0xCFB560", VA = "0x180CFCB60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E898 token=0x600E898 RVA=0xCFCB60");
        }

        [Token(Token = "0x600E899")]
        [Address(RVA = "0xCFD060", Offset = "0xCFBA60", VA = "0x180CFD060", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E899 token=0x600E899 RVA=0xCFD060");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024FC")]
    [CompilerGenerated]
    private struct _003CCollectSelectedBundleKeys_003Ed__52 : IAsyncStateMachine
    {
        [Token(Token = "0x400D0AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D0AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D0B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutCustomizationController _003C_003E4__this;

        [Token(Token = "0x400D0B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<DependencyGraph<Diz.Resources.IEasyBundle>.Token> _003C_003Eu__1;

        [Token(Token = "0x600E89A")]
        [Address(RVA = "0xCFD0C0", Offset = "0xCFBAC0", VA = "0x180CFD0C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E89A token=0x600E89A RVA=0xCFD0C0");
        }

        [Token(Token = "0x600E89B")]
        [Address(RVA = "0xCFD890", Offset = "0xCFC290", VA = "0x180CFD890", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E89B token=0x600E89B RVA=0xCFD890");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024FD")]
    [CompilerGenerated]
    private struct _003CInstallCustomization_003Ed__33 : IAsyncStateMachine
    {
        [Token(Token = "0x400D0B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D0B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D0B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutCustomizationController _003C_003E4__this;

        [Token(Token = "0x400D0B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Dictionary<EHideoutCustomizationType, MongoID?> customizationPack;

        [Token(Token = "0x400D0B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CompoundItem stash;

        [Token(Token = "0x400D0B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E89C")]
        [Address(RVA = "0xCFD8F0", Offset = "0xCFC2F0", VA = "0x180CFD8F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E89C token=0x600E89C RVA=0xCFD8F0");
        }

        [Token(Token = "0x600E89D")]
        [Address(RVA = "0xCFDDD0", Offset = "0xCFC7D0", VA = "0x180CFDDD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E89D token=0x600E89D RVA=0xCFDDD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024FE")]
    [CompilerGenerated]
    private struct _003CInstallSelectedCustomization_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x400D0B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D0B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D0BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutCustomizationController _003C_003E4__this;

        [Token(Token = "0x400D0BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private MongoID? _003CfloorItemId_003E5__2;

        [Token(Token = "0x400D0BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private MongoID? _003CwallItemId_003E5__3;

        [Token(Token = "0x400D0BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private MongoID? _003CceilingItemId_003E5__4;

        [Token(Token = "0x400D0BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private MongoID? _003CmarkItemId_003E5__5;

        [Token(Token = "0x400D0BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private TaskAwaiter<DependencyGraph<Diz.Resources.IEasyBundle>.Token> _003C_003Eu__1;

        [Token(Token = "0x600E89E")]
        [Address(RVA = "0xCFDE30", Offset = "0xCFC830", VA = "0x180CFDE30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E89E token=0x600E89E RVA=0xCFDE30");
        }

        [Token(Token = "0x600E89F")]
        [Address(RVA = "0xCFE3A0", Offset = "0xCFCDA0", VA = "0x180CFE3A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E89F token=0x600E89F RVA=0xCFE3A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024FF")]
    [CompilerGenerated]
    private struct _003CLoadAllBundles_003Ed__54 : IAsyncStateMachine
    {
        [Token(Token = "0x400D0C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D0C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D0C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutCustomizationController _003C_003E4__this;

        [Token(Token = "0x400D0C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action callback;

        [Token(Token = "0x400D0C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<DependencyGraph<Diz.Resources.IEasyBundle>.Token> _003C_003Eu__1;

        [Token(Token = "0x600E8A0")]
        [Address(RVA = "0xCFE400", Offset = "0xCFCE00", VA = "0x180CFE400", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8A0 token=0x600E8A0 RVA=0xCFE400");
        }

        [Token(Token = "0x600E8A1")]
        [Address(RVA = "0xCFE760", Offset = "0xCFD160", VA = "0x180CFE760", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8A1 token=0x600E8A1 RVA=0xCFE760");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002500")]
    [CompilerGenerated]
    private struct _003CLoadBundles_003Ed__55 : IAsyncStateMachine
    {
        [Token(Token = "0x400D0C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D0C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<DependencyGraph<Diz.Resources.IEasyBundle>.Token> _003C_003Et__builder;

        [Token(Token = "0x400D0C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IEnumerable<string> bundleKeys;

        [Token(Token = "0x400D0C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private DependencyGraph<Diz.Resources.IEasyBundle>.Token _003Cbundles_003E5__2;

        [Token(Token = "0x400D0C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E8A2")]
        [Address(RVA = "0xCFE7C0", Offset = "0xCFD1C0", VA = "0x180CFE7C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8A2 token=0x600E8A2 RVA=0xCFE7C0");
        }

        [Token(Token = "0x600E8A3")]
        [Address(RVA = "0xCFEC40", Offset = "0xCFD640", VA = "0x180CFEC40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8A3 token=0x600E8A3 RVA=0xCFEC40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002501")]
    [CompilerGenerated]
    private struct _003CWaitCanSelect_003Ed__46 : IAsyncStateMachine
    {
        [Token(Token = "0x400D0CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D0CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D0CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutCustomizationController _003C_003E4__this;

        [Token(Token = "0x400D0CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public OperationResult<IItemOperationResult> quickFindResult;

        [Token(Token = "0x400D0CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Item item;

        [Token(Token = "0x400D0CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E8A4")]
        [Address(RVA = "0xCFECB0", Offset = "0xCFD6B0", VA = "0x180CFECB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8A4 token=0x600E8A4 RVA=0xCFECB0");
        }

        [Token(Token = "0x600E8A5")]
        [Address(RVA = "0xCFF110", Offset = "0xCFDB10", VA = "0x180CFF110", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8A5 token=0x600E8A5 RVA=0xCFF110");
        }
    }

    [Token(Token = "0x400D089")]
    private const string FLOOR_DEFAULT_ITEM_ID = "6758443ff94a97cbbe096f18";

    [Token(Token = "0x400D08A")]
    private const string WALL_DEFAULT_ITEM_ID = "675844bdf94a97cbbe096f1a";

    [Token(Token = "0x400D08B")]
    private const string CEILING_DEFAULT_ITEM_ID = "673b3f977038192ee006aa09";

    [Token(Token = "0x400D08C")]
    private const string SHOOTING_RANGE_MARK_DEFAULT_ITEM_ID = "67585d416c72998cf60ed85a";

    [Token(Token = "0x400D08D")]
    private const string NO_FREE_SPACE_TITLE = "no_free_space_title";

    [Token(Token = "0x400D08E")]
    private const string NO_FREE_SPACE_MESSAGE = "no_free_space_message";

    [Token(Token = "0x400D08F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly InventoryController _inventoryController;

    [Token(Token = "0x400D090")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly IEftSession _session;

    [Token(Token = "0x400D091")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private HideoutAreaStashController _stashController;

    [Token(Token = "0x400D092")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private CompoundItem _stash;

    [Token(Token = "0x400D093")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _selectedBundles;

    [Token(Token = "0x400D094")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private DependencyGraph<Diz.Resources.IEasyBundle>.Token _allBundles;

    [Token(Token = "0x400D095")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private HideoutCustomizationOffersCollection _offersCollection;

    [Token(Token = "0x400D096")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private HideoutCustomizationItemsInstaller _customizationItemsInstaller;

    [Token(Token = "0x400D097")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private ConditionsConnectorsManagerHideoutCustomizationOffersClientBackend _offersConditionsConnectorsManager;

    [Token(Token = "0x400D098")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private HideoutCustomizationOffersBook _offersBook;

    [Token(Token = "0x400D099")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private Dictionary<EHideoutCustomizationType, MongoID?> _selectedGlobalCustomizations;

    [Token(Token = "0x400D09A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private IEnumerable<HideoutCustomizationItem> _allCustomizations;

    [Token(Token = "0x400D09B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private bool _canSelectSlotItem;

    [Token(Token = "0x400D09C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action<bool> m_ItemSelectionInProcessAction;

    [Token(Token = "0x400D09D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public IEnumerable<HideoutCustomizationItem> AvailableCustomizations;

    [Token(Token = "0x400D09E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private HideoutCustomizationIcons Icons__BackingField;

    [Token(Token = "0x400D09F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<Dictionary<EHideoutCustomizationType, HideoutCustomizationItem>> m_CustomizationChangedAction;

    [Token(Token = "0x17002198")]
    public HideoutCustomizationIcons Icons
    {
        [Token(Token = "0x600E869")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E869 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Icons__BackingField;
        }
        [Token(Token = "0x600E86A")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E86A token=0x600E86A RVA=0x7229E0"); }
    }

    [Token(Token = "0x140002AE")]
    public event Action<bool> ItemSelectionInProcessAction
    {
        [Token(Token = "0x600E867")]
        [Address(RVA = "0xCF7C30", Offset = "0xCF6630", VA = "0x180CF7C30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E867 token=0x600E867 RVA=0xCF7C30"); }
        [Token(Token = "0x600E868")]
        [Address(RVA = "0xCF7D40", Offset = "0xCF6740", VA = "0x180CF7D40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E868 token=0x600E868 RVA=0xCF7D40"); }
    }

    [Token(Token = "0x140002AF")]
    public event Action<Dictionary<EHideoutCustomizationType, HideoutCustomizationItem>> CustomizationChangedAction
    {
        [Token(Token = "0x600E86B")]
        [Address(RVA = "0xCF7E50", Offset = "0xCF6850", VA = "0x180CF7E50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E86B token=0x600E86B RVA=0xCF7E50"); }
        [Token(Token = "0x600E86C")]
        [Address(RVA = "0xCF7F70", Offset = "0xCF6970", VA = "0x180CF7F70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E86C token=0x600E86C RVA=0xCF7F70"); }
    }

    [Token(Token = "0x600E86D")]
    [Address(RVA = "0xCF8090", Offset = "0xCF6A90", VA = "0x180CF8090")]
    public HideoutCustomizationController(
        HideoutCustomizationOffersCollection offersCollection,
        CompoundItem hideoutCustomizationStash,
        InventoryController inventoryController,
        Profile profile,
        QuestBook questBook,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E86D token=0x600E86D RVA=0xCF8090");
    }

    [Token(Token = "0x600E86E")]
    [Address(RVA = "0xCF8820", Offset = "0xCF7220", VA = "0x180CF8820")]
    public void Init(HideoutCustomizationItemsInstaller customizationItemsInstaller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E86E token=0x600E86E RVA=0xCF8820");
    }

    [Token(Token = "0x600E86F")]
    [Address(RVA = "0xCF8970", Offset = "0xCF7370", VA = "0x180CF8970")]
    [AsyncStateMachine(typeof(_003CInstallSelectedCustomization_003Ed__32))]
    private Task InstallSelectedCustomization()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E86F token=0x600E86F RVA=0xCF8970");
    }

    [Token(Token = "0x600E870")]
    [Address(RVA = "0xCF8B50", Offset = "0xCF7550", VA = "0x180CF8B50")]
    [AsyncStateMachine(typeof(_003CInstallCustomization_003Ed__33))]
    public Task InstallCustomization(Dictionary<EHideoutCustomizationType, MongoID?> customizationPack, CompoundItem stash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E870 token=0x600E870 RVA=0xCF8B50");
    }

    [Token(Token = "0x600E871")]
    [Address(RVA = "0xCF8DC0", Offset = "0xCF77C0", VA = "0x180CF8DC0")]
    private void InstallCustomization(MongoID itemId, EHideoutCustomizationType customizationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E871 token=0x600E871 RVA=0xCF8DC0");
    }

    [Token(Token = "0x600E872")]
    [Address(RVA = "0xCF9090", Offset = "0xCF7A90", VA = "0x180CF9090")]
    private void InstallCustomization(ResourceKey resourceKey, EHideoutCustomizationType customizationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E872 token=0x600E872 RVA=0xCF9090");
    }

    [Token(Token = "0x600E873")]
    [Address(RVA = "0xCF94A0", Offset = "0xCF7EA0", VA = "0x180CF94A0")]
    public void InstallCustomization(HideoutCustomizationOffer offer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E873 token=0x600E873 RVA=0xCF94A0");
    }

    [Token(Token = "0x600E874")]
    [Address(RVA = "0xCF9A80", Offset = "0xCF8480", VA = "0x180CF9A80")]
    private void OnInstallationFailed(IResult result, EHideoutCustomizationType customizationType, MongoID? lastSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E874 token=0x600E874 RVA=0xCF9A80");
    }

    [Token(Token = "0x600E875")]
    [Address(RVA = "0xCF9BB0", Offset = "0xCF85B0", VA = "0x180CF9BB0")]
    private string GetStartupCustomizationAssetKey(EHideoutCustomizationType customizationType, out MongoID? itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E875 token=0x600E875 RVA=0xCF9BB0");
    }

    [Token(Token = "0x600E876")]
    [Address(RVA = "0xCFA1D0", Offset = "0xCF8BD0", VA = "0x180CFA1D0")]
    public void TestOffersConditions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E876 token=0x600E876 RVA=0xCFA1D0");
    }

    [Token(Token = "0x600E877")]
    [Address(RVA = "0xCFA370", Offset = "0xCF8D70", VA = "0x180CFA370")]
    public HideoutCustomizationItemModelSpawnPoint GetSpawnPoint(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E877 token=0x600E877 RVA=0xCFA370");
    }

    [Token(Token = "0x600E878")]
    [Address(RVA = "0xCFA5D0", Offset = "0xCF8FD0", VA = "0x180CFA5D0")]
    public IEnumerable<HideoutCustomizationSlotOffer> GetSlotOffers(EHideoutCustomizationType customizationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E878 token=0x600E878 RVA=0xCFA5D0");
    }

    [Token(Token = "0x600E879")]
    [Address(RVA = "0xCFA6B0", Offset = "0xCF90B0", VA = "0x180CFA6B0")]
    public IEnumerable<HideoutCustomizationGlobalOffer> GetGlobalOffers(EHideoutCustomizationType customizationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E879 token=0x600E879 RVA=0xCFA6B0");
    }

    [Token(Token = "0x600E87A")]
    [Address(RVA = "0xCFA790", Offset = "0xCF9190", VA = "0x180CFA790")]
    public void OnSlotItemSelectionChanged(ItemAddress toAddress, Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E87A token=0x600E87A RVA=0xCFA790");
    }

    [Token(Token = "0x600E87B")]
    [Address(RVA = "0xCFA960", Offset = "0xCF9360", VA = "0x180CFA960")]
    public bool CanSelect(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E87B token=0x600E87B RVA=0xCFA960");
    }

    [Token(Token = "0x600E87C")]
    [Address(RVA = "0xCFAD10", Offset = "0xCF9710", VA = "0x180CFAD10")]
    private static void HandleCanSelectError(Item item, OperationResult<IItemOperationResult> quickFindResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E87C token=0x600E87C RVA=0xCFAD10");
    }

    [Token(Token = "0x600E87D")]
    [Address(RVA = "0xCFAF30", Offset = "0xCF9930", VA = "0x180CFAF30")]
    [AsyncStateMachine(typeof(_003CWaitCanSelect_003Ed__46))]
    private Task WaitCanSelect(OperationResult<IItemOperationResult> quickFindResult, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E87D token=0x600E87D RVA=0xCFAF30");
    }

    [Token(Token = "0x600E87E")]
    [Address(RVA = "0xCFB1B0", Offset = "0xCF9BB0", VA = "0x180CFB1B0")]
    private void InventoryOperationHandler(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E87E token=0x600E87E RVA=0xCFB1B0");
    }

    [Token(Token = "0x600E87F")]
    [Address(RVA = "0xCFB250", Offset = "0xCF9C50", VA = "0x180CFB250")]
    public MongoID? GetSelectedCustomizationItemId(EHideoutCustomizationType customizationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E87F token=0x600E87F RVA=0xCFB250");
    }

    [Token(Token = "0x600E880")]
    [Address(RVA = "0xCFB3F0", Offset = "0xCF9DF0", VA = "0x180CFB3F0")]
    public Slot[] GetStashSlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E880 token=0x600E880 RVA=0xCFB3F0");
    }

    [Token(Token = "0x600E881")]
    [Address(RVA = "0xCFB410", Offset = "0xCF9E10", VA = "0x180CFB410")]
    public Dictionary<EHideoutCustomizationType, HideoutCustomizationItem> GetInstalledItemsPack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E881 token=0x600E881 RVA=0xCFB410");
    }

    [Token(Token = "0x600E882")]
    [Address(RVA = "0xCFB890", Offset = "0xCFA290", VA = "0x180CFB890")]
    private List<string> CollectAllBundleKeys()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E882 token=0x600E882 RVA=0xCFB890");
    }

    [Token(Token = "0x600E883")]
    [Address(RVA = "0xCFBBA0", Offset = "0xCFA5A0", VA = "0x180CFBBA0")]
    [AsyncStateMachine(typeof(_003CCollectSelectedBundleKeys_003Ed__52))]
    private Task CollectSelectedBundleKeys()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E883 token=0x600E883 RVA=0xCFBBA0");
    }

    [Token(Token = "0x600E884")]
    [Address(RVA = "0xCFBD50", Offset = "0xCFA750", VA = "0x180CFBD50")]
    private string FindBundleKey(MongoID? itemId, bool onlyAssetName = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E884 token=0x600E884 RVA=0xCFBD50");
    }

    [Token(Token = "0x600E885")]
    [Address(RVA = "0xCFBF80", Offset = "0xCFA980", VA = "0x180CFBF80")]
    [AsyncStateMachine(typeof(_003CLoadAllBundles_003Ed__54))]
    public Task LoadAllBundles(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E885 token=0x600E885 RVA=0xCFBF80");
    }

    [Token(Token = "0x600E886")]
    [Address(RVA = "0xCFC180", Offset = "0xCFAB80", VA = "0x180CFC180")]
    [AsyncStateMachine(typeof(_003CLoadBundles_003Ed__55))]
    private Task<DependencyGraph<Diz.Resources.IEasyBundle>.Token> LoadBundles(IEnumerable<string> bundleKeys)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E886 token=0x600E886 RVA=0xCFC180");
    }

    [Token(Token = "0x600E887")]
    [Address(RVA = "0xCFC300", Offset = "0xCFAD00", VA = "0x180CFC300")]
    [AsyncStateMachine(typeof(_003CClear_003Ed__56))]
    public Task Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E887 token=0x600E887 RVA=0xCFC300");
    }
}
