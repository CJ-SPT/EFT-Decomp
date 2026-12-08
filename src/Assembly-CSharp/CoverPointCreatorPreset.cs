// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
[Token(Token = "0x200012C")]
public class CoverPointCreatorPreset
{
    [Token(Token = "0x4000707")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private string _name;

    [Token(Token = "0x4000708")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private DirectionCalculationType _directionCalculation;

    [Token(Token = "0x4000709")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private float _angleToRemovePointOnEdge;

    [Token(Token = "0x400070A")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _distanceBetweenCoversOnEdge;

    [Token(Token = "0x400070B")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float _smallEdgeSize;

    [Token(Token = "0x400070C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _clusterLargeDist;

    [Token(Token = "0x400070D")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _clusterAmbushDist;

    [Token(Token = "0x400070E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _clusterLargeAngle;

    [Token(Token = "0x400070F")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _clusterNearDist;

    [Token(Token = "0x4000710")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _clusterFirePosDist;

    [Token(Token = "0x4000711")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _fireStepDist;

    [Token(Token = "0x4000712")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool _bothFireposIsBadCover;

    [Token(Token = "0x4000713")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _distanceRaycastMultiplier;

    [Token(Token = "0x4000714")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _distanceFireposMultiplier;

    [Token(Token = "0x4000715")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _ambushMinSegment;

    [Token(Token = "0x4000716")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _legWallCheck;

    [Token(Token = "0x4000717")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _legsCheckMinDist;

    [Token(Token = "0x4000718")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private bool _highQualityBorder;

    [Token(Token = "0x4000719")]
    [FieldOffset(Offset = "0x59")]
    [FormerlySerializedAs("_checkLineCast")]
    [SerializeField]
    private bool _ignoreRayCast;

    [Token(Token = "0x400071A")]
    [FieldOffset(Offset = "0x5A")]
    [SerializeField]
    private bool _withCheckPointStay;

    [Token(Token = "0x400071B")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private float _checkOnNavMeshDist;

    [Token(Token = "0x400071C")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _sphereCastRadius;

    [Token(Token = "0x400071D")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private bool _removeCoversNearDoorAfterCalc;

    [Token(Token = "0x400071E")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float _stepFromEndOfWall;

    [Token(Token = "0x17000204")]
    public string Name
    {
        [Token(Token = "0x60007A7")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060007A7 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._name;
        }
    }

    [Token(Token = "0x17000205")]
    public DirectionCalculationType DirectionCalculation
    {
        [Token(Token = "0x60007A8")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x060007A8 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._directionCalculation;
        }
    }

    [Token(Token = "0x17000206")]
    public float STEP_FROM_END_OF_WALL
    {
        [Token(Token = "0x60007A9")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x060007A9 nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stepFromEndOfWall;
        }
    }

    [Token(Token = "0x17000207")]
    public float ANGLE_TO_REMOVE_POINT_ON_EDGE
    {
        [Token(Token = "0x60007AA")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        get
        {
            // Reimplemented token=0x060007AA nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._angleToRemovePointOnEdge;
        }
    }

    [Token(Token = "0x17000208")]
    public float DISTANCE_BETWEEN_COVERS_ON_EDGE
    {
        [Token(Token = "0x60007AB")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x060007AB nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._distanceBetweenCoversOnEdge;
        }
    }

    [Token(Token = "0x17000209")]
    public float SMALL_EDGE_SIZE
    {
        [Token(Token = "0x60007AC")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x060007AC nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smallEdgeSize;
        }
    }

    [Token(Token = "0x1700020A")]
    public float CLUSTER_LARGE_DIST
    {
        [Token(Token = "0x60007AD")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x060007AD nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clusterLargeDist;
        }
    }

    [Token(Token = "0x1700020B")]
    public float CLUSTER_AMBUSH_DIST
    {
        [Token(Token = "0x60007AE")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x060007AE nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clusterAmbushDist;
        }
    }

    [Token(Token = "0x1700020C")]
    public float CLUSTER_LARGE_ANGLE
    {
        [Token(Token = "0x60007AF")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060007AF nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clusterLargeAngle;
        }
    }

    [Token(Token = "0x1700020D")]
    public float CLUSTER_NEAR_DIST
    {
        [Token(Token = "0x60007B0")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x060007B0 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clusterNearDist;
        }
    }

    [Token(Token = "0x1700020E")]
    public float CLUSTER_FIREPOS_DIST
    {
        [Token(Token = "0x60007B1")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060007B1 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clusterFirePosDist;
        }
    }

    [Token(Token = "0x1700020F")]
    public float FIRE_STEP_DIST
    {
        [Token(Token = "0x60007B2")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x060007B2 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fireStepDist;
        }
    }

    [Token(Token = "0x17000210")]
    public bool BOTH_FIREPOS_IS_BAD_COVER
    {
        [Token(Token = "0x60007B3")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x060007B3 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bothFireposIsBadCover;
        }
    }

    [Token(Token = "0x17000211")]
    public float DISTANCE_RAYCAST_MULTIPLIER
    {
        [Token(Token = "0x60007B4")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x060007B4 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._distanceRaycastMultiplier;
        }
    }

    [Token(Token = "0x17000212")]
    public float DISTANCE_FIREPOS_MULTIPLIER
    {
        [Token(Token = "0x60007B5")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x060007B5 nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._distanceFireposMultiplier;
        }
    }

    [Token(Token = "0x17000213")]
    public float AmbushMinSegment
    {
        [Token(Token = "0x60007B6")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x060007B6 nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ambushMinSegment;
        }
    }

    [Token(Token = "0x17000214")]
    public float LEG_WALL_CHECK
    {
        [Token(Token = "0x60007B7")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x060007B7 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._legWallCheck;
        }
    }

    [Token(Token = "0x17000215")]
    public float LegsCheckMinDist
    {
        [Token(Token = "0x60007B8")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get
        {
            // Reimplemented token=0x060007B8 nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._legsCheckMinDist;
        }
    }

    [Token(Token = "0x17000216")]
    public bool HighQualityBorder
    {
        [Token(Token = "0x60007B9")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        get
        {
            // Reimplemented token=0x060007B9 nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._highQualityBorder;
        }
    }

    [Token(Token = "0x17000217")]
    public bool IgnoreLineCast
    {
        [Token(Token = "0x60007BA")]
        [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
        get
        {
            // Reimplemented token=0x060007BA nativeRVA=0xBFC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ignoreRayCast;
        }
    }

    [Token(Token = "0x17000218")]
    public bool WithCheckPointStay
    {
        [Token(Token = "0x60007BB")]
        [Address(RVA = "0x1B586A0", Offset = "0x1B570A0", VA = "0x181B586A0")]
        get
        {
            // Reimplemented token=0x060007BB nativeRVA=0x1B586A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._withCheckPointStay;
        }
    }

    [Token(Token = "0x17000219")]
    public float CheckOnNavMeshDist
    {
        [Token(Token = "0x60007BC")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x060007BC nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._checkOnNavMeshDist;
        }
    }

    [Token(Token = "0x1700021A")]
    public float SphereCastRadius
    {
        [Token(Token = "0x60007BD")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x060007BD nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sphereCastRadius;
        }
    }

    [Token(Token = "0x1700021B")]
    public bool RemoveCoversNearDoorAfterCalc
    {
        [Token(Token = "0x60007BE")]
        [Address(RVA = "0xD004F0", Offset = "0xCFEEF0", VA = "0x180D004F0")]
        get
        {
            // Reimplemented token=0x060007BE nativeRVA=0xD004F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._removeCoversNearDoorAfterCalc;
        }
    }

    [Token(Token = "0x60007A6")]
    [Address(RVA = "0x1B585D0", Offset = "0x1B56FD0", VA = "0x181B585D0")]
    public static CoverPointCreatorPreset LoadDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A6 token=0x60007A6 RVA=0x1B585D0");
    }

    [Token(Token = "0x60007BF")]
    [Address(RVA = "0x1B586B0", Offset = "0x1B570B0", VA = "0x181B586B0")]
    public CoverPointCreatorPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007BF token=0x60007BF RVA=0x1B586B0");
    }
}
