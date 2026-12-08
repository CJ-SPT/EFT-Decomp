// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000950")]
public class PlayerSpiritCharacterController : ICharacterController
{
    [Token(Token = "0x40036E4")]
    [FieldOffset(Offset = "0x10")]
    private readonly CharacterController _characterController;

    [Token(Token = "0x40036E5")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float SpeedLimit__BackingField;

    [Token(Token = "0x40036E6")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool IsSpeedLimitWasEnabledAtTheFrame__BackingField;

    [Token(Token = "0x40036E7")]
    [FieldOffset(Offset = "0x1D")]
    [CompilerGenerated]
    private bool IsMoveIgnored__BackingField;

    [Token(Token = "0x40036E8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<float> m_OnHeightChanged;

    [Token(Token = "0x17000AD2")]
    public bool SupportDepenetration
    {
        [Token(Token = "0x60043AC")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "34")]
        get
        {
            // Reimplemented token=0x060043AC nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000AD3")]
    public float SpeedLimit
    {
        [Token(Token = "0x60043AE")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "36")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060043AE nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpeedLimit__BackingField;
        }
        [Token(Token = "0x60043AF")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "37")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060043AF nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SpeedLimit__BackingField = value;
        }
    }

    [Token(Token = "0x17000AD4")]
    public bool IsSpeedLimitWasEnabledAtTheFrame
    {
        [Token(Token = "0x60043B0")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80", Slot = "38")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060043B0 nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSpeedLimitWasEnabledAtTheFrame__BackingField;
        }
        [Token(Token = "0x60043B1")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90", Slot = "39")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060043B1 nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsSpeedLimitWasEnabledAtTheFrame__BackingField = value;
        }
    }

    [Token(Token = "0x17000AD5")]
    public bool IsMoveIgnored
    {
        [Token(Token = "0x60043B2")]
        [Address(RVA = "0xC1C430", Offset = "0xC1AE30", VA = "0x180C1C430")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060043B2 nativeRVA=0xC1C430.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMoveIgnored__BackingField;
        }
        [Token(Token = "0x60043B3")]
        [Address(RVA = "0xC1C440", Offset = "0xC1AE40", VA = "0x180C1C440")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060043B3 nativeRVA=0xC1C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMoveIgnored__BackingField = value;
        }
    }

    [Token(Token = "0x17000AD6")]
    public bool isEnabled
    {
        [Token(Token = "0x60043B7")]
        [Address(RVA = "0x1D6F600", Offset = "0x1D6E000", VA = "0x181D6F600", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043B7 token=0x60043B7 RVA=0x1D6F600"); }
        [Token(Token = "0x60043B8")]
        [Address(RVA = "0x1D6F6A0", Offset = "0x1D6E0A0", VA = "0x181D6F6A0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043B8 token=0x60043B8 RVA=0x1D6F6A0"); }
    }

    [Token(Token = "0x17000AD7")]
    public Vector3 center
    {
        [Token(Token = "0x60043B9")]
        [Address(RVA = "0x1D6F6C0", Offset = "0x1D6E0C0", VA = "0x181D6F6C0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043B9 token=0x60043B9 RVA=0x1D6F6C0"); }
        [Token(Token = "0x60043BA")]
        [Address(RVA = "0x1D6F790", Offset = "0x1D6E190", VA = "0x181D6F790", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043BA token=0x60043BA RVA=0x1D6F790"); }
    }

    [Token(Token = "0x17000AD8")]
    public CollisionFlags collisionFlags
    {
        [Token(Token = "0x60043BB")]
        [Address(RVA = "0x1D6F840", Offset = "0x1D6E240", VA = "0x181D6F840", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043BB token=0x60043BB RVA=0x1D6F840"); }
    }

    [Token(Token = "0x17000AD9")]
    public bool detectCollisions
    {
        [Token(Token = "0x60043BC")]
        [Address(RVA = "0x1D6F8E0", Offset = "0x1D6E2E0", VA = "0x181D6F8E0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043BC token=0x60043BC RVA=0x1D6F8E0"); }
        [Token(Token = "0x60043BD")]
        [Address(RVA = "0x1D6F980", Offset = "0x1D6E380", VA = "0x181D6F980", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043BD token=0x60043BD RVA=0x1D6F980"); }
    }

    [Token(Token = "0x17000ADA")]
    public float height
    {
        [Token(Token = "0x60043BE")]
        [Address(RVA = "0x1D6F9A0", Offset = "0x1D6E3A0", VA = "0x181D6F9A0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043BE token=0x60043BE RVA=0x1D6F9A0"); }
        [Token(Token = "0x60043BF")]
        [Address(RVA = "0x1D6FA40", Offset = "0x1D6E440", VA = "0x181D6FA40", Slot = "12")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043BF token=0x60043BF RVA=0x1D6FA40"); }
    }

    [Token(Token = "0x17000ADB")]
    public bool isGrounded
    {
        [Token(Token = "0x60043C0")]
        [Address(RVA = "0x1D6FA90", Offset = "0x1D6E490", VA = "0x181D6FA90", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C0 token=0x60043C0 RVA=0x1D6FA90"); }
    }

    [Token(Token = "0x17000ADC")]
    public float skinWidth
    {
        [Token(Token = "0x60043C1")]
        [Address(RVA = "0x1D6FB30", Offset = "0x1D6E530", VA = "0x181D6FB30", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C1 token=0x60043C1 RVA=0x1D6FB30"); }
        [Token(Token = "0x60043C2")]
        [Address(RVA = "0x1D6FBD0", Offset = "0x1D6E5D0", VA = "0x181D6FBD0", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C2 token=0x60043C2 RVA=0x1D6FBD0"); }
    }

    [Token(Token = "0x17000ADD")]
    public float radius
    {
        [Token(Token = "0x60043C3")]
        [Address(RVA = "0x1D6FBF0", Offset = "0x1D6E5F0", VA = "0x181D6FBF0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C3 token=0x60043C3 RVA=0x1D6FBF0"); }
        [Token(Token = "0x60043C4")]
        [Address(RVA = "0x1D6FC90", Offset = "0x1D6E690", VA = "0x181D6FC90", Slot = "17")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C4 token=0x60043C4 RVA=0x1D6FC90"); }
    }

    [Token(Token = "0x17000ADE")]
    public float slopeLimit
    {
        [Token(Token = "0x60043C5")]
        [Address(RVA = "0x1D6FCB0", Offset = "0x1D6E6B0", VA = "0x181D6FCB0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C5 token=0x60043C5 RVA=0x1D6FCB0"); }
        [Token(Token = "0x60043C6")]
        [Address(RVA = "0x1D6FD50", Offset = "0x1D6E750", VA = "0x181D6FD50", Slot = "19")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C6 token=0x60043C6 RVA=0x1D6FD50"); }
    }

    [Token(Token = "0x17000ADF")]
    public float stepOffset
    {
        [Token(Token = "0x60043C7")]
        [Address(RVA = "0x1D6FD70", Offset = "0x1D6E770", VA = "0x181D6FD70", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C7 token=0x60043C7 RVA=0x1D6FD70"); }
        [Token(Token = "0x60043C8")]
        [Address(RVA = "0x1D6FE10", Offset = "0x1D6E810", VA = "0x181D6FE10", Slot = "21")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C8 token=0x60043C8 RVA=0x1D6FE10"); }
    }

    [Token(Token = "0x17000AE0")]
    public Vector3 velocity
    {
        [Token(Token = "0x60043C9")]
        [Address(RVA = "0x1D6FE30", Offset = "0x1D6E830", VA = "0x181D6FE30", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043C9 token=0x60043C9 RVA=0x1D6FE30"); }
    }

    [Token(Token = "0x17000AE1")]
    public Rigidbody attachedRigidbody
    {
        [Token(Token = "0x60043CA")]
        [Address(RVA = "0x1D6FF00", Offset = "0x1D6E900", VA = "0x181D6FF00", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043CA token=0x60043CA RVA=0x1D6FF00"); }
    }

    [Token(Token = "0x17000AE2")]
    public Bounds bounds
    {
        [Token(Token = "0x60043CB")]
        [Address(RVA = "0x1D6FF20", Offset = "0x1D6E920", VA = "0x181D6FF20", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043CB token=0x60043CB RVA=0x1D6FF20"); }
    }

    [Token(Token = "0x17000AE3")]
    public float contactOffset
    {
        [Token(Token = "0x60043CC")]
        [Address(RVA = "0x1D6FD70", Offset = "0x1D6E770", VA = "0x181D6FD70", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043CC token=0x60043CC RVA=0x1D6FD70"); }
        [Token(Token = "0x60043CD")]
        [Address(RVA = "0x1D6FE10", Offset = "0x1D6E810", VA = "0x181D6FE10", Slot = "26")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043CD token=0x60043CD RVA=0x1D6FE10"); }
    }

    [Token(Token = "0x17000AE4")]
    public bool ShouldStickToGround
    {
        [Token(Token = "0x60043D5")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "33")]
        get
        {
            // Reimplemented token=0x060043D5 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x140000C8")]
    public event Action<float> OnHeightChanged
    {
        [Token(Token = "0x60043B4")]
        [Address(RVA = "0x1D73DE0", Offset = "0x1D727E0", VA = "0x181D73DE0", Slot = "40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043B4 token=0x60043B4 RVA=0x1D73DE0"); }
        [Token(Token = "0x60043B5")]
        [Address(RVA = "0x1D73EF0", Offset = "0x1D728F0", VA = "0x181D73EF0", Slot = "41")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043B5 token=0x60043B5 RVA=0x1D73EF0"); }
    }

    [Token(Token = "0x60043AD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
    public void SetSteerDirection(Vector3 steerDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043AD token=0x60043AD RVA=0x6C2000");
    }

    [Token(Token = "0x60043B6")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public PlayerSpiritCharacterController(CharacterController cc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043B6 token=0x60043B6 RVA=0x700780");
    }

    [Token(Token = "0x60043CE")]
    [Address(RVA = "0x1D70000", Offset = "0x1D6EA00", VA = "0x181D70000", Slot = "27")]
    public CollisionFlags Move(Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043CE token=0x60043CE RVA=0x1D70000");
    }

    [Token(Token = "0x60043CF")]
    [Address(RVA = "0x1D700B0", Offset = "0x1D6EAB0", VA = "0x181D700B0", Slot = "28")]
    public bool SimpleMove(Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043CF token=0x60043CF RVA=0x1D700B0");
    }

    [Token(Token = "0x60043D0")]
    [Address(RVA = "0x1D0EE90", Offset = "0x1D0D890", VA = "0x181D0EE90", Slot = "29")]
    public void CopyFields(ICharacterController characterController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043D0 token=0x60043D0 RVA=0x1D0EE90");
    }

    [Token(Token = "0x60043D1")]
    [Address(RVA = "0x1D0EEA0", Offset = "0x1D0D8A0", VA = "0x181D0EEA0", Slot = "30")]
    public void CopyFields(CharacterControllerFootprint footprint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043D1 token=0x60043D1 RVA=0x1D0EEA0");
    }

    [Token(Token = "0x60043D2")]
    [Address(RVA = "0x1D0EEE0", Offset = "0x1D0D8E0", VA = "0x181D0EEE0", Slot = "31")]
    public CharacterControllerFootprint GetFootprint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043D2 token=0x60043D2 RVA=0x1D0EEE0");
    }

    [Token(Token = "0x60043D3")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "32")]
    public Collider GetCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043D3 token=0x60043D3 RVA=0x747140");
    }

    [Token(Token = "0x60043D4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    public void SetEnableVerticalDepenetration(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043D4 token=0x60043D4 RVA=0x6C2000");
    }
}
