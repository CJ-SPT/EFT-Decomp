// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000F7")]
public sealed class WboitSmokeVolume : IDisposable
{
    [Token(Token = "0x400079E")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<GpuParticle> _particles;

    [Token(Token = "0x400079F")]
    [FieldOffset(Offset = "0x18")]
    private readonly WboitObject _compositeObject;

    [Token(Token = "0x40007A0")]
    [FieldOffset(Offset = "0x20")]
    private Bounds _localBounds;

    [Token(Token = "0x40007A1")]
    [FieldOffset(Offset = "0x38")]
    private bool _hasLocalBounds;

    [Token(Token = "0x40007A2")]
    [FieldOffset(Offset = "0x3C")]
    private int _dataVersion;

    [Token(Token = "0x40007A3")]
    [FieldOffset(Offset = "0x40")]
    private int _dirtyStartIndex;

    [Token(Token = "0x40007A4")]
    [FieldOffset(Offset = "0x44")]
    private int _dirtyCount;

    [Token(Token = "0x40007A5")]
    [FieldOffset(Offset = "0x48")]
    private bool _isDisposed;

    [Token(Token = "0x40007A6")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private readonly int Id__BackingField;

    [Token(Token = "0x170002E9")]
    public int Id
    {
        [Token(Token = "0x60006B3")]
        [Address(RVA = "0xC6E450", Offset = "0xC6CE50", VA = "0x180C6E450")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060006B3 nativeRVA=0xC6E450.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
    }

    [Token(Token = "0x170002EA")]
    public List<GpuParticle> ParticleStorage
    {
        [Token(Token = "0x60006B4")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060006B4 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._particles;
        }
    }

    [Token(Token = "0x170002EB")]
    public int ParticleCount
    {
        [Token(Token = "0x60006B5")]
        [Address(RVA = "0x4ABCCA0", Offset = "0x4ABB6A0", VA = "0x184ABCCA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B5 token=0x60006B5 RVA=0x4ABCCA0"); }
    }

    [Token(Token = "0x170002EC")]
    public int DataVersion
    {
        [Token(Token = "0x60006B6")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get
        {
            // Reimplemented token=0x060006B6 nativeRVA=0x871A80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dataVersion;
        }
    }

    [Token(Token = "0x170002ED")]
    public int DirtyStartIndex
    {
        [Token(Token = "0x60006B7")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get
        {
            // Reimplemented token=0x060006B7 nativeRVA=0x759E00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dirtyStartIndex;
        }
    }

    [Token(Token = "0x170002EE")]
    public int DirtyCount
    {
        [Token(Token = "0x60006B8")]
        [Address(RVA = "0x954BF0", Offset = "0x9535F0", VA = "0x180954BF0")]
        get
        {
            // Reimplemented token=0x060006B8 nativeRVA=0x954BF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dirtyCount;
        }
    }

    [Token(Token = "0x170002EF")]
    public bool HasDirtyRange
    {
        [Token(Token = "0x60006B9")]
        [Address(RVA = "0x4ABCCF0", Offset = "0x4ABB6F0", VA = "0x184ABCCF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B9 token=0x60006B9 RVA=0x4ABCCF0"); }
    }

    [Token(Token = "0x170002F0")]
    public bool HasLocalBounds
    {
        [Token(Token = "0x60006BA")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        get
        {
            // Reimplemented token=0x060006BA nativeRVA=0x73CB70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hasLocalBounds;
        }
    }

    [Token(Token = "0x60006BB")]
    [Address(RVA = "0x4ABCD00", Offset = "0x4ABB700", VA = "0x184ABCD00")]
    public WboitSmokeVolume(int id, WboitSmokeSettings settings, Vector3 origin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BB token=0x60006BB RVA=0x4ABCD00");
    }

    [Token(Token = "0x60006BC")]
    [Address(RVA = "0x4ABCFC0", Offset = "0x4ABB9C0", VA = "0x184ABCFC0")]
    public Bounds GetWorldBounds(Vector3 origin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BC token=0x60006BC RVA=0x4ABCFC0");
    }

    [Token(Token = "0x60006BD")]
    [Address(RVA = "0x4ABD020", Offset = "0x4ABBA20", VA = "0x184ABD020")]
    public void Append(GpuParticle particle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BD token=0x60006BD RVA=0x4ABD020");
    }

    [Token(Token = "0x60006BE")]
    [Address(RVA = "0x4ABD0F0", Offset = "0x4ABBAF0", VA = "0x184ABD0F0")]
    public void MarkAppended(int startIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BE token=0x60006BE RVA=0x4ABD0F0");
    }

    [Token(Token = "0x60006BF")]
    [Address(RVA = "0x4ABD150", Offset = "0x4ABBB50", VA = "0x184ABD150")]
    public void EncapsulateBounds(Bounds appendBounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006BF token=0x60006BF RVA=0x4ABD150");
    }

    [Token(Token = "0x60006C0")]
    [Address(RVA = "0x4ABD1D0", Offset = "0x4ABBBD0", VA = "0x184ABD1D0")]
    public void ClearDirtyRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C0 token=0x60006C0 RVA=0x4ABD1D0");
    }

    [Token(Token = "0x60006C1")]
    [Address(RVA = "0x4ABD1E0", Offset = "0x4ABBBE0", VA = "0x184ABD1E0")]
    public void ApplyComposite(WboitTargetHandler targetHandler, float totalAlpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C1 token=0x60006C1 RVA=0x4ABD1E0");
    }

    [Token(Token = "0x60006C2")]
    [Address(RVA = "0x4ABD210", Offset = "0x4ABBC10", VA = "0x184ABD210")]
    public void SetCompositeVisible(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C2 token=0x60006C2 RVA=0x4ABD210");
    }

    [Token(Token = "0x60006C3")]
    [Address(RVA = "0x4ABD240", Offset = "0x4ABBC40", VA = "0x184ABD240", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C3 token=0x60006C3 RVA=0x4ABD240");
    }

    [Token(Token = "0x60006C4")]
    [Address(RVA = "0x4ABD310", Offset = "0x4ABBD10", VA = "0x184ABD310")]
    private void MarkDirtyRange(int startIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C4 token=0x60006C4 RVA=0x4ABD310");
    }
}
