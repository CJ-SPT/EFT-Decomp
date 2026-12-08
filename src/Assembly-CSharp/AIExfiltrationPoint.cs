// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000263")]
public class AIExfiltrationPoint : IAICorePointLink
{
    [Token(Token = "0x4000C55")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly AICorePoint CorePointInGame__BackingField;

    [Token(Token = "0x4000C56")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private int _id;

    [Token(Token = "0x4000C57")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private Vector3 _pos;

    [Token(Token = "0x4000C58")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<Vector3> _posAdditional;

    [Token(Token = "0x4000C59")]
    [FieldOffset(Offset = "0x30")]
    private AICorePoint _core;

    [Token(Token = "0x4000C5A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private int _coreId;

    [Token(Token = "0x4000C5B")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private string _name;

    [Token(Token = "0x4000C5C")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private ExfiltrationPoint ExfiltrationPoint__BackingField;

    [Token(Token = "0x170003A1")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x6000DC2")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000DC2 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CorePointInGame__BackingField;
        }
    }

    [Token(Token = "0x170003A2")]
    public Vector3 Position
    {
        [Token(Token = "0x6000DC3")]
        [Address(RVA = "0x1228DE0", Offset = "0x12277E0", VA = "0x181228DE0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC3 token=0x6000DC3 RVA=0x1228DE0"); }
    }

    [Token(Token = "0x170003A3")]
    public int Id
    {
        [Token(Token = "0x6000DC4")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06000DC4 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._id;
        }
    }

    [Token(Token = "0x170003A4")]
    public float ExfiltrationTime
    {
        [Token(Token = "0x6000DC5")]
        [Address(RVA = "0x2158D00", Offset = "0x2157700", VA = "0x182158D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC5 token=0x6000DC5 RVA=0x2158D00"); }
    }

    [Token(Token = "0x170003A5")]
    public string Name
    {
        [Token(Token = "0x6000DC6")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000DC6 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._name;
        }
    }

    [Token(Token = "0x170003A6")]
    public ExfiltrationPoint ExfiltrationPoint
    {
        [Token(Token = "0x6000DC7")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000DC7 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExfiltrationPoint__BackingField;
        }
        [Token(Token = "0x6000DC8")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC8 token=0x6000DC8 RVA=0x718790"); }
    }

    [Token(Token = "0x6000DC9")]
    [Address(RVA = "0x2158D30", Offset = "0x2157730", VA = "0x182158D30")]
    public AIExfiltrationPoint(int id, Vector3 stayPoint, AICorePoint core, ExfiltrationPoint exfiltration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC9 token=0x6000DC9 RVA=0x2158D30");
    }

    [Token(Token = "0x6000DCA")]
    [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
    public void LinkExfiltration(ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCA token=0x6000DCA RVA=0x718790");
    }

    [Token(Token = "0x6000DCB")]
    [Address(RVA = "0x2158F00", Offset = "0x2157900", VA = "0x182158F00")]
    public void AddPositionAdditional(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCB token=0x6000DCB RVA=0x2158F00");
    }

    [Token(Token = "0x6000DCC")]
    [Address(RVA = "0x2158FD0", Offset = "0x21579D0", VA = "0x182158FD0")]
    public Vector3 GetPosition(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCC token=0x6000DCC RVA=0x2158FD0");
    }

    [Token(Token = "0x6000DCD")]
    [Address(RVA = "0x2159120", Offset = "0x2157B20", VA = "0x182159120")]
    public void Restore(AICorePointHolder coresHolder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCD token=0x6000DCD RVA=0x2159120");
    }

    [Token(Token = "0x6000DCE")]
    [Address(RVA = "0x21591A0", Offset = "0x2157BA0", VA = "0x1821591A0")]
    public void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCE token=0x6000DCE RVA=0x21591A0");
    }
}
