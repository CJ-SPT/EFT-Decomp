// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.StencilShadowsStructure.Other;
using UnityEngine;

namespace RenderStackStructure.StencilShadowsStructure.SceneObjects;

[Token(Token = "0x2000150")]
public class StencilShadow : RenderStackObject<StencilShadow, IStencilShadows>
{
    [Token(Token = "0x4000A5D")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private int _drawPriority;

    [Token(Token = "0x4000A5E")]
    [FieldOffset(Offset = "0x24")]
    public Color Ambient;

    [Token(Token = "0x4000A5F")]
    [FieldOffset(Offset = "0x38")]
    public CullingSettings Culling;

    [Token(Token = "0x4000A60")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Renderer Renderer__BackingField;

    [Token(Token = "0x4000A61")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Bounds Bounds__BackingField;

    [Token(Token = "0x4000A62")]
    [FieldOffset(Offset = "0x60")]
    public int DesiredDrawPriority;

    [Token(Token = "0x4000A63")]
    [FieldOffset(Offset = "0x64")]
    [Range(0f, 1f)]
    public float FogAttenuation;

    [Token(Token = "0x170003C6")]
    public Renderer Renderer
    {
        [Token(Token = "0x600090B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600090B nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Renderer__BackingField;
        }
        [Token(Token = "0x600090C")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600090C token=0x600090C RVA=0x7397B0"); }
    }

    [Token(Token = "0x170003C7")]
    public virtual Bounds Bounds
    {
        [Token(Token = "0x600090D")]
        [Address(RVA = "0x4AEB260", Offset = "0x4AE9C60", VA = "0x184AEB260", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600090D token=0x600090D RVA=0x4AEB260"); }
        [Token(Token = "0x600090E")]
        [Address(RVA = "0x4AEB280", Offset = "0x4AE9C80", VA = "0x184AEB280", Slot = "8")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600090E token=0x600090E RVA=0x4AEB280"); }
    }

    [Token(Token = "0x170003C8")]
    public int ActualDrawPriority
    {
        [Token(Token = "0x600090F")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x0600090F nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawPriority;
        }
    }

    [Token(Token = "0x6000910")]
    [Address(RVA = "0x4AEB2A0", Offset = "0x4AE9CA0", VA = "0x184AEB2A0")]
    public void Prepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000910 token=0x6000910 RVA=0x4AEB2A0");
    }

    [Token(Token = "0x6000911")]
    [Address(RVA = "0x4AEB500", Offset = "0x4AE9F00", VA = "0x184AEB500")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000911 token=0x6000911 RVA=0x4AEB500");
    }

    [Token(Token = "0x6000912")]
    [Address(RVA = "0x4AEB9D0", Offset = "0x4AEA3D0", VA = "0x184AEB9D0")]
    public StencilShadow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000912 token=0x6000912 RVA=0x4AEB9D0");
    }
}
