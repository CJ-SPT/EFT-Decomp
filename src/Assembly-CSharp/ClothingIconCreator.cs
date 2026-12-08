// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Resources;
using EFT.Customization;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BE1")]
public sealed class ClothingIconCreator : IconCreatorBase<CustomizationClothing, ClothingIcon>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000BE2")]
    [CompilerGenerated]
    private struct _003CRenderModel_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x4004742")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004743")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<RenderModelResult> _003C_003Et__builder;

        [Token(Token = "0x4004744")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClothingIconCreator _003C_003E4__this;

        [Token(Token = "0x4004745")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CustomizationClothing clothing;

        [Token(Token = "0x4004746")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SpriteFactory spriteFactory;

        [Token(Token = "0x4004747")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private GameObject _003CbaseModel_003E5__2;

        [Token(Token = "0x4004748")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private SkinnedMeshRenderer _003CskinnedMesh_003E5__3;

        [Token(Token = "0x4004749")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private object _003C_003Eu__1;

        [Token(Token = "0x400474A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<Sprite> _003C_003Eu__2;

        [Token(Token = "0x600547C")]
        [Address(RVA = "0x1ECCC60", Offset = "0x1ECB660", VA = "0x181ECCC60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600547C token=0x600547C RVA=0x1ECCC60");
        }

        [Token(Token = "0x600547D")]
        [Address(RVA = "0x1ECD600", Offset = "0x1ECC000", VA = "0x181ECD600", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600547D token=0x600547D RVA=0x1ECD600");
        }
    }

    [Token(Token = "0x4004739")]
    private const float ADDITIONAL_X_SHIFT = 0.05f;

    [Token(Token = "0x400473A")]
    private const float ADDITIONAL_Y_SHIFT = 0.03f;

    [Token(Token = "0x400473B")]
    private const float DEFAULT_Z_POSITION = 3f;

    [Token(Token = "0x400473C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Quaternion _defaultRotation;

    [Token(Token = "0x400473D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly IEasyAssets _easyAssets;

    [Token(Token = "0x400473E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private GameObject _clothingMeshContainer;

    [Token(Token = "0x400473F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private MeshFilter _filter;

    [Token(Token = "0x4004740")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private MeshRenderer _renderer;

    [Token(Token = "0x4004741")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private bool _containerIsBusy;

    [Token(Token = "0x17000D06")]
    protected override string Folder
    {
        [Token(Token = "0x6005472")]
        [Address(RVA = "0x1ECB7B0", Offset = "0x1ECA1B0", VA = "0x181ECB7B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005472 token=0x6005472 RVA=0x1ECB7B0"); }
    }

    [Token(Token = "0x6005473")]
    [Address(RVA = "0x1ECB7F0", Offset = "0x1ECA1F0", VA = "0x181ECB7F0")]
    public ClothingIconCreator(IEasyAssets easyAssets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005473 token=0x6005473 RVA=0x1ECB7F0");
    }

    [Token(Token = "0x6005474")]
    [Address(RVA = "0x1ECB890", Offset = "0x1ECA290", VA = "0x181ECB890")]
    public void Begin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005474 token=0x6005474 RVA=0x1ECB890");
    }

    [Token(Token = "0x6005475")]
    [Address(RVA = "0x1ECBD30", Offset = "0x1ECA730", VA = "0x181ECBD30")]
    public void End()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005475 token=0x6005475 RVA=0x1ECBD30");
    }

    [Token(Token = "0x6005476")]
    [Address(RVA = "0x1ECBF60", Offset = "0x1ECA960", VA = "0x181ECBF60")]
    public ClothingIcon GetIcon(CustomizationClothing clothing, IntVec2 textureSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005476 token=0x6005476 RVA=0x1ECBF60");
    }

    [Token(Token = "0x6005477")]
    [Address(RVA = "0x1ECC1D0", Offset = "0x1ECABD0", VA = "0x181ECC1D0", Slot = "7")]
    [AsyncStateMachine(typeof(_003CRenderModel_003Ed__15))]
    protected override Task<RenderModelResult> RenderModel(CustomizationClothing clothing, SpriteFactory spriteFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005477 token=0x6005477 RVA=0x1ECC1D0");
    }

    [Token(Token = "0x6005478")]
    [Address(RVA = "0x1ECC420", Offset = "0x1ECAE20", VA = "0x181ECC420", Slot = "8")]
    protected override void PoseModelByPivot(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005478 token=0x6005478 RVA=0x1ECC420");
    }

    [Token(Token = "0x6005479")]
    [Address(RVA = "0x1ECC5B0", Offset = "0x1ECAFB0", VA = "0x181ECC5B0", Slot = "9")]
    protected override void PoseModelByBounds(GameObject model, Camera camera, in Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005479 token=0x6005479 RVA=0x1ECC5B0");
    }

    [Token(Token = "0x600547A")]
    [Address(RVA = "0x1ECCAE0", Offset = "0x1ECB4E0", VA = "0x181ECCAE0", Slot = "10")]
    protected override Bounds GetBounds(GameObject model)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600547A token=0x600547A RVA=0x1ECCAE0");
    }

    [Token(Token = "0x600547B")]
    [Address(RVA = "0x1ECCC10", Offset = "0x1ECB610", VA = "0x181ECCC10")]
    static ClothingIconCreator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600547B token=0x600547B RVA=0x1ECCC10");
    }
}
