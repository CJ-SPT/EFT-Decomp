// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000AA0")]
public class CoverSearchDebug : MonoBehaviour
{
    [Token(Token = "0x400401E")]
    [FieldOffset(Offset = "0x0")]
    public static CoverSearchDebug Instance;

    [Token(Token = "0x400401F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<CoverSearchDebugIteration> _coverSearchIterations;

    [Token(Token = "0x4004020")]
    [FieldOffset(Offset = "0x28")]
    private DebugCoverPointsLoggerCollector _collector;

    [Token(Token = "0x17000BC5")]
    public List<CoverSearchDebugIteration> CoverSearchIterations
    {
        [Token(Token = "0x6004AFE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06004AFE nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coverSearchIterations;
        }
    }

    [Token(Token = "0x6004AFF")]
    [Address(RVA = "0x1E0C390", Offset = "0x1E0AD90", VA = "0x181E0C390")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AFF token=0x6004AFF RVA=0x1E0C390");
    }

    [Token(Token = "0x6004B00")]
    [Address(RVA = "0x1E0C430", Offset = "0x1E0AE30", VA = "0x181E0C430")]
    public void SetCoverPointsDataCollector(DebugCoverPointsLoggerCollector collector, Vector3 centerPoint, float radius, float deltaRadius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B00 token=0x6004B00 RVA=0x1E0C430");
    }

    [Token(Token = "0x6004B01")]
    [Address(RVA = "0x1E0C650", Offset = "0x1E0B050", VA = "0x181E0C650")]
    public void ProcessAddNearGroups(
        HashSet<CustomNavigationPoint> nearGroups,
        int level,
        Vector3 centerPos,
        float sqrRadius,
        string searchLabel
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B01 token=0x6004B01 RVA=0x1E0C650");
    }

    [Token(Token = "0x6004B02")]
    [Address(RVA = "0x1E0CA60", Offset = "0x1E0B460", VA = "0x181E0CA60")]
    public void SetResultCover(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B02 token=0x6004B02 RVA=0x1E0CA60");
    }

    [Token(Token = "0x6004B03")]
    [Address(RVA = "0x1E0CB40", Offset = "0x1E0B540", VA = "0x181E0CB40")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B03 token=0x6004B03 RVA=0x1E0CB40");
    }

    [Token(Token = "0x6004B04")]
    [Address(RVA = "0x1E0CCA0", Offset = "0x1E0B6A0", VA = "0x181E0CCA0")]
    public CoverSearchDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B04 token=0x6004B04 RVA=0x1E0CCA0");
    }
}
