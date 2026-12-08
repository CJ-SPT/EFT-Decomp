// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000150")]
public class CustomNavigationPoint : IPositionPoint, IAICorePointLink
{
    [Token(Token = "0x40007D5")]
    public const float MAX_DEFENCE_LEVEL_SIDE = 8f;

    [Token(Token = "0x40007D6")]
    public const int MAX_HIDE_VAL = 100;

    [Token(Token = "0x40007D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public bool CanIShootToEnemy;

    [Token(Token = "0x40007D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11")]
    public bool lastCanShoot;

    [Token(Token = "0x40007D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private float _startBaseWeight;

    [Token(Token = "0x40007DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _coveringWeight;

    [Token(Token = "0x40007DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private float _decreasedWeightCoef;

    [Token(Token = "0x40007DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private float _nextCheckCanShootTime;

    [Token(Token = "0x40007DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private GroupPoint _groupPoint;

    [Token(Token = "0x1700023E")]
    public GroupPoint GroupPoint
    {
        [Token(Token = "0x6000874")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000874 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._groupPoint;
        }
    }

    [Token(Token = "0x1700023F")]
    public PointWithNeighborType StrategyType
    {
        [Token(Token = "0x6000875")]
        [Address(RVA = "0xA97C00", Offset = "0xA96600", VA = "0x180A97C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000875 token=0x6000875 RVA=0xA97C00"); }
    }

    [Token(Token = "0x17000240")]
    public int Id
    {
        [Token(Token = "0x6000876")]
        [Address(RVA = "0x1B66620", Offset = "0x1B65020", VA = "0x181B66620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000876 token=0x6000876 RVA=0x1B66620"); }
    }

    [Token(Token = "0x17000241")]
    public Vector3 AltPosition
    {
        [Token(Token = "0x6000877")]
        [Address(RVA = "0x1B66640", Offset = "0x1B65040", VA = "0x181B66640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000877 token=0x6000877 RVA=0x1B66640"); }
    }

    [Token(Token = "0x17000242")]
    public bool HaveAltPosition
    {
        [Token(Token = "0x6000878")]
        [Address(RVA = "0x1B666B0", Offset = "0x1B650B0", VA = "0x181B666B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000878 token=0x6000878 RVA=0x1B666B0"); }
    }

    [Token(Token = "0x17000243")]
    public Vector3 BasePosition
    {
        [Token(Token = "0x6000879")]
        [Address(RVA = "0x1B66700", Offset = "0x1B65100", VA = "0x181B66700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000879 token=0x6000879 RVA=0x1B66700"); }
    }

    [Token(Token = "0x17000244")]
    public Vector3 ToWallVector
    {
        [Token(Token = "0x600087A")]
        [Address(RVA = "0x1B66730", Offset = "0x1B65130", VA = "0x181B66730")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600087A token=0x600087A RVA=0x1B66730"); }
    }

    [Token(Token = "0x17000245")]
    public Vector3 FirePosition
    {
        [Token(Token = "0x600087B")]
        [Address(RVA = "0x1B66760", Offset = "0x1B65160", VA = "0x181B66760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600087B token=0x600087B RVA=0x1B66760"); }
    }

    [Token(Token = "0x17000246")]
    public BotTiltType TiltType
    {
        [Token(Token = "0x600087C")]
        [Address(RVA = "0x1B66790", Offset = "0x1B65190", VA = "0x181B66790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600087C token=0x600087C RVA=0x1B66790"); }
    }

    [Token(Token = "0x17000247")]
    public CoverLevel CoverLevel
    {
        [Token(Token = "0x600087D")]
        [Address(RVA = "0xE62780", Offset = "0xE61180", VA = "0x180E62780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600087D token=0x600087D RVA=0xE62780"); }
    }

    [Token(Token = "0x17000248")]
    public CoverPointDefenceInfo DefenceInfo
    {
        [Token(Token = "0x600087E")]
        [Address(RVA = "0x19A5650", Offset = "0x19A4050", VA = "0x1819A5650")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600087E token=0x600087E RVA=0x19A5650"); }
    }

    [Token(Token = "0x17000249")]
    public bool BordersLightHave
    {
        [Token(Token = "0x600087F")]
        [Address(RVA = "0x1B667B0", Offset = "0x1B651B0", VA = "0x181B667B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600087F token=0x600087F RVA=0x1B667B0"); }
    }

    [Token(Token = "0x1700024A")]
    public Vector3 LeftBorderLight
    {
        [Token(Token = "0x6000880")]
        [Address(RVA = "0x1B667D0", Offset = "0x1B651D0", VA = "0x181B667D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000880 token=0x6000880 RVA=0x1B667D0"); }
    }

    [Token(Token = "0x1700024B")]
    public Vector3 RightBorderLight
    {
        [Token(Token = "0x6000881")]
        [Address(RVA = "0x1B66800", Offset = "0x1B65200", VA = "0x181B66800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000881 token=0x6000881 RVA=0x1B66800"); }
    }

    [Token(Token = "0x1700024C")]
    public bool AlwaysGood
    {
        [Token(Token = "0x6000882")]
        [Address(RVA = "0x1B66830", Offset = "0x1B65230", VA = "0x181B66830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000882 token=0x6000882 RVA=0x1B66830"); }
    }

    [Token(Token = "0x1700024D")]
    public bool CanLookLeft
    {
        [Token(Token = "0x6000883")]
        [Address(RVA = "0x1B66850", Offset = "0x1B65250", VA = "0x181B66850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000883 token=0x6000883 RVA=0x1B66850"); }
    }

    [Token(Token = "0x1700024E")]
    public bool CanLookRight
    {
        [Token(Token = "0x6000884")]
        [Address(RVA = "0x1B66870", Offset = "0x1B65270", VA = "0x181B66870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000884 token=0x6000884 RVA=0x1B66870"); }
    }

    [Token(Token = "0x1700024F")]
    public int HideLevel
    {
        [Token(Token = "0x6000885")]
        [Address(RVA = "0x1B66890", Offset = "0x1B65290", VA = "0x181B66890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000885 token=0x6000885 RVA=0x1B66890"); }
    }

    [Token(Token = "0x17000250")]
    public int PlaceId
    {
        [Token(Token = "0x6000886")]
        [Address(RVA = "0x1B668B0", Offset = "0x1B652B0", VA = "0x181B668B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000886 token=0x6000886 RVA=0x1B668B0"); }
    }

    [Token(Token = "0x17000251")]
    public int IdPoint
    {
        [Token(Token = "0x6000887")]
        [Address(RVA = "0x1B66620", Offset = "0x1B65020", VA = "0x181B66620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000887 token=0x6000887 RVA=0x1B66620"); }
    }

    [Token(Token = "0x17000252")]
    public Vector3 Position
    {
        [Token(Token = "0x6000888")]
        [Address(RVA = "0x1B66700", Offset = "0x1B65100", VA = "0x181B66700", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000888 token=0x6000888 RVA=0x1B66700"); }
    }

    [Token(Token = "0x17000253")]
    public EnvironmentType EnvironmentType
    {
        [Token(Token = "0x6000889")]
        [Address(RVA = "0x1B668D0", Offset = "0x1B652D0", VA = "0x181B668D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000889 token=0x6000889 RVA=0x1B668D0"); }
    }

    [Token(Token = "0x17000254")]
    public bool IsGoodInsideBuilding
    {
        [Token(Token = "0x600088A")]
        [Address(RVA = "0x1B668F0", Offset = "0x1B652F0", VA = "0x181B668F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600088A token=0x600088A RVA=0x1B668F0"); }
    }

    [Token(Token = "0x17000255")]
    public float CoveringWeight
    {
        [Token(Token = "0x600088B")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x0600088B nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coveringWeight;
        }
        [Token(Token = "0x600088C")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        private set
        {
            // Reimplemented token=0x0600088C nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._coveringWeight = value;
        }
    }

    [Token(Token = "0x17000256")]
    public bool IsSpotted
    {
        [Token(Token = "0x600088D")]
        [Address(RVA = "0x1B66910", Offset = "0x1B65310", VA = "0x181B66910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600088D token=0x600088D RVA=0x1B66910"); }
    }

    [Token(Token = "0x17000257")]
    public float BaseWeight
    {
        [Token(Token = "0x600088E")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x0600088E nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._startBaseWeight;
        }
        [Token(Token = "0x600088F")]
        [Address(RVA = "0x1B66930", Offset = "0x1B65330", VA = "0x181B66930")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600088F token=0x600088F RVA=0x1B66930"); }
    }

    [Token(Token = "0x17000258")]
    public ECoverPointSpecial Special
    {
        [Token(Token = "0x6000890")]
        [Address(RVA = "0x1295AF0", Offset = "0x12944F0", VA = "0x181295AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000890 token=0x6000890 RVA=0x1295AF0"); }
    }

    [Token(Token = "0x17000259")]
    public int EnvironmentId
    {
        [Token(Token = "0x6000891")]
        [Address(RVA = "0x1B66950", Offset = "0x1B65350", VA = "0x181B66950")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000891 token=0x6000891 RVA=0x1B66950"); }
    }

    [Token(Token = "0x1700025A")]
    public CoverType CoverType
    {
        [Token(Token = "0x6000892")]
        [Address(RVA = "0x1B66970", Offset = "0x1B65370", VA = "0x181B66970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000892 token=0x6000892 RVA=0x1B66970"); }
    }

    [Token(Token = "0x1700025B")]
    public int ParentGroupPointId
    {
        [Token(Token = "0x6000893")]
        [Address(RVA = "0x1B66620", Offset = "0x1B65020", VA = "0x181B66620")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000893 token=0x6000893 RVA=0x1B66620"); }
    }

    [Token(Token = "0x1700025C")]
    public int Owner
    {
        [Token(Token = "0x6000894")]
        [Address(RVA = "0x1B66990", Offset = "0x1B65390", VA = "0x181B66990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000894 token=0x6000894 RVA=0x1B66990"); }
    }

    [Token(Token = "0x1700025D")]
    public AICorePoint CorePointInGame
    {
        [Token(Token = "0x6000895")]
        [Address(RVA = "0x1B669C0", Offset = "0x1B653C0", VA = "0x181B669C0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000895 token=0x6000895 RVA=0x1B669C0"); }
    }

    [Token(Token = "0x6000896")]
    [Address(RVA = "0x1B669E0", Offset = "0x1B653E0", VA = "0x181B669E0")]
    public CustomNavigationPoint(GroupPoint groupPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000896 token=0x6000896 RVA=0x1B669E0");
    }

    [Token(Token = "0x6000897")]
    [Address(RVA = "0x1B66A40", Offset = "0x1B65440", VA = "0x181B66A40")]
    public void SetWeight(float v, bool withBaseWeight = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000897 token=0x6000897 RVA=0x1B66A40");
    }

    [Token(Token = "0x6000898")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000898 token=0x6000898 RVA=0x6C2000");
    }

    [Token(Token = "0x6000899")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetLong()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000899 token=0x6000899 RVA=0x6C2000");
    }

    [Token(Token = "0x600089A")]
    [Address(RVA = "0x1B66A60", Offset = "0x1B65460", VA = "0x181B66A60")]
    public void Block()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600089A token=0x600089A RVA=0x1B66A60");
    }

    [Token(Token = "0x600089B")]
    [Address(RVA = "0x1B66A90", Offset = "0x1B65490", VA = "0x181B66A90")]
    public void Unblock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600089B token=0x600089B RVA=0x1B66A90");
    }

    [Token(Token = "0x600089C")]
    [Address(RVA = "0x1B66AC0", Offset = "0x1B654C0", VA = "0x181B66AC0")]
    public void Spotted(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600089C token=0x600089C RVA=0x1B66AC0");
    }

    [Token(Token = "0x600089D")]
    [Address(RVA = "0x1B66BA0", Offset = "0x1B655A0", VA = "0x181B66BA0")]
    public bool IsDangerPositionFarEnough(IEnumerable<Vector3> positionsIMustCare, float minSDistToEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600089D token=0x600089D RVA=0x1B66BA0");
    }

    [Token(Token = "0x600089E")]
    [Address(RVA = "0x1B66BE0", Offset = "0x1B655E0", VA = "0x181B66BE0")]
    public bool CanIHide(IEnumerable<Vector3> positionsIMustCare, float minSDistToEnemy, bool useRaycast, bool useAng = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600089E token=0x600089E RVA=0x1B66BE0");
    }

    [Token(Token = "0x600089F")]
    [Address(RVA = "0x1B66C50", Offset = "0x1B65650", VA = "0x181B66C50")]
    public bool CanIHideFromPos(float minSDistToEnemy, bool useRaycast, bool useAng, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600089F token=0x600089F RVA=0x1B66C50");
    }

    [Token(Token = "0x60008A0")]
    [Address(RVA = "0x1B66CE0", Offset = "0x1B656E0", VA = "0x181B66CE0")]
    public bool CanShootToTargetCast(BotOwner shooter, float deltaLastTimeVision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A0 token=0x60008A0 RVA=0x1B66CE0");
    }

    [Token(Token = "0x60008A1")]
    [Address(RVA = "0x1B66EB0", Offset = "0x1B658B0", VA = "0x181B66EB0")]
    public void SetDecreasedWeight(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A1 token=0x60008A1 RVA=0x1B66EB0");
    }

    [Token(Token = "0x60008A2")]
    [Address(RVA = "0x1B66F50", Offset = "0x1B65950", VA = "0x181B66F50")]
    public void OnDrawGizmosAsAmbush([Optional] Vector3? cameraPos, float sDist = 0f, bool drawSides = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A2 token=0x60008A2 RVA=0x1B66F50");
    }

    [Token(Token = "0x60008A3")]
    [Address(RVA = "0x1B67D40", Offset = "0x1B66740", VA = "0x181B67D40")]
    public void OnDrawGizmosFullAsCover([Optional] Vector3? cameraPos, float sDist = 0f, bool drawSides = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A3 token=0x60008A3 RVA=0x1B67D40");
    }

    [Token(Token = "0x60008A4")]
    [Address(RVA = "0x1B69660", Offset = "0x1B68060", VA = "0x181B69660")]
    public bool IsFreeById(int ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A4 token=0x60008A4 RVA=0x1B69660");
    }

    [Token(Token = "0x60008A5")]
    [Address(RVA = "0x1B696A0", Offset = "0x1B680A0", VA = "0x181B696A0")]
    public void SetOwner(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A5 token=0x60008A5 RVA=0x1B696A0");
    }

    [Token(Token = "0x60008A6")]
    [Address(RVA = "0x1B696E0", Offset = "0x1B680E0", VA = "0x181B696E0")]
    public void SetFree()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A6 token=0x60008A6 RVA=0x1B696E0");
    }

    [Token(Token = "0x60008A7")]
    [Address(RVA = "0x1B69710", Offset = "0x1B68110", VA = "0x181B69710")]
    public bool IsGoodForGrenade(GrenadeDangerPoint grenadeDangerPoint, BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A7 token=0x60008A7 RVA=0x1B69710");
    }

    [Token(Token = "0x60008A8")]
    [Address(RVA = "0x1B69CD0", Offset = "0x1B686D0", VA = "0x181B69CD0")]
    private void DrawHideLvl()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A8 token=0x60008A8 RVA=0x1B69CD0");
    }

    [Token(Token = "0x60008A9")]
    [Address(RVA = "0x1B69E40", Offset = "0x1B68840", VA = "0x181B69E40")]
    private void DrawInsideRoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008A9 token=0x60008A9 RVA=0x1B69E40");
    }
}
