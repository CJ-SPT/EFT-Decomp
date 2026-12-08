// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000605")]
public class BotScatteringData : BotData
{
    [Token(Token = "0x4002102")]
    [FieldOffset(Offset = "0x18")]
    private float _curScatering;

    [Token(Token = "0x4002103")]
    [FieldOffset(Offset = "0x1C")]
    private bool _isTracers;

    [Token(Token = "0x4002104")]
    [FieldOffset(Offset = "0x1D")]
    private bool nextFrameNoScattering;

    [Token(Token = "0x4002105")]
    [FieldOffset(Offset = "0x1E")]
    private bool nextFrameSlowSpeed;

    [Token(Token = "0x4002106")]
    [FieldOffset(Offset = "0x1F")]
    private bool upSpeed;

    [Token(Token = "0x4002107")]
    [FieldOffset(Offset = "0x20")]
    private bool _isLegDamage;

    [Token(Token = "0x4002108")]
    [FieldOffset(Offset = "0x21")]
    private bool _moving;

    [Token(Token = "0x4002109")]
    [FieldOffset(Offset = "0x28")]
    private BotSettingsInGameModif _handDamage;

    [Token(Token = "0x400210A")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float YRecoil__BackingField;

    [Token(Token = "0x400210B")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private bool IsMinScattering__BackingField;

    [Token(Token = "0x1700078F")]
    public float YRecoil
    {
        [Token(Token = "0x6002DF4")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002DF4 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.YRecoil__BackingField;
        }
        [Token(Token = "0x6002DF5")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002DF5 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.YRecoil__BackingField = value;
        }
    }

    [Token(Token = "0x17000790")]
    public float CurScatering
    {
        [Token(Token = "0x6002DF6")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06002DF6 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._curScatering;
        }
        [Token(Token = "0x6002DF7")]
        [Address(RVA = "0x1B8BA00", Offset = "0x1B8A400", VA = "0x181B8BA00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DF7 token=0x6002DF7 RVA=0x1B8BA00"); }
    }

    [Token(Token = "0x17000791")]
    public bool IsMinScattering
    {
        [Token(Token = "0x6002DF8")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002DF8 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMinScattering__BackingField;
        }
        [Token(Token = "0x6002DF9")]
        [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002DF9 nativeRVA=0xA1E650.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMinScattering__BackingField = value;
        }
    }

    [Token(Token = "0x6002DFA")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotScatteringData([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DFA token=0x6002DFA RVA=0x700780");
    }

    [Token(Token = "0x6002DFB")]
    [Address(RVA = "0x1B8BB20", Offset = "0x1B8A520", VA = "0x181B8BB20")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DFB token=0x6002DFB RVA=0x1B8BB20");
    }

    [Token(Token = "0x6002DFC")]
    [Address(RVA = "0x1B8BE00", Offset = "0x1B8A800", VA = "0x181B8BE00")]
    public void ShootDone(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DFC token=0x6002DFC RVA=0x1B8BE00");
    }

    [Token(Token = "0x6002DFD")]
    [Address(RVA = "0x1B8BF60", Offset = "0x1B8A960", VA = "0x181B8BF60")]
    public void ManualUpdate(bool hardAim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DFD token=0x6002DFD RVA=0x1B8BF60");
    }

    [Token(Token = "0x6002DFE")]
    [Address(RVA = "0x1B8C300", Offset = "0x1B8AD00", VA = "0x181B8C300")]
    public void GetHit(DamageInfo dmgInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DFE token=0x6002DFE RVA=0x1B8C300");
    }

    [Token(Token = "0x6002DFF")]
    [Address(RVA = "0x1B8C520", Offset = "0x1B8AF20", VA = "0x181B8C520")]
    public void RotateX(float angToRotate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DFF token=0x6002DFF RVA=0x1B8C520");
    }

    [Token(Token = "0x6002E00")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void RotateY(float angToRotate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E00 token=0x6002E00 RVA=0x6C2000");
    }

    [Token(Token = "0x6002E01")]
    [Address(RVA = "0x1B8C5E0", Offset = "0x1B8AFE0", VA = "0x181B8C5E0")]
    public void BotMove(float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E01 token=0x6002E01 RVA=0x1B8C5E0");
    }

    [Token(Token = "0x6002E02")]
    [Address(RVA = "0x1B8C6F0", Offset = "0x1B8B0F0", VA = "0x181B8C6F0")]
    public void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E02 token=0x6002E02 RVA=0x1B8C6F0");
    }

    [Token(Token = "0x6002E03")]
    [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
    public void SetTracers(bool isTracers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E03 token=0x6002E03 RVA=0x804E90");
    }

    [Token(Token = "0x6002E04")]
    [Address(RVA = "0x1B8CAE0", Offset = "0x1B8B4E0", VA = "0x181B8CAE0")]
    public void PoseChange(float f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E04 token=0x6002E04 RVA=0x1B8CAE0");
    }

    [Token(Token = "0x6002E05")]
    [Address(RVA = "0x1B8CB30", Offset = "0x1B8B530", VA = "0x181B8CB30")]
    public void Lay(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E05 token=0x6002E05 RVA=0x1B8CB30");
    }

    [Token(Token = "0x6002E06")]
    [Address(RVA = "0x1B8CB80", Offset = "0x1B8B580", VA = "0x181B8CB80")]
    private void OnNoDamagedParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E06 token=0x6002E06 RVA=0x1B8CB80");
    }

    [Token(Token = "0x6002E07")]
    [Address(RVA = "0x1B8C520", Offset = "0x1B8AF20", VA = "0x181B8C520")]
    private void Rotate(float angToRotate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E07 token=0x6002E07 RVA=0x1B8C520");
    }

    [Token(Token = "0x6002E08")]
    [Address(RVA = "0x1B8CBE0", Offset = "0x1B8B5E0", VA = "0x181B8CBE0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E08 token=0x6002E08 RVA=0x1B8CBE0");
    }
}
