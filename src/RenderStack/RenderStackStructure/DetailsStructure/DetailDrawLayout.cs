// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002E6")]
internal sealed class DetailDrawLayout : IDisposable
{
    [Token(Token = "0x4001325")]
    public const uint NoDraw = 4294967295u;

    [Token(Token = "0x4001326")]
    public const int MaxDraws = 32;

    [Token(Token = "0x4001327")]
    internal const int ArgsUintsPerDraw = 5;

    [Token(Token = "0x4001328")]
    internal const int ArgsStride = 20;

    [Token(Token = "0x4001329")]
    private const int CapacityQuantum = 1024;

    [Token(Token = "0x400132A")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<DetailDraw> _draws;

    [Token(Token = "0x400132B")]
    [FieldOffset(Offset = "0x18")]
    private readonly Texture2DListStorage _textures;

    [Token(Token = "0x400132C")]
    [FieldOffset(Offset = "0x20")]
    private readonly bool _shadows;

    [Token(Token = "0x400132D")]
    [FieldOffset(Offset = "0x28")]
    private readonly uint[] _routing;

    [Token(Token = "0x400132E")]
    [FieldOffset(Offset = "0x30")]
    private readonly uint[] _cameraArgsTemplate;

    [Token(Token = "0x400132F")]
    [FieldOffset(Offset = "0x38")]
    private readonly uint[] _argsTemplate;

    [Token(Token = "0x4001330")]
    [FieldOffset(Offset = "0x40")]
    private GraphicsBuffer _routingBuffer;

    [Token(Token = "0x4001331")]
    [FieldOffset(Offset = "0x48")]
    private GraphicsBuffer _drawRanges;

    [Token(Token = "0x4001332")]
    [FieldOffset(Offset = "0x50")]
    private DetailDrawRange[] _drawRangesCpu;

    [Token(Token = "0x4001333")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private int CameraVisibleCapacity__BackingField;

    [Token(Token = "0x4001334")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private int VisibleCapacity__BackingField;

    [Token(Token = "0x17000792")]
    public IReadOnlyList<DetailDraw> Draws
    {
        [Token(Token = "0x6001378")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001378 token=0x6001378 RVA=0x747140"); }
    }

    [Token(Token = "0x17000793")]
    public int DrawCount
    {
        [Token(Token = "0x6001379")]
        [Address(RVA = "0x4B84460", Offset = "0x4B82E60", VA = "0x184B84460")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001379 token=0x6001379 RVA=0x4B84460"); }
    }

    [Token(Token = "0x17000794")]
    public int RangeCount
    {
        [Token(Token = "0x600137A")]
        [Address(RVA = "0x4B844B0", Offset = "0x4B82EB0", VA = "0x184B844B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600137A token=0x600137A RVA=0x4B844B0"); }
    }

    [Token(Token = "0x17000795")]
    public bool HasShadows
    {
        [Token(Token = "0x600137B")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x0600137B nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadows;
        }
    }

    [Token(Token = "0x17000796")]
    public GraphicsBuffer RoutingBuffer
    {
        [Token(Token = "0x600137C")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600137C nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._routingBuffer;
        }
    }

    [Token(Token = "0x17000797")]
    public GraphicsBuffer DrawRangesBuffer
    {
        [Token(Token = "0x600137D")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600137D nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawRanges;
        }
    }

    [Token(Token = "0x17000798")]
    public uint[] CameraArgsTemplate
    {
        [Token(Token = "0x600137E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600137E nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cameraArgsTemplate;
        }
    }

    [Token(Token = "0x17000799")]
    public uint[] ArgsTemplate
    {
        [Token(Token = "0x600137F")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600137F nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._argsTemplate;
        }
    }

    [Token(Token = "0x1700079A")]
    public int CameraVisibleCapacity
    {
        [Token(Token = "0x6001380")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001380 nativeRVA=0xCB3470.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CameraVisibleCapacity__BackingField;
        }
        [Token(Token = "0x6001381")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001381 nativeRVA=0xCC40B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.CameraVisibleCapacity__BackingField = value;
        }
    }

    [Token(Token = "0x1700079B")]
    public int VisibleCapacity
    {
        [Token(Token = "0x6001382")]
        [Address(RVA = "0x702D00", Offset = "0x701700", VA = "0x180702D00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001382 nativeRVA=0x702D00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.VisibleCapacity__BackingField;
        }
        [Token(Token = "0x6001383")]
        [Address(RVA = "0x702D10", Offset = "0x701710", VA = "0x180702D10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001383 nativeRVA=0x702D10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.VisibleCapacity__BackingField = value;
        }
    }

    [Token(Token = "0x6001384")]
    [Address(RVA = "0x4B84500", Offset = "0x4B82F00", VA = "0x184B84500")]
    public DetailDrawLayout(DetailCollection collection, bool shadows, bool motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001384 token=0x6001384 RVA=0x4B84500");
    }

    [Token(Token = "0x6001385")]
    [Address(RVA = "0x4B853C0", Offset = "0x4B83DC0", VA = "0x184B853C0")]
    public bool UpdateCapacities(int[] perPrototypeCounts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001385 token=0x6001385 RVA=0x4B853C0");
    }

    [Token(Token = "0x6001386")]
    [Address(RVA = "0x4B859D0", Offset = "0x4B843D0", VA = "0x184B859D0")]
    private static int Capacity(List<int> prototypes, int[] perPrototypeCounts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001386 token=0x6001386 RVA=0x4B859D0");
    }

    [Token(Token = "0x6001387")]
    [Address(RVA = "0x4B85AB0", Offset = "0x4B844B0", VA = "0x184B85AB0")]
    private static void WriteArgs(uint[] args, int draw, Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001387 token=0x6001387 RVA=0x4B85AB0");
    }

    [Token(Token = "0x6001388")]
    [Address(RVA = "0x4B85BA0", Offset = "0x4B845A0", VA = "0x184B85BA0")]
    private static bool HasShadowCaster(DetailCollection collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001388 token=0x6001388 RVA=0x4B85BA0");
    }

    [Token(Token = "0x6001389")]
    [Address(RVA = "0x4B85C40", Offset = "0x4B84640", VA = "0x184B85C40")]
    private bool WriteIfChanged(int index, in DetailDrawRange value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001389 token=0x6001389 RVA=0x4B85C40");
    }

    [Token(Token = "0x600138A")]
    [Address(RVA = "0x4B85CA0", Offset = "0x4B846A0", VA = "0x184B85CA0")]
    private static bool WriteIfChanged(ConstantBuffer<DetailDrawCB> cb, in DetailDrawCB value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138A token=0x600138A RVA=0x4B85CA0");
    }

    [Token(Token = "0x600138B")]
    [Address(RVA = "0x4B85D70", Offset = "0x4B84770", VA = "0x184B85D70")]
    public void UpdateTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138B token=0x600138B RVA=0x4B85D70");
    }

    [Token(Token = "0x600138C")]
    [Address(RVA = "0x4B85EA0", Offset = "0x4B848A0", VA = "0x184B85EA0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600138C token=0x600138C RVA=0x4B85EA0");
    }
}
