// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028A7")]
public class ObstacleCalculatorModel : IObstacleCalculatorModel, IObstacleCalculatorModelDebug
{
    [Token(Token = "0x400E29C")]
    private const float SPRINT_VAULT_Z_TRANSFORMATION = 2.6f;

    [Token(Token = "0x400E29D")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _gridRoot;

    [Token(Token = "0x400E29E")]
    [FieldOffset(Offset = "0x18")]
    private readonly Func<bool> _isSprintEnabled;

    [Token(Token = "0x400E29F")]
    [FieldOffset(Offset = "0x20")]
    private float _lengthThreshold;

    [Token(Token = "0x400E2A0")]
    [FieldOffset(Offset = "0x24")]
    private float _slopedAreaThreshold;

    [Token(Token = "0x400E2A1")]
    [FieldOffset(Offset = "0x28")]
    private float _rectangleAreaTreshold;

    [Token(Token = "0x400E2A2")]
    [FieldOffset(Offset = "0x2C")]
    private float _maxHeightOffset;

    [Token(Token = "0x400E2A3")]
    [FieldOffset(Offset = "0x30")]
    private float _mainObstacleLength;

    [Token(Token = "0x400E2A4")]
    [FieldOffset(Offset = "0x34")]
    private float _mainObstacleHeight;

    [Token(Token = "0x400E2A5")]
    [FieldOffset(Offset = "0x38")]
    private float _distanceToMainObstacle;

    [Token(Token = "0x400E2A6")]
    [FieldOffset(Offset = "0x3C")]
    private float _behindObstacleRatio;

    [Token(Token = "0x400E2A7")]
    [FieldOffset(Offset = "0x40")]
    private float? _minRoofHeight;

    [Token(Token = "0x400E2A8")]
    [FieldOffset(Offset = "0x48")]
    private bool _isTerrain;

    [Token(Token = "0x400E2A9")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Collider TargetCollider__BackingField;

    [Token(Token = "0x17002650")]
    public float SlopedAreaThreshold
    {
        [Token(Token = "0x600FF69")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "14")]
        get
        {
            // Reimplemented token=0x0600FF69 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._slopedAreaThreshold;
        }
        [Token(Token = "0x600FF6A")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380", Slot = "15")]
        set
        {
            // Reimplemented token=0x0600FF6A nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._slopedAreaThreshold = value;
        }
    }

    [Token(Token = "0x17002651")]
    public float RectangleAreaThreshold
    {
        [Token(Token = "0x600FF6B")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "16")]
        get
        {
            // Reimplemented token=0x0600FF6B nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rectangleAreaTreshold;
        }
        [Token(Token = "0x600FF6C")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60", Slot = "17")]
        set
        {
            // Reimplemented token=0x0600FF6C nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._rectangleAreaTreshold = value;
        }
    }

    [Token(Token = "0x17002652")]
    public float MaxHeightOffset
    {
        [Token(Token = "0x600FF6D")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "12")]
        get
        {
            // Reimplemented token=0x0600FF6D nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxHeightOffset;
        }
        [Token(Token = "0x600FF6E")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210", Slot = "13")]
        set
        {
            // Reimplemented token=0x0600FF6E nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._maxHeightOffset = value;
        }
    }

    [Token(Token = "0x17002653")]
    public Collider TargetCollider
    {
        [Token(Token = "0x600FF6F")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FF6F nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetCollider__BackingField;
        }
        [Token(Token = "0x600FF70")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF70 token=0x600FF70 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17002654")]
    public float MainObstacleLength
    {
        [Token(Token = "0x600FF71")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600FF71 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._mainObstacleLength;
        }
    }

    [Token(Token = "0x17002655")]
    public float MainObstacleHeight
    {
        [Token(Token = "0x600FF72")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600FF72 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._mainObstacleHeight;
        }
    }

    [Token(Token = "0x17002656")]
    public float DistanceToMainObstacle
    {
        [Token(Token = "0x600FF73")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600FF73 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._distanceToMainObstacle;
        }
    }

    [Token(Token = "0x17002657")]
    public float BehindObstacleRatio
    {
        [Token(Token = "0x600FF74")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "8")]
        get
        {
            // Reimplemented token=0x0600FF74 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._behindObstacleRatio;
        }
    }

    [Token(Token = "0x17002658")]
    public bool IsTerrain
    {
        [Token(Token = "0x600FF75")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0", Slot = "10")]
        get
        {
            // Reimplemented token=0x0600FF75 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isTerrain;
        }
    }

    [Token(Token = "0x17002659")]
    public float? MinRoofHeight
    {
        [Token(Token = "0x600FF76")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF76 token=0x600FF76 RVA=0x7397A0"); }
    }

    [Token(Token = "0x600FF77")]
    [Address(RVA = "0xEBBC70", Offset = "0xEBA670", VA = "0x180EBBC70")]
    public ObstacleCalculatorModel(Transform gridRoot, Func<bool> isSprintEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF77 token=0x600FF77 RVA=0xEBBC70");
    }

    [Token(Token = "0x600FF78")]
    [Address(RVA = "0xEBBD40", Offset = "0xEBA740", VA = "0x180EBBD40", Slot = "11")]
    public void CalculateSurface(GridSurfaceCalculatorDataTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF78 token=0x600FF78 RVA=0xEBBD40");
    }

    [Token(Token = "0x600FF79")]
    [Address(RVA = "0xEBBD70", Offset = "0xEBA770", VA = "0x180EBBD70")]
    private void CalculateMainObstacle(ref GridSurfaceCalculatorDataTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF79 token=0x600FF79 RVA=0xEBBD70");
    }

    [Token(Token = "0x600FF7A")]
    [Address(RVA = "0xEBC430", Offset = "0xEBAE30", VA = "0x180EBC430")]
    private void CalculateOverObstacleRatio(Vector3 lastPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF7A token=0x600FF7A RVA=0xEBC430");
    }

    [Token(Token = "0x600FF7B")]
    [Address(RVA = "0xEB8F90", Offset = "0xEB7990", VA = "0x180EB8F90")]
    private float CalculateLength(ref Vector3 p1, ref Vector3 p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF7B token=0x600FF7B RVA=0xEB8F90");
    }

    [Token(Token = "0x600FF7C")]
    [Address(RVA = "0xEBC7F0", Offset = "0xEBB1F0", VA = "0x180EBC7F0")]
    private float CalculateHeight(ref Vector3 p1, ref Vector3 p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF7C token=0x600FF7C RVA=0xEBC7F0");
    }

    [Token(Token = "0x600FF7D")]
    [Address(RVA = "0xEB90C0", Offset = "0xEB7AC0", VA = "0x180EB90C0")]
    private float CalculateDistance(ref Vector3 p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF7D token=0x600FF7D RVA=0xEB90C0");
    }

    [Token(Token = "0x600FF7E")]
    [Address(RVA = "0xEBC810", Offset = "0xEBB210", VA = "0x180EBC810")]
    private void CalculateMinOverObstacleHeight(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF7E token=0x600FF7E RVA=0xEBC810");
    }

    [Token(Token = "0x600FF7F")]
    [Address(RVA = "0xEBCA40", Offset = "0xEBB440", VA = "0x180EBCA40")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF7F token=0x600FF7F RVA=0xEBCA40");
    }
}
