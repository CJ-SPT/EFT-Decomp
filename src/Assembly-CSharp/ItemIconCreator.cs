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
using Diz.Resources;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Pool;

[Token(Token = "0x2000BFB")]
public sealed class ItemIconCreator : IconCreatorBase<Item, ItemIcon>
{
    [Token(Token = "0x2000BFC")]
    private struct T2DInfo
    {
        [Token(Token = "0x40047B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly Texture2D Tex2d__BackingField;

        [Token(Token = "0x40047B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private int RequestsCount__BackingField;

        [Token(Token = "0x17000D15")]
        public readonly Texture2D Tex2d
        {
            [Token(Token = "0x60054E8")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E8 token=0x60054E8 RVA=0x9B4CF0"); }
        }

        [Token(Token = "0x17000D16")]
        public int RequestsCount
        {
            [Token(Token = "0x60054E9")]
            [Address(RVA = "0xAB46F0", Offset = "0xAB30F0", VA = "0x180AB46F0")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E9 token=0x60054E9 RVA=0xAB46F0");
            }
            [Token(Token = "0x60054EA")]
            [Address(RVA = "0xAB4700", Offset = "0xAB3100", VA = "0x180AB4700")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054EA token=0x60054EA RVA=0xAB4700"); }
        }

        [Token(Token = "0x60054EB")]
        [Address(RVA = "0x1ED0FC0", Offset = "0x1ECF9C0", VA = "0x181ED0FC0")]
        public T2DInfo(Texture2D tex2d)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054EB token=0x60054EB RVA=0x1ED0FC0");
        }

        [Token(Token = "0x60054EC")]
        [Address(RVA = "0x1ED1030", Offset = "0x1ECFA30", VA = "0x181ED1030")]
        public T2DInfo IncRequestCount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054EC token=0x60054EC RVA=0x1ED1030");
        }
    }

    [Serializable]
    [Token(Token = "0x2000BFD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40047B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40047B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Item, string> _003C_003E9__14_0;

        [Token(Token = "0x60054ED")]
        [Address(RVA = "0x1ED10B0", Offset = "0x1ECFAB0", VA = "0x181ED10B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054ED token=0x60054ED RVA=0x1ED10B0");
        }

        [Token(Token = "0x60054EE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054EE token=0x60054EE RVA=0x6C2000");
        }

        [Token(Token = "0x60054EF")]
        [Address(RVA = "0x11259D0", Offset = "0x11243D0", VA = "0x1811259D0")]
        internal string _003CRenderModel_003Eb__14_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054EF token=0x60054EF RVA=0x11259D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BFE")]
    [CompilerGenerated]
    private struct _003CRenderModel_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x40047B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40047B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<RenderModelResult> _003C_003Et__builder;

        [Token(Token = "0x40047B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Item item;

        [Token(Token = "0x40047BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ItemIconCreator _003C_003E4__this;

        [Token(Token = "0x40047BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SpriteFactory spriteFactory;

        [Token(Token = "0x40047BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Item _003Cclone_003E5__2;

        [Token(Token = "0x40047BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private DependencyGraph<IEasyBundle>.Token _003Cbundles_003E5__3;

        [Token(Token = "0x40047BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private GameObject _003Cmodel_003E5__4;

        [Token(Token = "0x40047BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private bool _003CzeroMipIsLoaded_003E5__5;

        [Token(Token = "0x40047C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private PreviewPivot _003CpreviewPivot_003E5__6;

        [Token(Token = "0x40047C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40047C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private object _003C_003Eu__2;

        [Token(Token = "0x40047C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private TaskAwaiter<GameObject> _003C_003Eu__3;

        [Token(Token = "0x40047C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__4;

        [Token(Token = "0x40047C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<bool> _003C_003Eu__5;

        [Token(Token = "0x40047C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private TaskAwaiter<Sprite> _003C_003Eu__6;

        [Token(Token = "0x60054F0")]
        [Address(RVA = "0x1ED1150", Offset = "0x1ECFB50", VA = "0x181ED1150", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054F0 token=0x60054F0 RVA=0x1ED1150");
        }

        [Token(Token = "0x60054F1")]
        [Address(RVA = "0x1ED2760", Offset = "0x1ED1160", VA = "0x181ED2760", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054F1 token=0x60054F1 RVA=0x1ED2760");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BFF")]
    [CompilerGenerated]
    private struct _003CRequestMipZero_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x40047C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40047C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x40047C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameObject obj;

        [Token(Token = "0x40047CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private PooledObject<List<Material>> _003CmaterialPool_003E5__2;

        [Token(Token = "0x40047CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private PooledObject<List<string>> _003CnamesPool_003E5__3;

        [Token(Token = "0x40047CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private PooledObject<HashSet<string>> _003CuniqueNamesPool_003E5__4;

        [Token(Token = "0x40047CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private PooledObject<List<T2DInfo>> _003CtexturesPool_003E5__5;

        [Token(Token = "0x40047CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private List<T2DInfo> _003Ctextures_003E5__6;

        [Token(Token = "0x40047CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private bool _003CloadedCompletely_003E5__7;

        [Token(Token = "0x40047D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x71")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60054F2")]
        [Address(RVA = "0x1ED27D0", Offset = "0x1ED11D0", VA = "0x181ED27D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054F2 token=0x60054F2 RVA=0x1ED27D0");
        }

        [Token(Token = "0x60054F3")]
        [Address(RVA = "0x1ED3EB0", Offset = "0x1ED28B0", VA = "0x181ED3EB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054F3 token=0x60054F3 RVA=0x1ED3EB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000C00")]
    [CompilerGenerated]
    private struct _003CResetRequestedMip_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x40047D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40047D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40047D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameObject obj;

        [Token(Token = "0x40047D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60054F4")]
        [Address(RVA = "0x1ED3F20", Offset = "0x1ED2920", VA = "0x181ED3F20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054F4 token=0x60054F4 RVA=0x1ED3F20");
        }

        [Token(Token = "0x60054F5")]
        [Address(RVA = "0x1ED48F0", Offset = "0x1ED32F0", VA = "0x181ED48F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054F5 token=0x60054F5 RVA=0x1ED48F0");
        }
    }

    [Token(Token = "0x40047AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly IEasyAssets _easyAssets;

    [Token(Token = "0x40047B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly ObjectsFactory _objectsFactory;

    [Token(Token = "0x40047B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int requests;

    [Token(Token = "0x40047B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    private static float mipBudget;

    [Token(Token = "0x17000D14")]
    protected override string Folder
    {
        [Token(Token = "0x60054DF")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054DF token=0x60054DF RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x60054E0")]
    [Address(RVA = "0x1ED0160", Offset = "0x1ECEB60", VA = "0x181ED0160")]
    public ItemIconCreator(IEasyAssets easyAssets, ObjectsFactory objectsFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E0 token=0x60054E0 RVA=0x1ED0160");
    }

    [Token(Token = "0x60054E1")]
    [Address(RVA = "0x1ED0260", Offset = "0x1ECEC60", VA = "0x181ED0260")]
    public ItemIcon GetItemIcon(Item item, in IntVec2 size, bool forcedGeneration = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E1 token=0x60054E1 RVA=0x1ED0260");
    }

    [Token(Token = "0x60054E2")]
    [Address(RVA = "0x1ED0500", Offset = "0x1ECEF00", VA = "0x181ED0500", Slot = "8")]
    protected override void PoseModelByPivot(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E2 token=0x60054E2 RVA=0x1ED0500");
    }

    [Token(Token = "0x60054E3")]
    [Address(RVA = "0x1ED0620", Offset = "0x1ECF020", VA = "0x181ED0620", Slot = "9")]
    protected override void PoseModelByBounds(GameObject model, Camera camera, in Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E3 token=0x60054E3 RVA=0x1ED0620");
    }

    [Token(Token = "0x60054E4")]
    [Address(RVA = "0x1ED0660", Offset = "0x1ECF060", VA = "0x181ED0660")]
    public static void CenterByBounds(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings iconSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E4 token=0x60054E4 RVA=0x1ED0660");
    }

    [Token(Token = "0x60054E5")]
    [Address(RVA = "0x1ED0A00", Offset = "0x1ECF400", VA = "0x181ED0A00")]
    [AsyncStateMachine(typeof(_003CRequestMipZero_003Ed__12))]
    private Task<bool> RequestMipZero(GameObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E5 token=0x60054E5 RVA=0x1ED0A00");
    }

    [Token(Token = "0x60054E6")]
    [Address(RVA = "0x1ED0BB0", Offset = "0x1ECF5B0", VA = "0x181ED0BB0")]
    [AsyncStateMachine(typeof(_003CResetRequestedMip_003Ed__13))]
    private Task ResetRequestedMip(GameObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E6 token=0x60054E6 RVA=0x1ED0BB0");
    }

    [Token(Token = "0x60054E7")]
    [Address(RVA = "0x1ED0D60", Offset = "0x1ECF760", VA = "0x181ED0D60", Slot = "7")]
    [AsyncStateMachine(typeof(_003CRenderModel_003Ed__14))]
    protected override Task<RenderModelResult> RenderModel(Item item, SpriteFactory spriteFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060054E7 token=0x60054E7 RVA=0x1ED0D60");
    }
}
