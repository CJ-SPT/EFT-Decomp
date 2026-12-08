// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;

namespace ObjectCulling;

[Token(Token = "0x2000006")]
internal sealed class CullingObjects
{
    [Token(Token = "0x2000007")]
    private struct Entry
    {
        [Token(Token = "0x4000011")]
        [FieldOffset(Offset = "0x0")]
        public ICullable Cullable;

        [Token(Token = "0x4000012")]
        [FieldOffset(Offset = "0x8")]
        public int FoundFrame;

        [Token(Token = "0x4000013")]
        [FieldOffset(Offset = "0xC")]
        public bool IsDynamic;

        [Token(Token = "0x4000014")]
        [FieldOffset(Offset = "0xD")]
        public bool IsVisible;

        [Token(Token = "0x4000015")]
        [FieldOffset(Offset = "0xE")]
        public bool IsAutocullVisible;

        [Token(Token = "0x4000016")]
        [FieldOffset(Offset = "0xF")]
        public bool IsSynced;
    }

    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<ICullable, int> _indices;

    [Token(Token = "0x400000C")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<ICullable> _dynamic;

    [Token(Token = "0x400000D")]
    [FieldOffset(Offset = "0x20")]
    private Entry[] _entries;

    [Token(Token = "0x400000E")]
    [FieldOffset(Offset = "0x28")]
    private int _count;

    [Token(Token = "0x400000F")]
    [FieldOffset(Offset = "0x2C")]
    private int _visibleCount;

    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x30")]
    private FastFrustumSearch _search;

    [Token(Token = "0x1700000C")]
    public int Count
    {
        [Token(Token = "0x6000023")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x75EB90"); }
    }

    [Token(Token = "0x1700000D")]
    public int DynamicCount
    {
        [Token(Token = "0x6000024")]
        [Address(RVA = "0x499F8B0", Offset = "0x499E2B0", VA = "0x18499F8B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x499F8B0"); }
    }

    [Token(Token = "0x1700000E")]
    public int VisibleCount
    {
        [Token(Token = "0x6000025")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x871A50"); }
    }

    [Token(Token = "0x6000026")]
    [Address(RVA = "0x499F900", Offset = "0x499E300", VA = "0x18499F900")]
    public void Register(ICullable cullable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0x499F900");
    }

    [Token(Token = "0x6000027")]
    [Address(RVA = "0x499FCF0", Offset = "0x499E6F0", VA = "0x18499FCF0")]
    public bool Unregister(ICullable cullable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x499FCF0");
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x499FFC0", Offset = "0x499E9C0", VA = "0x18499FFC0")]
    public void Changed(ICullable cullable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x499FFC0");
    }

    [Token(Token = "0x6000029")]
    [Address(RVA = "0x49A00B0", Offset = "0x499EAB0", VA = "0x1849A00B0")]
    public void Cull(IReadOnlyList<CullingView> views, int frame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x49A00B0");
    }

    [Token(Token = "0x600002A")]
    [Address(RVA = "0x49A0290", Offset = "0x499EC90", VA = "0x1849A0290")]
    public void Update(int frame, int staticPeriod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x49A0290");
    }

    [Token(Token = "0x600002B")]
    [Address(RVA = "0x49A0460", Offset = "0x499EE60", VA = "0x1849A0460")]
    public void ForceEnable(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x49A0460");
    }

    [Token(Token = "0x600002C")]
    [Address(RVA = "0x49A05D0", Offset = "0x499EFD0", VA = "0x1849A05D0")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x49A05D0");
    }

    [Token(Token = "0x600002D")]
    [Address(RVA = "0x49A0660", Offset = "0x499F060", VA = "0x1849A0660")]
    private void RefreshDynamic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x49A0660");
    }

    [Token(Token = "0x600002E")]
    [Address(RVA = "0x49A0750", Offset = "0x499F150", VA = "0x1849A0750")]
    private void Find(IReadOnlyList<CullingView> views, int frame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x49A0750");
    }

    [Token(Token = "0x600002F")]
    [Address(RVA = "0x49A0B20", Offset = "0x499F520", VA = "0x1849A0B20")]
    private void Apply(int frame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x49A0B20");
    }

    [Token(Token = "0x6000030")]
    [Address(RVA = "0x49A0C30", Offset = "0x499F630", VA = "0x1849A0C30")]
    private void CustomUpdate(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=0x49A0C30");
    }

    [Token(Token = "0x6000031")]
    [Address(RVA = "0x49A0CB0", Offset = "0x499F6B0", VA = "0x1849A0CB0")]
    private void SetDynamic(int index, bool isDynamic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=0x49A0CB0");
    }

    [Token(Token = "0x6000032")]
    [Address(RVA = "0x49A0DD0", Offset = "0x499F7D0", VA = "0x1849A0DD0")]
    private void Refresh(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x49A0DD0");
    }

    [Token(Token = "0x6000033")]
    [Address(RVA = "0x49A0E70", Offset = "0x499F870", VA = "0x1849A0E70")]
    private void Build()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0x49A0E70");
    }

    [Token(Token = "0x6000034")]
    [Address(RVA = "0x49A0F70", Offset = "0x499F970", VA = "0x1849A0F70")]
    private void Append(ICullable cullable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x49A0F70");
    }

    [Token(Token = "0x6000035")]
    [Address(RVA = "0x49A1070", Offset = "0x499FA70", VA = "0x1849A1070")]
    private void SetBounds(int index, ICullable cullable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x49A1070");
    }

    [Token(Token = "0x6000036")]
    [Address(RVA = "0x49A1200", Offset = "0x499FC00", VA = "0x1849A1200")]
    public CullingObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0x49A1200");
    }
}
