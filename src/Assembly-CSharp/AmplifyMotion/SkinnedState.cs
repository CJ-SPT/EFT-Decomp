// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Threading;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace AmplifyMotion;

[Token(Token = "0x20042ED")]
internal class SkinnedState : MotionState
{
    [Token(Token = "0x4015976")]
    [FieldOffset(Offset = "0x30")]
    private SkinnedMeshRenderer m_renderer;

    [Token(Token = "0x4015977")]
    [FieldOffset(Offset = "0x38")]
    private int m_boneCount;

    [Token(Token = "0x4015978")]
    [FieldOffset(Offset = "0x40")]
    private Transform[] m_boneTransforms;

    [Token(Token = "0x4015979")]
    [FieldOffset(Offset = "0x48")]
    private Matrix3x4[] m_bones;

    [Token(Token = "0x401597A")]
    [FieldOffset(Offset = "0x50")]
    private int m_weightCount;

    [Token(Token = "0x401597B")]
    [FieldOffset(Offset = "0x58")]
    private int[] m_boneIndices;

    [Token(Token = "0x401597C")]
    [FieldOffset(Offset = "0x60")]
    private float[] m_boneWeights;

    [Token(Token = "0x401597D")]
    [FieldOffset(Offset = "0x68")]
    private int m_vertexCount;

    [Token(Token = "0x401597E")]
    [FieldOffset(Offset = "0x70")]
    private Vector4[] m_baseVertices;

    [Token(Token = "0x401597F")]
    [FieldOffset(Offset = "0x78")]
    private Vector3[] m_prevVertices;

    [Token(Token = "0x4015980")]
    [FieldOffset(Offset = "0x80")]
    private Vector3[] m_currVertices;

    [Token(Token = "0x4015981")]
    [FieldOffset(Offset = "0x88")]
    private int m_gpuBoneTexWidth;

    [Token(Token = "0x4015982")]
    [FieldOffset(Offset = "0x8C")]
    private int m_gpuBoneTexHeight;

    [Token(Token = "0x4015983")]
    [FieldOffset(Offset = "0x90")]
    private int m_gpuVertexTexWidth;

    [Token(Token = "0x4015984")]
    [FieldOffset(Offset = "0x94")]
    private int m_gpuVertexTexHeight;

    [Token(Token = "0x4015985")]
    [FieldOffset(Offset = "0x98")]
    private Material m_gpuSkinDeformMat;

    [Token(Token = "0x4015986")]
    [FieldOffset(Offset = "0xA0")]
    private Color[] m_gpuBoneData;

    [Token(Token = "0x4015987")]
    [FieldOffset(Offset = "0xA8")]
    private Texture2D m_gpuBones;

    [Token(Token = "0x4015988")]
    [FieldOffset(Offset = "0xB0")]
    private Texture2D m_gpuBoneIndices;

    [Token(Token = "0x4015989")]
    [FieldOffset(Offset = "0xB8")]
    private Texture2D[] m_gpuBaseVertices;

    [Token(Token = "0x401598A")]
    [FieldOffset(Offset = "0xC0")]
    private RenderTexture m_gpuPrevVertices;

    [Token(Token = "0x401598B")]
    [FieldOffset(Offset = "0xC8")]
    private RenderTexture m_gpuCurrVertices;

    [Token(Token = "0x401598C")]
    [FieldOffset(Offset = "0xD0")]
    private Mesh m_clonedMesh;

    [Token(Token = "0x401598D")]
    [FieldOffset(Offset = "0xD8")]
    private Matrix3x4 m_worldToLocalMatrix;

    [Token(Token = "0x401598E")]
    [FieldOffset(Offset = "0x108")]
    private Matrix3x4 m_prevLocalToWorld;

    [Token(Token = "0x401598F")]
    [FieldOffset(Offset = "0x138")]
    private Matrix3x4 m_currLocalToWorld;

    [Token(Token = "0x4015990")]
    [FieldOffset(Offset = "0x168")]
    private MaterialDesc[] m_sharedMaterials;

    [Token(Token = "0x4015991")]
    [FieldOffset(Offset = "0x170")]
    private ManualResetEvent m_asyncUpdateSignal;

    [Token(Token = "0x4015992")]
    [FieldOffset(Offset = "0x178")]
    private bool m_asyncUpdateTriggered;

    [Token(Token = "0x4015993")]
    [FieldOffset(Offset = "0x179")]
    private bool m_starting;

    [Token(Token = "0x4015994")]
    [FieldOffset(Offset = "0x17A")]
    private bool m_wasVisible;

    [Token(Token = "0x4015995")]
    [FieldOffset(Offset = "0x17B")]
    private bool m_useFallback;

    [Token(Token = "0x4015996")]
    [FieldOffset(Offset = "0x17C")]
    private bool m_useGPU;

    [Token(Token = "0x4015997")]
    [FieldOffset(Offset = "0x0")]
    private static HashSet<AmplifyMotionObjectBase> m_uniqueWarnings;

    [Token(Token = "0x60195E0")]
    [Address(RVA = "0x1A50440", Offset = "0x1A4EE40", VA = "0x181A50440")]
    public SkinnedState(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E0 token=0x60195E0 RVA=0x1A50440");
    }

    [Token(Token = "0x60195E1")]
    [Address(RVA = "0x1A50530", Offset = "0x1A4EF30", VA = "0x181A50530")]
    private void IssueWarning(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E1 token=0x60195E1 RVA=0x1A50530");
    }

    [Token(Token = "0x60195E2")]
    [Address(RVA = "0x1A50660", Offset = "0x1A4F060", VA = "0x181A50660")]
    private void IssueError(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E2 token=0x60195E2 RVA=0x1A50660");
    }

