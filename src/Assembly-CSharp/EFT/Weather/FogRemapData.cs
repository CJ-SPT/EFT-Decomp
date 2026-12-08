// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Token(Token = "0x2002751")]
[CreateAssetMenu]
public class FogRemapData : ScriptableObject
{
    [Token(Token = "0x400DBF2")]
    [FieldOffset(Offset = "0x18")]
    [HideInInspector]
    [SerializeField]
    private int _hourCount;

    [Token(Token = "0x400DBF3")]
    [FieldOffset(Offset = "0x1C")]
    [HideInInspector]
    [SerializeField]
    private int _originalFogValueCount;

    [Token(Token = "0x400DBF4")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    [SerializeField]
    private List<FogRemapRecord> _fogRemapRecords;

    [Token(Token = "0x400DBF5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action m_OnChange;

    [Token(Token = "0x400DBF6")]
    [FieldOffset(Offset = "0x30")]
    private List<(int, int)> _lastUsedForInterpolateRecords;

    [Token(Token = "0x17002397")]
    public int HourCount
    {
        [Token(Token = "0x600F5A3")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x0600F5A3 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hourCount;
        }
    }

    [Token(Token = "0x17002398")]
    public int OriginalFogValueCount
    {
        [Token(Token = "0x600F5A4")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x0600F5A4 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._originalFogValueCount;
        }
    }

    [Token(Token = "0x17002399")]
    public List<(int, int)> LastUsedForInterpolateRecords
    {
        [Token(Token = "0x600F5A7")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600F5A7 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastUsedForInterpolateRecords;
        }
    }

    [Token(Token = "0x140002E0")]
    public event Action OnChange
    {
        [Token(Token = "0x600F5A5")]
        [Address(RVA = "0xE19C50", Offset = "0xE18650", VA = "0x180E19C50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5A5 token=0x600F5A5 RVA=0xE19C50"); }
        [Token(Token = "0x600F5A6")]
        [Address(RVA = "0xE19D40", Offset = "0xE18740", VA = "0x180E19D40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5A6 token=0x600F5A6 RVA=0xE19D40"); }
    }

    [Token(Token = "0x600F5A8")]
    [Address(RVA = "0xE19E30", Offset = "0xE18830", VA = "0x180E19E30")]
    public float GetHour(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5A8 token=0x600F5A8 RVA=0xE19E30");
    }

    [Token(Token = "0x600F5A9")]
    [Address(RVA = "0xE19EB0", Offset = "0xE188B0", VA = "0x180E19EB0")]
    public void SetHour(int index, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5A9 token=0x600F5A9 RVA=0xE19EB0");
    }

    [Token(Token = "0x600F5AA")]
    [Address(RVA = "0xE1A010", Offset = "0xE18A10", VA = "0x180E1A010")]
    private void FindLeftRightLists(
        float hour,
        out List<FogRemapRecord> left,
        out List<FogRemapRecord> right,
        out int leftHourIdx,
        out int rightHourIdx
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5AA token=0x600F5AA RVA=0xE1A010");
    }

    [Token(Token = "0x600F5AB")]
    [Address(RVA = "0xE1A210", Offset = "0xE18C10", VA = "0x180E1A210")]
    private static bool FindLowHighRecords(
        float fog,
        List<FogRemapRecord> list,
        out FogRemapRecord low,
        out FogRemapRecord hi,
        out int lowFogIdx,
        out int hiFogIdx
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5AB token=0x600F5AB RVA=0xE1A210");
    }

    [Token(Token = "0x600F5AC")]
    [Address(RVA = "0xE1A430", Offset = "0xE18E30", VA = "0x180E1A430")]
    private static float InterpolateFourFloats(
        float fog,
        float hour,
        float lowFog,
        float highFog,
        float leftHour,
        float rightHour,
        float leftLow,
        float leftHigh,
        float rightLow,
        float rightHigh
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5AC token=0x600F5AC RVA=0xE1A430");
    }

    [Token(Token = "0x600F5AD")]
    [Address(RVA = "0xE1A4B0", Offset = "0xE18EB0", VA = "0x180E1A4B0")]
    private FogRemapRecord InterpolateFogParameters(
        float fog,
        float hour,
        FogRemapRecord leftLow,
        FogRemapRecord leftHigh,
        FogRemapRecord rightLow,
        FogRemapRecord rightHigh
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5AD token=0x600F5AD RVA=0xE1A4B0");
    }

    [Token(Token = "0x600F5AE")]
    [Address(RVA = "0xE1AB40", Offset = "0xE19540", VA = "0x180E1AB40")]
    public float RemapFogValue(float fog, float hour, out FogRemapRecord interpolatedParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5AE token=0x600F5AE RVA=0xE1AB40");
    }

    [Token(Token = "0x600F5AF")]
    [Address(RVA = "0xE1B400", Offset = "0xE19E00", VA = "0x180E1B400")]
    public int AddHour(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5AF token=0x600F5AF RVA=0xE1B400");
    }

    [Token(Token = "0x600F5B0")]
    [Address(RVA = "0xE1BBA0", Offset = "0xE1A5A0", VA = "0x180E1BBA0")]
    public void RemoveHourAt(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B0 token=0x600F5B0 RVA=0xE1BBA0");
    }

    [Token(Token = "0x600F5B1")]
    [Address(RVA = "0xE1BC90", Offset = "0xE1A690", VA = "0x180E1BC90")]
    public int AddOriginalFogValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B1 token=0x600F5B1 RVA=0xE1BC90");
    }

    [Token(Token = "0x600F5B2")]
    [Address(RVA = "0xE1C530", Offset = "0xE1AF30", VA = "0x180E1C530")]
    public void RemoveOriginalFogValueAt(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B2 token=0x600F5B2 RVA=0xE1C530");
    }

    [Token(Token = "0x600F5B3")]
    [Address(RVA = "0xE1C610", Offset = "0xE1B010", VA = "0x180E1C610")]
    public float GetOriginalFogValue(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B3 token=0x600F5B3 RVA=0xE1C610");
    }

    [Token(Token = "0x600F5B4")]
    [Address(RVA = "0xE1C690", Offset = "0xE1B090", VA = "0x180E1C690")]
    public void SetOriginalFogValue(int index, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B4 token=0x600F5B4 RVA=0xE1C690");
    }

    [Token(Token = "0x600F5B5")]
    [Address(RVA = "0xE1C7F0", Offset = "0xE1B1F0", VA = "0x180E1C7F0")]
    public FogRemapRecord GetRecord(int hourIndex, int originalForValueIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B5 token=0x600F5B5 RVA=0xE1C7F0");
    }

    [Token(Token = "0x600F5B6")]
    [Address(RVA = "0xE1C8B0", Offset = "0xE1B2B0", VA = "0x180E1C8B0")]
    public void SetRecord(int hourIndex, int originalForValueIndex, FogRemapRecord record)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B6 token=0x600F5B6 RVA=0xE1C8B0");
    }

    [Token(Token = "0x600F5B7")]
    [Address(RVA = "0xE1C980", Offset = "0xE1B380", VA = "0x180E1C980")]
    public FogRemapData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5B7 token=0x600F5B7 RVA=0xE1C980");
    }
}
