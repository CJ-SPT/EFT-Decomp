// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

[Token(Token = "0x2001689")]
public abstract class ChartMeshBase : IChartMesh
{
    [Token(Token = "0x400870C")]
    [FieldOffset(Offset = "0x10")]
    private List<BillboardText> mText;

    [Token(Token = "0x400870D")]
    [FieldOffset(Offset = "0x18")]
    private List<BillboardText> mCurrentTexts;

    [Token(Token = "0x400870E")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<string, BillboardText> mRecycled;

    [Token(Token = "0x400870F")]
    [FieldOffset(Offset = "0x28")]
    private List<BillboardText> mCached;

    [Token(Token = "0x4008710")]
    [FieldOffset(Offset = "0x30")]
    private float innerTile;

    [Token(Token = "0x4008711")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private ChartOrientation Orientation__BackingField;

    [Token(Token = "0x4008712")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private float Offset__BackingField;

    [Token(Token = "0x4008713")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private float Length__BackingField;

    [Token(Token = "0x4008714")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool RecycleText__BackingField;

    [Token(Token = "0x4008715")]
    [FieldOffset(Offset = "0x48")]
    private Vector2[][] mUvs;

    [Token(Token = "0x4008716")]
    [FieldOffset(Offset = "0x50")]
    private Vector2[] mTmpUv;

    [Token(Token = "0x17001580")]
    public ChartOrientation Orientation
    {
        [Token(Token = "0x6009210")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009210 nativeRVA=0x70EAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Orientation__BackingField;
        }
        [Token(Token = "0x6009211")]
        [Address(RVA = "0x75CC70", Offset = "0x75B670", VA = "0x18075CC70")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009211 nativeRVA=0x75CC70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Orientation__BackingField = value;
        }
    }

    [Token(Token = "0x17001581")]
    public float Tile
    {
        [Token(Token = "0x6009212")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "5")]
        get
        {
            // Reimplemented token=0x06009212 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.innerTile;
        }
        [Token(Token = "0x6009213")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520", Slot = "6")]
        set
        {
            // Reimplemented token=0x06009213 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.innerTile = value;
        }
    }

    [Token(Token = "0x17001582")]
    public float Offset
    {
        [Token(Token = "0x6009214")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009214 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Offset__BackingField;
        }
        [Token(Token = "0x6009215")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10", Slot = "8")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009215 nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Offset__BackingField = value;
        }
    }

    [Token(Token = "0x17001583")]
    public float Length
    {
        [Token(Token = "0x6009216")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009216 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Length__BackingField;
        }
        [Token(Token = "0x6009217")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30", Slot = "10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009217 nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Length__BackingField = value;
        }
    }

    [Token(Token = "0x17001584")]
    public bool RecycleText
    {
        [Token(Token = "0x6009218")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009218 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RecycleText__BackingField;
        }
        [Token(Token = "0x6009219")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06009219 nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RecycleText__BackingField = value;
        }
    }

    [Token(Token = "0x17001585")]
    public virtual List<BillboardText> CurrentTextObjects
    {
        [Token(Token = "0x600921B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "16")]
        get
        {
            // Reimplemented token=0x0600921B nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mCurrentTexts;
        }
    }

    [Token(Token = "0x17001586")]
    public virtual List<BillboardText> TextObjects
    {
        [Token(Token = "0x600921C")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "17")]
        get
        {
            // Reimplemented token=0x0600921C nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mText;
        }
    }

    [Token(Token = "0x600921A")]
    [Address(RVA = "0x24BF970", Offset = "0x24BE370", VA = "0x1824BF970")]
    public ChartMeshBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600921A token=0x600921A RVA=0x24BF970");
    }

    [Token(Token = "0x600921D")]
    [Address(RVA = "0x24BFDB0", Offset = "0x24BE7B0", VA = "0x1824BFDB0")]
    protected Vector2[] GetUvs(Rect rect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600921D token=0x600921D RVA=0x24BFDB0");
    }

    [Token(Token = "0x600921E")]
    [Address(RVA = "0x24BFDE0", Offset = "0x24BE7E0", VA = "0x1824BFDE0", Slot = "18")]
    public virtual void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600921E token=0x600921E RVA=0x24BFDE0");
    }

    [Token(Token = "0x600921F")]
    [Address(RVA = "0x24C00C0", Offset = "0x24BEAC0", VA = "0x1824C00C0")]
    protected Vector2[] GetUvs(Rect rect, ChartOrientation orientaion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600921F token=0x600921F RVA=0x24C00C0");
    }

    [Token(Token = "0x6009220")]
    [Address(RVA = "0x24C02C0", Offset = "0x24BECC0", VA = "0x1824C02C0")]
    private void DestoryBillboard(BillboardText t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009220 token=0x6009220 RVA=0x24C02C0");
    }

    [Token(Token = "0x6009221")]
    [Address(RVA = "0x24C06B0", Offset = "0x24BF0B0", VA = "0x1824C06B0")]
    public void DestoryRecycled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009221 token=0x6009221 RVA=0x24C06B0");
    }

    [Token(Token = "0x6009222")]
    [Address(RVA = "0x24C0980", Offset = "0x24BF380", VA = "0x1824C0980", Slot = "19")]
    [CanBeNull]
    public virtual BillboardText AddText(
        AnyChart chart,
        Text prefab,
        Transform parentTransform,
        int fontSize,
        float fontSharpness,
        string text,
        float x,
        float y,
        float z,
        float angle,
        object userData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009222 token=0x6009222 RVA=0x24C0980");
    }

    [Token(Token = "0x6009223")]
    public abstract void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom);

    [Token(Token = "0x6009224")]
    public abstract void AddXYRect(Rect rect, int subMeshGroup, float depth);

    [Token(Token = "0x6009225")]
    public abstract void AddXZRect(Rect rect, int subMeshGroup, float yPosition);

    [Token(Token = "0x6009226")]
    public abstract void AddYZRect(Rect rect, int subMeshGroup, float xPosition);
}
