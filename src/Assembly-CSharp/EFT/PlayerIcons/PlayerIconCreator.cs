// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using PlayerIcons;
using UnityEngine;

namespace EFT.PlayerIcons;

[Token(Token = "0x20022CB")]
public sealed class PlayerIconCreator : IconCreatorBase<PlayerIconRequest, ItemIcon>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20022CC")]
    [CompilerGenerated]
    private struct _003CGetModel_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x400C7EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C7ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<GameObject> _003C_003Et__builder;

        [Token(Token = "0x400C7EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerIconCreator _003C_003E4__this;

        [Token(Token = "0x400C7EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PlayerIconRequest iconRequest;

        [Token(Token = "0x400C7F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<PlayerBody> _003C_003Eu__1;

        [Token(Token = "0x600DEEC")]
        [Address(RVA = "0xC58270", Offset = "0xC56C70", VA = "0x180C58270", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEEC token=0x600DEEC RVA=0xC58270");
        }

        [Token(Token = "0x600DEED")]
        [Address(RVA = "0xC58650", Offset = "0xC57050", VA = "0x180C58650", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEED token=0x600DEED RVA=0xC58650");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20022CD")]
    [CompilerGenerated]
    private struct _003CRenderModel_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x400C7F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C7F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<RenderModelResult> _003C_003Et__builder;

        [Token(Token = "0x400C7F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerIconCreator _003C_003E4__this;

        [Token(Token = "0x400C7F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PlayerIconRequest iconRequest;

        [Token(Token = "0x400C7F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SpriteFactory spriteFactory;

        [Token(Token = "0x400C7F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private GameObject _003Cmodel_003E5__2;

        [Token(Token = "0x400C7F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private bool _003CzeroMipIsLoaded_003E5__3;

        [Token(Token = "0x400C7F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Sprite _003Csprite_003E5__4;

        [Token(Token = "0x400C7F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400C7FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<GameObject> _003C_003Eu__2;

        [Token(Token = "0x400C7FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<bool> _003C_003Eu__3;

        [Token(Token = "0x400C7FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<Sprite> _003C_003Eu__4;

        [Token(Token = "0x600DEEE")]
        [Address(RVA = "0xC586C0", Offset = "0xC570C0", VA = "0x180C586C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEEE token=0x600DEEE RVA=0xC586C0");
        }

        [Token(Token = "0x600DEEF")]
        [Address(RVA = "0xC59750", Offset = "0xC58150", VA = "0x180C59750", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEEF token=0x600DEEF RVA=0xC59750");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20022CE")]
    [CompilerGenerated]
    private struct _003CWaitForRender_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x400C7FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C7FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C7FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerIconRequest iconRequest;

        [Token(Token = "0x400C800")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PlayerIconCreator _003C_003E4__this;

        [Token(Token = "0x400C801")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Chash_003E5__2;

        [Token(Token = "0x400C802")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private object _003C_003Eu__1;

        [Token(Token = "0x600DEF0")]
        [Address(RVA = "0xC597C0", Offset = "0xC581C0", VA = "0x180C597C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF0 token=0x600DEF0 RVA=0xC597C0");
        }

        [Token(Token = "0x600DEF1")]
        [Address(RVA = "0xC59B80", Offset = "0xC58580", VA = "0x180C59B80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEF1 token=0x600DEF1 RVA=0xC59B80");
        }
    }

    [Token(Token = "0x400C7E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly PlayerIconCreatorModelView _modelView;

    [Token(Token = "0x400C7E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Queue<int> _renderQueue;

    [Token(Token = "0x400C7E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private PlayerIconCreatorMaterialChanger _materialChanger;

    [Token(Token = "0x400C7EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private PlayerIconCreatorSettings _settings;

    [Token(Token = "0x400C7EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private bool _containerIsBusy;

    [Token(Token = "0x17001FD6")]
    protected override string Folder
    {
        [Token(Token = "0x600DEE1")]
        [Address(RVA = "0xC570E0", Offset = "0xC55AE0", VA = "0x180C570E0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEE1 token=0x600DEE1 RVA=0xC570E0"); }
    }

    [Token(Token = "0x17001FD7")]
    protected override string IconCameraName
    {
        [Token(Token = "0x600DEE2")]
        [Address(RVA = "0xC57120", Offset = "0xC55B20", VA = "0x180C57120", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEE2 token=0x600DEE2 RVA=0xC57120"); }
    }

    [Token(Token = "0x600DEE3")]
    [Address(RVA = "0xC57160", Offset = "0xC55B60", VA = "0x180C57160")]
    public PlayerIconCreator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEE3 token=0x600DEE3 RVA=0xC57160");
    }

    [Token(Token = "0x600DEE4")]
    [Address(RVA = "0xC57530", Offset = "0xC55F30", VA = "0x180C57530")]
    public ItemIcon GetIcon(PlayerIconRequest iconRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEE4 token=0x600DEE4 RVA=0xC57530");
    }

    [Token(Token = "0x600DEE5")]
    [Address(RVA = "0xC57570", Offset = "0xC55F70", VA = "0x180C57570")]
    private ItemIcon GetIconInternal(PlayerIconRequest iconRequest, IntVec2 textureSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEE5 token=0x600DEE5 RVA=0xC57570");
    }

    [Token(Token = "0x600DEE6")]
    [Address(RVA = "0xC57770", Offset = "0xC56170", VA = "0x180C57770", Slot = "7")]
    [AsyncStateMachine(typeof(_003CRenderModel_003Ed__12))]
    protected override Task<RenderModelResult> RenderModel(PlayerIconRequest iconRequest, SpriteFactory spriteFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEE6 token=0x600DEE6 RVA=0xC57770");
    }

    [Token(Token = "0x600DEE7")]
    [Address(RVA = "0xC579D0", Offset = "0xC563D0", VA = "0x180C579D0")]
    [AsyncStateMachine(typeof(_003CWaitForRender_003Ed__13))]
    private Task WaitForRender(PlayerIconRequest iconRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEE7 token=0x600DEE7 RVA=0xC579D0");
    }

    [Token(Token = "0x600DEE8")]
    [Address(RVA = "0xC57BE0", Offset = "0xC565E0", VA = "0x180C57BE0")]
    [AsyncStateMachine(typeof(_003CGetModel_003Ed__14))]
    private Task<GameObject> GetModel(PlayerIconRequest iconRequest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEE8 token=0x600DEE8 RVA=0xC57BE0");
    }

    [Token(Token = "0x600DEE9")]
    [Address(RVA = "0xC57DC0", Offset = "0xC567C0", VA = "0x180C57DC0")]
    private void CompleteRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEE9 token=0x600DEE9 RVA=0xC57DC0");
    }

    [Token(Token = "0x600DEEA")]
    [Address(RVA = "0xC57F30", Offset = "0xC56930", VA = "0x180C57F30", Slot = "9")]
    protected override void PoseModelByBounds(GameObject model, Camera camera, in Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEEA token=0x600DEEA RVA=0xC57F30");
    }

    [Token(Token = "0x600DEEB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    protected override void PoseModelByPivot(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DEEB token=0x600DEEB RVA=0x6C2000");
    }
}
