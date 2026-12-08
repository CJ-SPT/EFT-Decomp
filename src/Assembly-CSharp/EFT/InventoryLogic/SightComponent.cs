// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DB3")]
public class SightComponent : ItemComponent
{
    [Token(Token = "0x400F56B")]
    [FieldOffset(Offset = "0x18")]
    public Vector3[][] OpticCalibrationPoints;

    [Token(Token = "0x400F56C")]
    [FieldOffset(Offset = "0x20")]
    private ISightComponentTemplate _template;

    [Token(Token = "0x400F56D")]
    [FieldOffset(Offset = "0x28")]
    [Diffable]
    public int[] ScopesCurrentCalibPointIndexes;

    [Token(Token = "0x400F56E")]
    [FieldOffset(Offset = "0x30")]
    [Diffable]
    public int[] ScopesSelectedModes;

    [Token(Token = "0x400F56F")]
    [FieldOffset(Offset = "0x38")]
    [Diffable]
    public int SelectedScope;

    [Token(Token = "0x400F570")]
    [FieldOffset(Offset = "0x3C")]
    [Diffable]
    public float ScopeZoomValue;

    [Token(Token = "0x17002BC9")]
    public int ScopesCount
    {
        [Token(Token = "0x6011A12")]
        [Address(RVA = "0x10762B0", Offset = "0x1074CB0", VA = "0x1810762B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A12 token=0x6011A12 RVA=0x10762B0"); }
    }

    [Token(Token = "0x17002BCA")]
    public string CustomAimPlane
    {
        [Token(Token = "0x6011A13")]
        [Address(RVA = "0x1076300", Offset = "0x1074D00", VA = "0x181076300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A13 token=0x6011A13 RVA=0x1076300"); }
    }

    [Token(Token = "0x17002BCB")]
    public IAdjustableOpticData AdjustableOpticData
    {
        [Token(Token = "0x6011A14")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A14 token=0x6011A14 RVA=0x710A10"); }
    }

    [Token(Token = "0x17002BCC")]
    public int SelectedScopeIndex
    {
        [Token(Token = "0x6011A15")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x06011A15 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SelectedScope;
        }
        [Token(Token = "0x6011A16")]
        [Address(RVA = "0x1076350", Offset = "0x1074D50", VA = "0x181076350")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A16 token=0x6011A16 RVA=0x1076350"); }
    }

    [Token(Token = "0x17002BCD")]
    public int SelectedScopeMode
    {
        [Token(Token = "0x6011A17")]
        [Address(RVA = "0x10763F0", Offset = "0x1074DF0", VA = "0x1810763F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A17 token=0x6011A17 RVA=0x10763F0"); }
        [Token(Token = "0x6011A18")]
        [Address(RVA = "0x1076430", Offset = "0x1074E30", VA = "0x181076430")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A18 token=0x6011A18 RVA=0x1076430"); }
    }

    [Token(Token = "0x17002BCE")]
    public float GetCurrentSensitivity
    {
        [Token(Token = "0x6011A1D")]
        [Address(RVA = "0x10768D0", Offset = "0x10752D0", VA = "0x1810768D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A1D token=0x6011A1D RVA=0x10768D0"); }
    }

    [Token(Token = "0x6011A19")]
    [Address(RVA = "0x10764E0", Offset = "0x1074EE0", VA = "0x1810764E0")]
    public void SetScopeMode(int scopeIndex, int mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A19 token=0x6011A19 RVA=0x10764E0");
    }

    [Token(Token = "0x6011A1A")]
    [Address(RVA = "0x10765A0", Offset = "0x1074FA0", VA = "0x1810765A0")]
    public int GetScopeModesCount(int scopeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A1A token=0x6011A1A RVA=0x10765A0");
    }

    [Token(Token = "0x6011A1B")]
    [Address(RVA = "0x1076610", Offset = "0x1075010", VA = "0x181076610")]
    public int[] GetScopeCalibrationDistances(int scopeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A1B token=0x6011A1B RVA=0x1076610");
    }

    [Token(Token = "0x6011A1C")]
    [Address(RVA = "0x10766D0", Offset = "0x10750D0", VA = "0x1810766D0")]
    public SightComponent(Item item, ISightComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A1C token=0x6011A1C RVA=0x10766D0");
    }

    [Token(Token = "0x6011A1E")]
    [Address(RVA = "0x10769A0", Offset = "0x10753A0", VA = "0x1810769A0")]
    private int GetCurrentOpticCalibrationPointIndex(int scopeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A1E token=0x6011A1E RVA=0x10769A0");
    }

    [Token(Token = "0x6011A1F")]
    [Address(RVA = "0x1076A60", Offset = "0x1075460", VA = "0x181076A60")]
    public bool HasOpticCalibrationPoints(int scopeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A1F token=0x6011A1F RVA=0x1076A60");
    }

    [Token(Token = "0x6011A20")]
    [Address(RVA = "0x1076AC0", Offset = "0x10754C0", VA = "0x181076AC0")]
    public void SetScopeCaliabrationPoints(int scopeIndex, Vector3[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A20 token=0x6011A20 RVA=0x1076AC0");
    }

    [Token(Token = "0x6011A21")]
    [Address(RVA = "0x1076AE0", Offset = "0x10754E0", VA = "0x181076AE0")]
    public Vector3 GetCurrentOpticCalibrationPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A21 token=0x6011A21 RVA=0x1076AE0");
    }

    [Token(Token = "0x6011A22")]
    [Address(RVA = "0x1076BE0", Offset = "0x10755E0", VA = "0x181076BE0")]
    public void SetSelectedOpticCalibrationPoint(int scope, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A22 token=0x6011A22 RVA=0x1076BE0");
    }

    [Token(Token = "0x6011A23")]
    [Address(RVA = "0x1076C70", Offset = "0x1075670", VA = "0x181076C70")]
    public int GetCurrentOpticCalibrationDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A23 token=0x6011A23 RVA=0x1076C70");
    }

    [Token(Token = "0x6011A24")]
    [Address(RVA = "0x1076D10", Offset = "0x1075710", VA = "0x181076D10")]
    public float GetCurrentOpticZoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A24 token=0x6011A24 RVA=0x1076D10");
    }

    [Token(Token = "0x6011A25")]
    [Address(RVA = "0x1076DC0", Offset = "0x10757C0", VA = "0x181076DC0")]
    public float GetMinOpticZoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A25 token=0x6011A25 RVA=0x1076DC0");
    }

    [Token(Token = "0x6011A26")]
    [Address(RVA = "0x1076E40", Offset = "0x1075840", VA = "0x181076E40")]
    public float GetMaxOpticZoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A26 token=0x6011A26 RVA=0x1076E40");
    }

    [Token(Token = "0x6011A27")]
    [Address(RVA = "0x1076EC0", Offset = "0x10758C0", VA = "0x181076EC0")]
    public bool HasCurrentZoomGreaterThenOne()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A27 token=0x6011A27 RVA=0x1076EC0");
    }

    [Token(Token = "0x6011A28")]
    [Address(RVA = "0x1076F70", Offset = "0x1075970", VA = "0x181076F70")]
    public bool OpticCalibrationPointUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A28 token=0x6011A28 RVA=0x1076F70");
    }

    [Token(Token = "0x6011A29")]
    [Address(RVA = "0x1077070", Offset = "0x1075A70", VA = "0x181077070")]
    public bool OpticCalibrationPointDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A29 token=0x6011A29 RVA=0x1077070");
    }
}
