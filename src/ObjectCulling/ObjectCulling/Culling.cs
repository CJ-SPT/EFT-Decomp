// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using Unity.Profiling;
using UnityEngine;

namespace ObjectCulling;

[Token(Token = "0x2000004")]
public static class Culling
{
    [Token(Token = "0x4000002")]
    private const int STATIC_UPDATE_PERIOD = 20;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ProfilerMarker _updateMarker;

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x8")]
    private static readonly ProfilerMarker _customUpdateMarker;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x10")]
    private static readonly CullingObjects _objects;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x18")]
    private static readonly List<RenderStack> _renderStacks;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x20")]
    private static readonly HashSet<RenderStackStructure.Data.CameraType> _ignoreDistance;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x28")]
    private static readonly List<CullingView> _views;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x30")]
    private static int _frame;

    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private static bool IsLocked__BackingField;

    [Token(Token = "0x17000001")]
    public static int StaticCount
    {
        [Token(Token = "0x6000003")]
        [Address(RVA = "0x499E140", Offset = "0x499CB40", VA = "0x18499E140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x499E140"); }
    }

    [Token(Token = "0x17000002")]
    public static int DynamicCount
    {
        [Token(Token = "0x6000004")]
        [Address(RVA = "0x499E1E0", Offset = "0x499CBE0", VA = "0x18499E1E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x499E1E0"); }
    }

    [Token(Token = "0x17000003")]
    public static int VisibleCount
    {
        [Token(Token = "0x6000005")]
        [Address(RVA = "0x499E270", Offset = "0x499CC70", VA = "0x18499E270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x499E270"); }
    }

    [Token(Token = "0x17000004")]
    public static int ActiveCameraCount
    {
        [Token(Token = "0x6000006")]
        [Address(RVA = "0x499E2E0", Offset = "0x499CCE0", VA = "0x18499E2E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x499E2E0"); }
    }

    [Token(Token = "0x17000005")]
    public static bool IsLocked
    {
        [Token(Token = "0x6000007")]
        [Address(RVA = "0x499E360", Offset = "0x499CD60", VA = "0x18499E360")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x499E360"); }
        [Token(Token = "0x6000008")]
        [Address(RVA = "0x499E3C0", Offset = "0x499CDC0", VA = "0x18499E3C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x499E3C0"); }
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x499E420", Offset = "0x499CE20", VA = "0x18499E420")]
    public static void Register(ICullable cullable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x499E420");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x499E490", Offset = "0x499CE90", VA = "0x18499E490")]
    public static void Unregister(ICullable cullable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x499E490");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x499E680", Offset = "0x499D080", VA = "0x18499E680")]
    public static void Changed(ICullable cullable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x499E680");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x499E6F0", Offset = "0x499D0F0", VA = "0x18499E6F0")]
    public static void AddRenderStack(RenderStack renderStack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x499E6F0");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x499E850", Offset = "0x499D250", VA = "0x18499E850")]
    public static void RemoveRenderStack(RenderStack renderStack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x499E850");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x499E8E0", Offset = "0x499D2E0", VA = "0x18499E8E0")]
    public static void SetDistanceCulling(RenderStackStructure.Data.CameraType cameraType, bool isEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x499E8E0");
    }

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x499E9E0", Offset = "0x499D3E0", VA = "0x18499E9E0")]
    public static float GetCameraDistanceSqr(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x499E9E0");
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x499EB90", Offset = "0x499D590", VA = "0x18499EB90")]
    public static void LockState(bool isLocked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x499EB90");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x499EC30", Offset = "0x499D630", VA = "0x18499EC30")]
    public static void ForceEnable(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x499EC30");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x499EE00", Offset = "0x499D800", VA = "0x18499EE00")]
    public static void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x499EE00");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x499EF70", Offset = "0x499D970", VA = "0x18499EF70")]
    public static void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x499EF70");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x499F0A0", Offset = "0x499DAA0", VA = "0x18499F0A0")]
    private static void CollectViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x499F0A0");
    }

    [Token(Token = "0x6000015")]
    [Address(RVA = "0x499F4C0", Offset = "0x499DEC0", VA = "0x18499F4C0")]
    private static void CustomUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x499F4C0");
    }

    [Token(Token = "0x6000016")]
    [Address(RVA = "0x499F530", Offset = "0x499DF30", VA = "0x18499F530")]
    static Culling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x499F530");
    }
}
