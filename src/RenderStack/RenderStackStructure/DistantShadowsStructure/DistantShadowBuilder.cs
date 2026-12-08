// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine.Rendering;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002A5")]
internal sealed class DistantShadowBuilder
{
    [Token(Token = "0x40011AD")]
    [FieldOffset(Offset = "0x10")]
    private readonly bool _disableWind;

    [Token(Token = "0x40011AE")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<int> _sourceCounts;

    [Token(Token = "0x40011AF")]
    [FieldOffset(Offset = "0x20")]
    private DistantShadowCaster[] _casters;

    [Token(Token = "0x40011B0")]
    [FieldOffset(Offset = "0x28")]
    private IReadOnlyList<IDistantShadowCasters> _sources;

    [Token(Token = "0x40011B1")]
    [FieldOffset(Offset = "0x30")]
    private DistantShadowMap _target;

    [Token(Token = "0x40011B2")]
    [FieldOffset(Offset = "0x38")]
    private int _next;

    [Token(Token = "0x40011B3")]
    [FieldOffset(Offset = "0x3C")]
    private int _source;

    [Token(Token = "0x40011B4")]
    [FieldOffset(Offset = "0x40")]
    private int _sourceNext;

    [Token(Token = "0x40011B5")]
    [FieldOffset(Offset = "0x44")]
    private bool _cleared;

    [Token(Token = "0x40011B6")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private double StartTime__BackingField;

    [Token(Token = "0x17000705")]
    public DistantShadowMap Target
    {
        [Token(Token = "0x60011C6")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060011C6 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._target;
        }
    }

    [Token(Token = "0x17000706")]
    public bool IsComplete
    {
        [Token(Token = "0x60011C7")]
        [Address(RVA = "0x4B69A20", Offset = "0x4B68420", VA = "0x184B69A20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C7 token=0x60011C7 RVA=0x4B69A20"); }
    }

    [Token(Token = "0x17000707")]
    public float Progress
    {
        [Token(Token = "0x60011C8")]
        [Address(RVA = "0x4B69A90", Offset = "0x4B68490", VA = "0x184B69A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011C8 token=0x60011C8 RVA=0x4B69A90"); }
    }

    [Token(Token = "0x17000708")]
    public double StartTime
    {
        [Token(Token = "0x60011C9")]
        [Address(RVA = "0xCE5AC0", Offset = "0xCE44C0", VA = "0x180CE5AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060011C9 nativeRVA=0xCE5AC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.StartTime__BackingField;
        }
        [Token(Token = "0x60011CA")]
        [Address(RVA = "0xCE5AD0", Offset = "0xCE44D0", VA = "0x180CE5AD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060011CA nativeRVA=0xCE5AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.StartTime__BackingField = value;
        }
    }

    [Token(Token = "0x60011CB")]
    [Address(RVA = "0x4B69AE0", Offset = "0x4B684E0", VA = "0x184B69AE0")]
    public DistantShadowBuilder(bool disableWind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011CB token=0x60011CB RVA=0x4B69AE0");
    }

    [Token(Token = "0x60011CC")]
    [Address(RVA = "0x4B69BB0", Offset = "0x4B685B0", VA = "0x184B69BB0")]
    public void Begin(DistantShadowMap target, DistantShadowCaster[] casters, IReadOnlyList<IDistantShadowCasters> sources, double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011CC token=0x60011CC RVA=0x4B69BB0");
    }

    [Token(Token = "0x60011CD")]
    [Address(RVA = "0x4B6A010", Offset = "0x4B68A10", VA = "0x184B6A010")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011CD token=0x60011CD RVA=0x4B6A010");
    }

    [Token(Token = "0x60011CE")]
    [Address(RVA = "0x4B6A160", Offset = "0x4B68B60", VA = "0x184B6A160")]
    public void Record(CommandBuffer commands, int drawBudget, int instanceBudget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011CE token=0x60011CE RVA=0x4B6A160");
    }

    [Token(Token = "0x60011CF")]
    [Address(RVA = "0x4B6A3C0", Offset = "0x4B68DC0", VA = "0x184B6A3C0")]
    private void SetTarget(CommandBuffer commands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011CF token=0x60011CF RVA=0x4B6A3C0");
    }

    [Token(Token = "0x60011D0")]
    [Address(RVA = "0x4B6A770", Offset = "0x4B69170", VA = "0x184B6A770")]
    private void RecordCasters(CommandBuffer commands, int budget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D0 token=0x60011D0 RVA=0x4B6A770");
    }

    [Token(Token = "0x60011D1")]
    [Address(RVA = "0x4B6AAA0", Offset = "0x4B694A0", VA = "0x184B6AAA0")]
    private void RecordSources(CommandBuffer commands, int budget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D1 token=0x60011D1 RVA=0x4B6AAA0");
    }

    [Token(Token = "0x60011D2")]
    [Address(RVA = "0x4B6AC10", Offset = "0x4B69610", VA = "0x184B6AC10")]
    private static bool CanDraw(in DistantShadowProjection projection, in DistantShadowCaster caster)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011D2 token=0x60011D2 RVA=0x4B6AC10");
    }
}
