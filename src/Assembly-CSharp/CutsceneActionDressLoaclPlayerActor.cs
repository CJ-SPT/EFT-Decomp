// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using CommonAssets.Scripts.Cutscenes;
using Diz.Skinning;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20007A2")]
public class CutsceneActionDressLoaclPlayerActor : CutsceneBaseAction
{
    [Token(Token = "0x4002CF5")]
    [FieldOffset(Offset = "0x40")]
    public string actorName;

    [Token(Token = "0x4002CF6")]
    [FieldOffset(Offset = "0x48")]
    public string actorBodyName;

    [Token(Token = "0x4002CF7")]
    [FieldOffset(Offset = "0x50")]
    public string actorPantsName;

    [Token(Token = "0x4002CF8")]
    [FieldOffset(Offset = "0x58")]
    public string headPartName;

    [Token(Token = "0x4002CF9")]
    [FieldOffset(Offset = "0x60")]
    public Vector3 boundsCenter;

    [Token(Token = "0x4002CFA")]
    [FieldOffset(Offset = "0x6C")]
    public Vector3 boundsSize;

    [Token(Token = "0x4002CFB")]
    [FieldOffset(Offset = "0x78")]
    private Bounds _overrideBounds;

    [Token(Token = "0x4002CFC")]
    [FieldOffset(Offset = "0x90")]
    [HideInInspector]
    public GameObject actorGameObject;

    [Token(Token = "0x4002CFD")]
    [FieldOffset(Offset = "0x98")]
    [HideInInspector]
    public SkinnedMeshRenderer bodyRenderer;

    [Token(Token = "0x4002CFE")]
    [FieldOffset(Offset = "0xA0")]
    [HideInInspector]
    public SkinnedMeshRenderer pantRenderer;

    [Token(Token = "0x4002CFF")]
    [FieldOffset(Offset = "0xA8")]
    [HideInInspector]
    public SkinnedMeshRenderer headRenderer;

    [Token(Token = "0x4002D00")]
    [FieldOffset(Offset = "0xB0")]
    public bool useDefaultSkinBySide;

    [Token(Token = "0x4002D01")]
    [FieldOffset(Offset = "0xB8")]
    public Mesh defaultBearBodyMesh;

    [Token(Token = "0x4002D02")]
    [FieldOffset(Offset = "0xC0")]
    public Mesh defaultBearPantMesh;

    [Token(Token = "0x4002D03")]
    [FieldOffset(Offset = "0xC8")]
    public Mesh defaultUsecBodyMesh;

    [Token(Token = "0x4002D04")]
    [FieldOffset(Offset = "0xD0")]
    public Mesh defaultUsecPantMesh;

    [Token(Token = "0x4002D05")]
    [FieldOffset(Offset = "0xD8")]
    public Material defaultBearBodyMat;

    [Token(Token = "0x4002D06")]
    [FieldOffset(Offset = "0xE0")]
    public Material defaultBearPantMat;

    [Token(Token = "0x4002D07")]
    [FieldOffset(Offset = "0xE8")]
    public Material defaultUsecBodyMat;

    [Token(Token = "0x4002D08")]
    [FieldOffset(Offset = "0xF0")]
    public Material defaultUsecPantMat;

    [Token(Token = "0x6003687")]
    [Address(RVA = "0x1C4D680", Offset = "0x1C4C080", VA = "0x181C4D680", Slot = "4")]
    public override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003687 token=0x6003687 RVA=0x1C4D680");
    }

    [Token(Token = "0x6003688")]
    [Address(RVA = "0x1C4DBC0", Offset = "0x1C4C5C0", VA = "0x181C4DBC0")]
    private void SetRendererToPart(AbstractSkin fromSkin, SkinnedMeshRenderer to, Skeleton skeleton)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003688 token=0x6003688 RVA=0x1C4DBC0");
    }

    [Token(Token = "0x6003689")]
    [Address(RVA = "0x1C4E420", Offset = "0x1C4CE20", VA = "0x181C4E420")]
    private void GetActorRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003689 token=0x6003689 RVA=0x1C4E420");
    }

    [Token(Token = "0x600368A")]
    [Address(RVA = "0x1C4E710", Offset = "0x1C4D110", VA = "0x181C4E710")]
    public CutsceneActionDressLoaclPlayerActor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600368A token=0x600368A RVA=0x1C4E710");
    }
}
