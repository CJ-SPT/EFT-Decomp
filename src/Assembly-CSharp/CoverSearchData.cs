// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000140")]
public class CoverSearchData
{
    [Token(Token = "0x400075F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public readonly ICoverSearchBot Bot;

    [Token(Token = "0x4000760")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public float MinDistSqr;

    [Token(Token = "0x4000761")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    public float MaxDistSqr;

    [Token(Token = "0x4000762")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public float MinSDistToCarePos;

    [Token(Token = "0x4000763")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    public CoverSearchType SearchType;

    [Token(Token = "0x4000764")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public ShootToPoint Shoot2Point;

    [Token(Token = "0x4000765")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public HashSet<Vector3> CarePositions;

    [Token(Token = "0x4000766")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public Vector3 CenterPos;

    [Token(Token = "0x4000767")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public ECheckSHootHide CheckShootHide;

    [Token(Token = "0x4000768")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public Vector3? PointToBeClose;

    [Token(Token = "0x4000769")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public bool UseLineCastToCover;

    [Token(Token = "0x400076A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
    public bool UseAngCastToCover;

    [Token(Token = "0x400076B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    public CoverShootType shootType;

    [Token(Token = "0x400076C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public PointsArrayType ArrayType;

    [Token(Token = "0x400076D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    public bool UseSelfFindPoint;

    [Token(Token = "0x400076E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public EditorsCoverPointDebugData EditorsCoverPointDebugData;

    [Token(Token = "0x400076F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public DebugCoverPointsLoggerCollector DebugCoverPointsDataCollector;

    [Token(Token = "0x4000770")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CanBeNull]
    public int? PlaceInfo;

    [Token(Token = "0x4000771")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CanBeNull]
    public int? EnvironmentId;

    [Token(Token = "0x4000772")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public ECoverPointSpecial Special;

    [Token(Token = "0x4000773")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    public Vector3? CloseFriendCover;

    [Token(Token = "0x4000774")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [Obsolete]
    public CoverSearchDefenceData coverSearchDefenceData;

    [Token(Token = "0x4000775")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public string searchLabel;

    [Token(Token = "0x4000776")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private bool _extraPlacementsDropped;

    [Token(Token = "0x4000777")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    [CompilerGenerated]
    private int PointsCheckedTotal__BackingField;

    [Token(Token = "0x4000778")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private int PointsCheckedRay__BackingField;

    [Token(Token = "0x4000779")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private int MaxIterations__BackingField;

    [Token(Token = "0x400077A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private int _stepToDropExtraPlacements;

    [Token(Token = "0x1700022E")]
    public int PointsCheckedTotal
    {
        [Token(Token = "0x6000807")]
        [Address(RVA = "0x729950", Offset = "0x728350", VA = "0x180729950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000807 nativeRVA=0x729950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointsCheckedTotal__BackingField;
        }
        [Token(Token = "0x6000808")]
        [Address(RVA = "0x729960", Offset = "0x728360", VA = "0x180729960")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000808 nativeRVA=0x729960.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PointsCheckedTotal__BackingField = value;
        }
    }

    [Token(Token = "0x1700022F")]
    public int PointsCheckedRay
    {
        [Token(Token = "0x6000809")]
        [Address(RVA = "0x729970", Offset = "0x728370", VA = "0x180729970")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000809 nativeRVA=0x729970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointsCheckedRay__BackingField;
        }
        [Token(Token = "0x600080A")]
        [Address(RVA = "0x729980", Offset = "0x728380", VA = "0x180729980")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600080A nativeRVA=0x729980.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PointsCheckedRay__BackingField = value;
        }
    }

    [Token(Token = "0x17000230")]
    public int MaxIterations
    {
        [Token(Token = "0x600080B")]
        [Address(RVA = "0x729990", Offset = "0x728390", VA = "0x180729990")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600080B nativeRVA=0x729990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxIterations__BackingField;
        }
        [Token(Token = "0x600080C")]
        [Address(RVA = "0x7299A0", Offset = "0x7283A0", VA = "0x1807299A0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600080C nativeRVA=0x7299A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxIterations__BackingField = value;
        }
    }

    [Token(Token = "0x600080D")]
    [Address(RVA = "0x1B5C7E0", Offset = "0x1B5B1E0", VA = "0x181B5C7E0")]
    public CoverSearchData(
        Vector3 centerPos,
        ICoverSearchBot bot,
        CoverShootType shootType,
        float maxDistSqr,
        float minDistSqr,
        CoverSearchType searchType,
        ShootToPoint shoot2point,
        Vector3? closeFriendCover,
        Vector3? pointToBeClose,
        ECheckSHootHide shootHide,
        CoverSearchDefenceData coverSearchDefenceData,
        [Optional] [DefaultParameterValue(0)] PointsArrayType arrayType,
        [Optional] [DefaultParameterValue(true)] bool useSelfFindPoint,
        [Optional] int? placeInfo,
        [Optional] int? maxIterations,
        string label = "Default"
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600080D token=0x600080D RVA=0x1B5C7E0");
    }

    [Token(Token = "0x600080E")]
    [Address(RVA = "0x1B5CBB0", Offset = "0x1B5B5B0", VA = "0x181B5CBB0")]
    private CoverSearchData(
        Vector3 centerPos,
        ICoverSearchBot bot,
        CoverShootType shootType,
        float maxDistSqr,
        float minDistSqr,
        CoverSearchType searchType,
        ShootToPoint shoot2point,
        Vector3? closeFriendCover,
        Vector3? pointToBeClose,
        HashSet<Vector3> carePositions,
        ECheckSHootHide CheckShootHide,
        bool useLineCastToCover,
        CoverSearchDefenceData coverSearchDefenceData,
        float minSDistToCarePos,
        int? placeInfo,
        EditorsCoverPointDebugData editorsCoverPointDebugData,
        int maxIterations,
        string label
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600080E token=0x600080E RVA=0x1B5CBB0");
    }

    [Token(Token = "0x600080F")]
    [Address(RVA = "0x1B5CE90", Offset = "0x1B5B890", VA = "0x181B5CE90")]
    public void RefreshCollectionInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600080F token=0x600080F RVA=0x1B5CE90");
    }

    [Token(Token = "0x6000810")]
    [Address(RVA = "0x7299C0", Offset = "0x7283C0", VA = "0x1807299C0")]
    public void SetStepToDropsExtraPlacements(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000810 token=0x6000810 RVA=0x7299C0");
    }

    [Token(Token = "0x6000811")]
    [Address(RVA = "0x1B5D010", Offset = "0x1B5BA10", VA = "0x181B5D010")]
    public void IncreasePointCheckCounter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000811 token=0x6000811 RVA=0x1B5D010");
    }

    [Token(Token = "0x6000812")]
    [Address(RVA = "0x1B5D020", Offset = "0x1B5BA20", VA = "0x181B5D020")]
    public void AddPointCheckRay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000812 token=0x6000812 RVA=0x1B5D020");
    }

    [Token(Token = "0x6000813")]
    [Address(RVA = "0x1B5D030", Offset = "0x1B5BA30", VA = "0x181B5D030")]
    public float CalcPowerPoint(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000813 token=0x6000813 RVA=0x1B5D030");
    }

    [Token(Token = "0x6000814")]
    [Address(RVA = "0x1B5D080", Offset = "0x1B5BA80", VA = "0x181B5D080")]
    public float PowerDistToCenter(IPositionPoint point, Vector3 p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000814 token=0x6000814 RVA=0x1B5D080");
    }

    [Token(Token = "0x6000815")]
    [Address(RVA = "0x1B5D170", Offset = "0x1B5BB70", VA = "0x181B5D170")]
    public float PowerDistToBot(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000815 token=0x6000815 RVA=0x1B5D170");
    }

    [Token(Token = "0x6000816")]
    [Address(RVA = "0x1B5D200", Offset = "0x1B5BC00", VA = "0x181B5D200")]
    public float PowerDistToBotAndToTarget(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000816 token=0x6000816 RVA=0x1B5D200");
    }

    [Token(Token = "0x6000817")]
    [Address(RVA = "0x1B5D340", Offset = "0x1B5BD40", VA = "0x181B5D340")]
    public float PowerDistToPoint(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000817 token=0x6000817 RVA=0x1B5D340");
    }

    [Token(Token = "0x6000818")]
    [Address(RVA = "0x1B5D570", Offset = "0x1B5BF70", VA = "0x181B5D570", Slot = "4")]
    public virtual float CalcPowerOnlyDistToBot(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000818 token=0x6000818 RVA=0x1B5D570");
    }

    [Token(Token = "0x6000819")]
    [Address(RVA = "0x1B5D5B0", Offset = "0x1B5BFB0", VA = "0x181B5D5B0")]
    public float GetPower(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000819 token=0x6000819 RVA=0x1B5D5B0");
    }

    [Token(Token = "0x600081A")]
    [Address(RVA = "0x1B5D830", Offset = "0x1B5C230", VA = "0x181B5D830")]
    protected float CalcDist(GroupPoint point, float preferedDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600081A token=0x600081A RVA=0x1B5D830");
    }

    [Token(Token = "0x600081B")]
    [Address(RVA = "0x1B5D950", Offset = "0x1B5C350", VA = "0x181B5D950")]
    public void TryDropExtraPlacements(int currentPointChecksCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600081B token=0x600081B RVA=0x1B5D950");
    }

    [Token(Token = "0x600081C")]
    [Address(RVA = "0x1B5D990", Offset = "0x1B5C390", VA = "0x181B5D990")]
    protected float DistToBot(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600081C token=0x600081C RVA=0x1B5D990");
    }

    [Token(Token = "0x600081D")]
    [Address(RVA = "0x1B5D990", Offset = "0x1B5C390", VA = "0x181B5D990")]
    private float DistToPoint(IPositionPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600081D token=0x600081D RVA=0x1B5D990");
    }

    [Token(Token = "0x600081E")]
    [Address(RVA = "0x1B5DAF0", Offset = "0x1B5C4F0", VA = "0x181B5DAF0")]
    private float ClosestFriendCoef(IPositionPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600081E token=0x600081E RVA=0x1B5DAF0");
    }

    [Token(Token = "0x600081F")]
    [Address(RVA = "0x1B5DC70", Offset = "0x1B5C670", VA = "0x181B5DC70")]
    private float CalcCoef(float distToPos, float defenceLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600081F token=0x600081F RVA=0x1B5DC70");
    }

    [Token(Token = "0x6000820")]
    [Address(RVA = "0x1B5DDB0", Offset = "0x1B5C7B0", VA = "0x181B5DDB0")]
    private float CalcCoefSimple(float distToPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000820 token=0x6000820 RVA=0x1B5DDB0");
    }

    [Token(Token = "0x6000821")]
    [Address(RVA = "0x1B5DDC0", Offset = "0x1B5C7C0", VA = "0x181B5DDC0")]
    private float CalcCoef(float distToPoint, float deltaShoot, float preferedDist, float coefLevel, float closeFriendCover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000821 token=0x6000821 RVA=0x1B5DDC0");
    }
}
