// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200014D")]
public class PlaceForCheck
{
    [Token(Token = "0x40007B8")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 BasePoint;

    [Token(Token = "0x40007B9")]
    [FieldOffset(Offset = "0x20")]
    public BotOwner CheckingPlayer;

    [Token(Token = "0x40007BA")]
    [FieldOffset(Offset = "0x28")]
    public bool Reacheble;

    [Token(Token = "0x40007BB")]
    [FieldOffset(Offset = "0x29")]
    private bool _isCome;

    [Token(Token = "0x40007BC")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<Vector3> points2look;

    [Token(Token = "0x40007BD")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<int> isPointChecked;

    [Token(Token = "0x40007BE")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly CustomNavigationPoint Point__BackingField;

    [Token(Token = "0x40007BF")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private PlaceForCheckType Type__BackingField;

    [Token(Token = "0x40007C0")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private float CreatedTime__BackingField;

    [Token(Token = "0x40007C1")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float DieTime__BackingField;

    [Token(Token = "0x40007C2")]
    [FieldOffset(Offset = "0x54")]
    public int _environmentId;

    [Token(Token = "0x40007C3")]
    [FieldOffset(Offset = "0x58")]
    public int ConnectionGroupId;

    [Token(Token = "0x17000236")]
    public CustomNavigationPoint Point
    {
        [Token(Token = "0x600085D")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600085D nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Point__BackingField;
        }
    }

    [Token(Token = "0x17000237")]
    public PlaceForCheckType Type
    {
        [Token(Token = "0x600085E")]
        [Address(RVA = "0x1B64DE0", Offset = "0x1B637E0", VA = "0x181B64DE0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600085E token=0x600085E RVA=0x1B64DE0"); }
        [Token(Token = "0x600085F")]
        [Address(RVA = "0x1B64DF0", Offset = "0x1B637F0", VA = "0x181B64DF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600085F token=0x600085F RVA=0x1B64DF0"); }
    }

    [Token(Token = "0x17000238")]
    public float CreatedTime
    {
        [Token(Token = "0x6000860")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000860 nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CreatedTime__BackingField;
        }
        [Token(Token = "0x6000861")]
        [Address(RVA = "0xE486E0", Offset = "0xE470E0", VA = "0x180E486E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000861 nativeRVA=0xE486E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CreatedTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000239")]
    public float DieTime
    {
        [Token(Token = "0x6000862")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000862 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DieTime__BackingField;
        }
        [Token(Token = "0x6000863")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000863 nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DieTime__BackingField = value;
        }
    }

    [Token(Token = "0x1700023A")]
    public bool IsDanger
    {
        [Token(Token = "0x6000864")]
        [Address(RVA = "0x1B64E00", Offset = "0x1B63800", VA = "0x181B64E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000864 token=0x6000864 RVA=0x1B64E00"); }
    }

    [Token(Token = "0x1700023B")]
    public Vector3 Position
    {
        [Token(Token = "0x6000865")]
        [Address(RVA = "0x1B64E10", Offset = "0x1B63810", VA = "0x181B64E10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000865 token=0x6000865 RVA=0x1B64E10"); }
    }

    [Token(Token = "0x1700023C")]
    public bool IsCome
    {
        [Token(Token = "0x6000866")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        get
        {
            // Reimplemented token=0x06000866 nativeRVA=0xD45950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isCome;
        }
        [Token(Token = "0x6000867")]
        [Address(RVA = "0x1B64E70", Offset = "0x1B63870", VA = "0x181B64E70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000867 token=0x6000867 RVA=0x1B64E70"); }
    }

    [Token(Token = "0x1700023D")]
    public int EnvironmentId
    {
        [Token(Token = "0x6000868")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        get
        {
            // Reimplemented token=0x06000868 nativeRVA=0xDBE320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._environmentId;
        }
    }

    [Token(Token = "0x6000869")]
    [Address(RVA = "0x1B64E90", Offset = "0x1B63890", VA = "0x181B64E90")]
    public PlaceForCheck(CustomNavigationPoint Point, Vector3 basePoint, PlaceForCheckType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000869 token=0x6000869 RVA=0x1B64E90");
    }

    [Token(Token = "0x600086A")]
    [Address(RVA = "0x1B650F0", Offset = "0x1B63AF0", VA = "0x181B650F0")]
    public PlaceForCheck(Vector3 Point, PlaceForCheckType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600086A token=0x600086A RVA=0x1B650F0");
    }

    [Token(Token = "0x600086B")]
    [Address(RVA = "0x1B65300", Offset = "0x1B63D00", VA = "0x181B65300")]
    private void RefreshEnvironment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600086B token=0x600086B RVA=0x1B65300");
    }

    [Token(Token = "0x600086C")]
    [Address(RVA = "0x1B65460", Offset = "0x1B63E60", VA = "0x181B65460")]
    public bool IsThisPointClose(Vector3 testPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600086C token=0x600086C RVA=0x1B65460");
    }

    [Token(Token = "0x600086D")]
    [Address(RVA = "0x1B655A0", Offset = "0x1B63FA0", VA = "0x181B655A0")]
    public void PointLookComplete(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600086D token=0x600086D RVA=0x1B655A0");
    }

    [Token(Token = "0x600086E")]
    [Address(RVA = "0x1B65640", Offset = "0x1B64040", VA = "0x181B65640")]
    public int GetPointToLook(out Vector3? point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600086E token=0x600086E RVA=0x1B65640");
    }

    [Token(Token = "0x600086F")]
    [Address(RVA = "0x1B657B0", Offset = "0x1B641B0", VA = "0x181B657B0")]
    public bool IsOld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600086F token=0x600086F RVA=0x1B657B0");
    }

    [Token(Token = "0x6000870")]
    [Address(RVA = "0x1B65810", Offset = "0x1B64210", VA = "0x181B65810", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000870 token=0x6000870 RVA=0x1B65810");
    }

    [Token(Token = "0x6000871")]
    [Address(RVA = "0x1B659F0", Offset = "0x1B643F0", VA = "0x181B659F0")]
    private void CreatetimeUpdate(PlaceForCheckType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000871 token=0x6000871 RVA=0x1B659F0");
    }

    [Token(Token = "0x6000872")]
    [Address(RVA = "0x1B65B40", Offset = "0x1B64540", VA = "0x181B65B40")]
    private void CalcPointsToLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000872 token=0x6000872 RVA=0x1B65B40");
    }
}