    [Token(Token = "0x60195E3")]
    [Address(RVA = "0x1A50790", Offset = "0x1A4F190", VA = "0x181A50790", Slot = "4")]
    internal override void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E3 token=0x60195E3 RVA=0x1A50790");
    }

    [Token(Token = "0x60195E4")]
    [Address(RVA = "0x1A51500", Offset = "0x1A4FF00", VA = "0x181A51500", Slot = "5")]
    internal override void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E4 token=0x60195E4 RVA=0x1A51500");
    }

    [Token(Token = "0x60195E5")]
    [Address(RVA = "0x1A51950", Offset = "0x1A50350", VA = "0x181A51950")]
    private bool InitializeGPUSkinDeform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E5 token=0x60195E5 RVA=0x1A51950");
    }

    [Token(Token = "0x60195E6")]
    [Address(RVA = "0x1A53580", Offset = "0x1A51F80", VA = "0x181A53580")]
    private void ShutdownGPUSkinDeform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E6 token=0x60195E6 RVA=0x1A53580");
    }

    [Token(Token = "0x60195E7")]
    [Address(RVA = "0x1A53FF0", Offset = "0x1A529F0", VA = "0x181A53FF0")]
    private void UpdateBonesGPU()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E7 token=0x60195E7 RVA=0x1A53FF0");
    }

    [Token(Token = "0x60195E8")]
    [Address(RVA = "0x1A54170", Offset = "0x1A52B70", VA = "0x181A54170")]
    private void UpdateVerticesGPU(CommandBuffer updateCB, bool starting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E8 token=0x60195E8 RVA=0x1A54170");
    }

    [Token(Token = "0x60195E9")]
    [Address(RVA = "0x1A54650", Offset = "0x1A53050", VA = "0x181A54650")]
    private void UpdateBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195E9 token=0x60195E9 RVA=0x1A54650");
    }

    [Token(Token = "0x60195EA")]
    [Address(RVA = "0x1A54AC0", Offset = "0x1A534C0", VA = "0x181A54AC0")]
    private void UpdateVerticesFallback(bool starting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195EA token=0x60195EA RVA=0x1A54AC0");
    }

    [Token(Token = "0x60195EB")]
    [Address(RVA = "0x1A55000", Offset = "0x1A53A00", VA = "0x181A55000")]
    private void AsyncUpdateVertices(bool starting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195EB token=0x60195EB RVA=0x1A55000");
    }

    [Token(Token = "0x60195EC")]
    [Address(RVA = "0x1A553B0", Offset = "0x1A53DB0", VA = "0x181A553B0")]
    private void InitializeBone1(Vector4[] baseVertices, int[] boneIndices)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195EC token=0x60195EC RVA=0x1A553B0");
    }

    [Token(Token = "0x60195ED")]
    [Address(RVA = "0x1A55630", Offset = "0x1A54030", VA = "0x181A55630")]
    private void InitializeBone2(Vector4[] baseVertices, int[] boneIndices, float[] boneWeights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195ED token=0x60195ED RVA=0x1A55630");
    }

    [Token(Token = "0x60195EE")]
    [Address(RVA = "0x1A55AD0", Offset = "0x1A544D0", VA = "0x181A55AD0")]
    private void InitializeBone4(Vector4[] baseVertices, int[] boneIndices, float[] boneWeights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195EE token=0x60195EE RVA=0x1A55AD0");
    }

    [Token(Token = "0x60195EF")]
    [Address(RVA = "0x1A56320", Offset = "0x1A54D20", VA = "0x181A56320")]
    private void UpdateVerticesBone1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195EF token=0x60195EF RVA=0x1A56320");
    }

    [Token(Token = "0x60195F0")]
    [Address(RVA = "0x1A56500", Offset = "0x1A54F00", VA = "0x181A56500")]
    private void UpdateVerticesBone2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F0 token=0x60195F0 RVA=0x1A56500");
    }

    [Token(Token = "0x60195F1")]
    [Address(RVA = "0x1A568F0", Offset = "0x1A552F0", VA = "0x181A568F0")]
    private void UpdateVerticesBone4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F1 token=0x60195F1 RVA=0x1A568F0");
    }

    [Token(Token = "0x60195F2")]
    [Address(RVA = "0x1A56F80", Offset = "0x1A55980", VA = "0x181A56F80", Slot = "6")]
    internal override void AsyncUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F2 token=0x60195F2 RVA=0x1A56F80");
    }

    [Token(Token = "0x60195F3")]
    [Address(RVA = "0x1A570D0", Offset = "0x1A55AD0", VA = "0x181A570D0", Slot = "7")]
    internal override void UpdateTransform(CommandBuffer updateCB, bool starting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F3 token=0x60195F3 RVA=0x1A570D0");
    }

    [Token(Token = "0x60195F4")]
    [Address(RVA = "0x1A57670", Offset = "0x1A56070", VA = "0x181A57670")]
    private void WaitForAsyncUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F4 token=0x60195F4 RVA=0x1A57670");
    }

    [Token(Token = "0x60195F5")]
    [Address(RVA = "0x1A57720", Offset = "0x1A56120", VA = "0x181A57720", Slot = "8")]
    internal override void RenderVectors(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F5 token=0x60195F5 RVA=0x1A57720");
    }

    [Token(Token = "0x60195F6")]
    [Address(RVA = "0x1A584A0", Offset = "0x1A56EA0", VA = "0x181A584A0")]
    static SkinnedState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F6 token=0x60195F6 RVA=0x1A584A0");
    }
}
