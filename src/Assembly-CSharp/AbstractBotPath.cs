// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200052D")]
public abstract class AbstractBotPath
{
    [Token(Token = "0x4001C89")]
    [FieldOffset(Offset = "0x10")]
    protected int _cornerIndex;

    [Token(Token = "0x4001C8A")]
    [FieldOffset(Offset = "0x18")]
    protected readonly Vector3[] _path;

    [Token(Token = "0x4001C8B")]
    [FieldOffset(Offset = "0x20")]
    private readonly Vector3 _startPoint;

    [Token(Token = "0x4001C8C")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float ReachDist__BackingField;

    [Token(Token = "0x4001C8D")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float LastPathCornerChange__BackingField;

    [Token(Token = "0x4001C8E")]
    [FieldOffset(Offset = "0x38")]
    public Action<int, Vector3[]> onPathCornerChanged;

    [Token(Token = "0x1700062A")]
    public Vector3[] Corners
    {
        [Token(Token = "0x60026A2")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060026A2 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._path;
        }
    }

    [Token(Token = "0x1700062B")]
    public float ReachDist
    {
        [Token(Token = "0x60026A3")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060026A3 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReachDist__BackingField;
        }
        [Token(Token = "0x60026A4")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060026A4 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReachDist__BackingField = value;
        }
    }

    [Token(Token = "0x1700062C")]
    public float LastPathCornerChange
    {
        [Token(Token = "0x60026A5")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060026A5 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastPathCornerChange__BackingField;
        }
        [Token(Token = "0x60026A6")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060026A6 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastPathCornerChange__BackingField = value;
        }
    }

    [Token(Token = "0x1700062D")]
    public abstract IPathTargetPoint TargetPoint
    {
        [Token(Token = "0x60026A7")]
        get;
    }

    [Token(Token = "0x1700062E")]
    public int Length
    {
        [Token(Token = "0x60026A8")]
        [Address(RVA = "0xA98AD0", Offset = "0xA974D0", VA = "0x180A98AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026A8 token=0x60026A8 RVA=0xA98AD0"); }
    }

    [Token(Token = "0x1700062F")]
    public int CurIndex
    {
        [Token(Token = "0x60026A9")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x060026A9 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cornerIndex;
        }
    }

    [Token(Token = "0x17000630")]
    public string DebugInfo
    {
        [Token(Token = "0x60026AA")]
        [Address(RVA = "0x1AD94A0", Offset = "0x1AD7EA0", VA = "0x181AD94A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026AA token=0x60026AA RVA=0x1AD94A0"); }
    }

    [Token(Token = "0x60026AB")]
    [Address(RVA = "0x1AD94E0", Offset = "0x1AD7EE0", VA = "0x181AD94E0")]
    protected AbstractBotPath(Vector3[] path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026AB token=0x60026AB RVA=0x1AD94E0");
    }

    [Token(Token = "0x60026AC")]
    [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
    public void SetReachDist(float reachDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026AC token=0x60026AC RVA=0x8E9210");
    }

    [Token(Token = "0x60026AD")]
    [Address(RVA = "0x1AD9570", Offset = "0x1AD7F70", VA = "0x181AD9570")]
    public Vector3 GetReturnPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026AD token=0x60026AD RVA=0x1AD9570");
    }

    [Token(Token = "0x60026AE")]
    [Address(RVA = "0x1AD9620", Offset = "0x1AD8020", VA = "0x181AD9620")]
    public Vector3 GetPoint(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026AE token=0x60026AE RVA=0x1AD9620");
    }

    [Token(Token = "0x60026AF")]
    public abstract void DrawSelectedGizmosWay(float upCoef, Color color);

    [Token(Token = "0x60026B0")]
    public abstract void DrawDebugWay(float upCoef);

    [Token(Token = "0x60026B1")]
    [Address(RVA = "0x1AD9670", Offset = "0x1AD8070", VA = "0x181AD9670")]
    public Vector3 CurrentCorner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026B1 token=0x60026B1 RVA=0x1AD9670");
    }

    [Token(Token = "0x60026B2")]
    [Address(RVA = "0x1AD96C0", Offset = "0x1AD80C0", VA = "0x181AD96C0")]
    public Vector3 LastCorner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026B2 token=0x60026B2 RVA=0x1AD96C0");
    }

    [Token(Token = "0x60026B3")]
    [Address(RVA = "0x1AD9710", Offset = "0x1AD8110", VA = "0x181AD9710")]
    public bool IsLast()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026B3 token=0x60026B3 RVA=0x1AD9710");
    }

    [Token(Token = "0x60026B4")]
    public abstract void Complete();

    [Token(Token = "0x60026B5")]
    [Address(RVA = "0x1AD9740", Offset = "0x1AD8140", VA = "0x181AD9740")]
    public void IncCornerIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026B5 token=0x60026B5 RVA=0x1AD9740");
    }

    [Token(Token = "0x60026B6")]
    [Address(RVA = "0x1AD9790", Offset = "0x1AD8190", VA = "0x181AD9790")]
    public void CurPathChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026B6 token=0x60026B6 RVA=0x1AD9790");
    }

    [Token(Token = "0x60026B7")]
    [Address(RVA = "0x1AD9800", Offset = "0x1AD8200", VA = "0x181AD9800")]
    public void CheckIsFinished(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026B7 token=0x60026B7 RVA=0x1AD9800");
    }

    [Token(Token = "0x60026B8")]
    public abstract bool IsSame(Vector3 target, Vector3 ownerPosition);

    [Token(Token = "0x60026B9")]
    public abstract bool IsSame(IAICorePointLink target, Vector3 ownerPosition);

    [Token(Token = "0x60026BA")]
    [Address(RVA = "0x1AD9940", Offset = "0x1AD8340", VA = "0x181AD9940")]
    public bool IsPointOnWay(Vector3 p, float distToBeClose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026BA token=0x60026BA RVA=0x1AD9940");
    }

    [Token(Token = "0x60026BB")]
    [Address(RVA = "0x1AD99F0", Offset = "0x1AD83F0", VA = "0x181AD99F0")]
    public List<Vector3> GetCornersFromIndex(int startIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026BB token=0x60026BB RVA=0x1AD99F0");
    }

    [Token(Token = "0x60026BC")]
    [Address(RVA = "0x1AD9B50", Offset = "0x1AD8550", VA = "0x181AD9B50")]
    public float CalculatePathLength(Vector3 curPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060026BC token=0x60026BC RVA=0x1AD9B50");
    }
}
