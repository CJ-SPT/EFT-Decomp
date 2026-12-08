// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x200168C")]
[RequireComponent(typeof(AnyChart))]
[ExecuteInEditMode]
public abstract class ChartSettingItemBase : MonoBehaviour, IInternalSettings
{
    [Token(Token = "0x400871B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EventHandler m_OnDataUpdate;

    [Token(Token = "0x400871C")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private EventHandler m_OnDataChanged;

    [Token(Token = "0x400871D")]
    [FieldOffset(Offset = "0x30")]
    private AnyChart mChart;

    [Token(Token = "0x1700158B")]
    protected abstract Action<IInternalUse, bool> Assign
    {
        [Token(Token = "0x6009249")]
        get;
    }

    [Token(Token = "0x1700158C")]
    private AnyChart SafeChart
    {
        [Token(Token = "0x600924A")]
        [Address(RVA = "0x24C2D50", Offset = "0x24C1750", VA = "0x1824C2D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600924A token=0x600924A RVA=0x24C2D50"); }
    }

    [Token(Token = "0x14000180")]
    private event EventHandler OnDataUpdate
    {
        [Token(Token = "0x6009245")]
        [Address(RVA = "0x24C2990", Offset = "0x24C1390", VA = "0x1824C2990")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009245 token=0x6009245 RVA=0x24C2990"); }
        [Token(Token = "0x6009246")]
        [Address(RVA = "0x24C2A80", Offset = "0x24C1480", VA = "0x1824C2A80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009246 token=0x6009246 RVA=0x24C2A80"); }
    }

    [Token(Token = "0x14000181")]
    private event EventHandler OnDataChanged
    {
        [Token(Token = "0x6009247")]
        [Address(RVA = "0x24C2B70", Offset = "0x24C1570", VA = "0x1824C2B70")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009247 token=0x6009247 RVA=0x24C2B70"); }
        [Token(Token = "0x6009248")]
        [Address(RVA = "0x24C2C60", Offset = "0x24C1660", VA = "0x1824C2C60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009248 token=0x6009248 RVA=0x24C2C60"); }
    }

    [Token(Token = "0x14000182")]
    private event EventHandler ChartAndGraph_002EIInternalSettings_002EInternalOnDataUpdate
    {
        [Token(Token = "0x6009256")]
        [Address(RVA = "0x24C2990", Offset = "0x24C1390", VA = "0x1824C2990", Slot = "4")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009256 token=0x6009256 RVA=0x24C2990"); }
        [Token(Token = "0x6009257")]
        [Address(RVA = "0x24C2A80", Offset = "0x24C1480", VA = "0x1824C2A80", Slot = "5")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009257 token=0x6009257 RVA=0x24C2A80"); }
    }

    [Token(Token = "0x14000183")]
    private event EventHandler ChartAndGraph_002EIInternalSettings_002EInternalOnDataChanged
    {
        [Token(Token = "0x6009258")]
        [Address(RVA = "0x24C2B70", Offset = "0x24C1570", VA = "0x1824C2B70", Slot = "6")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009258 token=0x6009258 RVA=0x24C2B70"); }
        [Token(Token = "0x6009259")]
        [Address(RVA = "0x24C2C60", Offset = "0x24C1660", VA = "0x1824C2C60", Slot = "7")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009259 token=0x6009259 RVA=0x24C2C60"); }
    }

    [Token(Token = "0x600924B")]
    [Address(RVA = "0x24C2E90", Offset = "0x24C1890", VA = "0x1824C2E90")]
    protected void AddInnerItem(IInternalSettings item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600924B token=0x600924B RVA=0x24C2E90");
    }

    [Token(Token = "0x600924C")]
    [Address(RVA = "0x117FE70", Offset = "0x117E870", VA = "0x18117FE70")]
    private void Item_InternalOnDataUpdate(object sender, EventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600924C token=0x600924C RVA=0x117FE70");
    }

    [Token(Token = "0x600924D")]
    [Address(RVA = "0x8F3160", Offset = "0x8F1B60", VA = "0x1808F3160")]
    private void Item_InternalOnDataChanged(object sender, EventArgs e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600924D token=0x600924D RVA=0x8F3160");
    }

    [Token(Token = "0x600924E")]
    [Address(RVA = "0x24C2F90", Offset = "0x24C1990", VA = "0x1824C2F90", Slot = "9")]
    protected virtual void RaiseOnChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600924E token=0x600924E RVA=0x24C2F90");
    }

    [Token(Token = "0x600924F")]
    [Address(RVA = "0x24C3010", Offset = "0x24C1A10", VA = "0x1824C3010", Slot = "10")]
    protected virtual void RaiseOnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600924F token=0x600924F RVA=0x24C3010");
    }

    [Token(Token = "0x6009250")]
    [Address(RVA = "0x24C3090", Offset = "0x24C1A90", VA = "0x1824C3090")]
    private void SafeAssign(bool clear)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009250 token=0x6009250 RVA=0x24C3090");
    }

    [Token(Token = "0x6009251")]
    [Address(RVA = "0x24C31B0", Offset = "0x24C1BB0", VA = "0x1824C31B0", Slot = "11")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009251 token=0x6009251 RVA=0x24C31B0");
    }

    [Token(Token = "0x6009252")]
    [Address(RVA = "0x24C31C0", Offset = "0x24C1BC0", VA = "0x1824C31C0", Slot = "12")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009252 token=0x6009252 RVA=0x24C31C0");
    }

    [Token(Token = "0x6009253")]
    [Address(RVA = "0x24C31C0", Offset = "0x24C1BC0", VA = "0x1824C31C0", Slot = "13")]
    protected virtual void OnDestory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009253 token=0x6009253 RVA=0x24C31C0");
    }

    [Token(Token = "0x6009254")]
    [Address(RVA = "0x24C31D0", Offset = "0x24C1BD0", VA = "0x1824C31D0", Slot = "14")]
    protected virtual void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009254 token=0x6009254 RVA=0x24C31D0");
    }

    [Token(Token = "0x6009255")]
    [Address(RVA = "0x24C31B0", Offset = "0x24C1BB0", VA = "0x1824C31B0", Slot = "15")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009255 token=0x6009255 RVA=0x24C31B0");
    }

    [Token(Token = "0x600925A")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected ChartSettingItemBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600925A token=0x600925A RVA=0x6C3700");
    }
}
