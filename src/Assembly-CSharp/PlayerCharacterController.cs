// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000943")]
public class PlayerCharacterController : ICharacterController
{
    [Token(Token = "0x400369F")]
    [FieldOffset(Offset = "0x10")]
    private readonly CharacterController _characterController;

    [Token(Token = "0x40036A0")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float SpeedLimit__BackingField;

    [Token(Token = "0x40036A1")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool IsSpeedLimitWasEnabledAtTheFrame__BackingField;

    [Token(Token = "0x40036A2")]
    [FieldOffset(Offset = "0x1D")]
    [CompilerGenerated]
    private bool IsMoveIgnored__BackingField;

    [Token(Token = "0x40036A3")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<float> m_OnHeightChanged;

    [Token(Token = "0x17000A88")]
    public bool SupportDepenetration
    {
        [Token(Token = "0x60042F5")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "34")]
        get
        {
            // Reimplemented token=0x060042F5 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000A89")]
    public float SpeedLimit
    {
        [Token(Token = "0x60042F7")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "36")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060042F7 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpeedLimit__BackingField;
        }
        [Token(Token = "0x60042F8")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "37")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060042F8 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SpeedLimit__BackingField = value;
        }
    }

    [Token(Token = "0x17000A8A")]
    public bool IsSpeedLimitWasEnabledAtTheFrame
    {
        [Token(Token = "0x60042F9")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80", Slot = "38")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060042F9 nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsSpeedLimitWasEnabledAtTheFrame__BackingField;
        }
        [Token(Token = "0x60042FA")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90", Slot = "39")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060042FA nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsSpeedLimitWasEnabledAtTheFrame__BackingField = value;
        }
    }

    [Token(Token = "0x17000A8B")]
    public bool IsMoveIgnored
    {
        [Token(Token = "0x60042FB")]
        [Address(RVA = "0xC1C430", Offset = "0xC1AE30", VA = "0x180C1C430")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060042FB nativeRVA=0xC1C430.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMoveIgnored__BackingField;
        }
        [Token(Token = "0x60042FC")]
        [Address(RVA = "0xC1C440", Offset = "0xC1AE40", VA = "0x180C1C440")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060042FC nativeRVA=0xC1C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMoveIgnored__BackingField = value;
        }
    }

    [Token(Token = "0x17000A8C")]
    public bool isEnabled
    {
        [Token(Token = "0x6004300")]
        [Address(RVA = "0x1D6F600", Offset = "0x1D6E000", VA = "0x181D6F600", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004300 token=0x6004300 RVA=0x1D6F600"); }
        [Token(Token = "0x6004301")]
        [Address(RVA = "0x1D6F6A0", Offset = "0x1D6E0A0", VA = "0x181D6F6A0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004301 token=0x6004301 RVA=0x1D6F6A0"); }
    }

    [Token(Token = "0x17000A8D")]
    public Vector3 center
    {
        [Token(Token = "0x6004302")]
        [Address(RVA = "0x1D6F6C0", Offset = "0x1D6E0C0", VA = "0x181D6F6C0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004302 token=0x6004302 RVA=0x1D6F6C0"); }
        [Token(Token = "0x6004303")]
        [Address(RVA = "0x1D6F790", Offset = "0x1D6E190", VA = "0x181D6F790", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004303 token=0x6004303 RVA=0x1D6F790"); }
    }

    [Token(Token = "0x17000A8E")]
    public CollisionFlags collisionFlags
    {
        [Token(Token = "0x6004304")]
        [Address(RVA = "0x1D6F840", Offset = "0x1D6E240", VA = "0x181D6F840", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004304 token=0x6004304 RVA=0x1D6F840"); }
    }

    [Token(Token = "0x17000A8F")]
    public bool detectCollisions
    {
        [Token(Token = "0x6004305")]
        [Address(RVA = "0x1D6F8E0", Offset = "0x1D6E2E0", VA = "0x181D6F8E0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004305 token=0x6004305 RVA=0x1D6F8E0"); }
        [Token(Token = "0x6004306")]
        [Address(RVA = "0x1D6F980", Offset = "0x1D6E380", VA = "0x181D6F980", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004306 token=0x6004306 RVA=0x1D6F980"); }
    }

    [Token(Token = "0x17000A90")]
    public float height
    {
        [Token(Token = "0x6004307")]
        [Address(RVA = "0x1D6F9A0", Offset = "0x1D6E3A0", VA = "0x181D6F9A0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004307 token=0x6004307 RVA=0x1D6F9A0"); }
        [Token(Token = "0x6004308")]
        [Address(RVA = "0x1D6FA40", Offset = "0x1D6E440", VA = "0x181D6FA40", Slot = "12")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004308 token=0x6004308 RVA=0x1D6FA40"); }
    }

    [Token(Token = "0x17000A91")]
    public bool isGrounded
    {
        [Token(Token = "0x6004309")]
        [Address(RVA = "0x1D6FA90", Offset = "0x1D6E490", VA = "0x181D6FA90", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004309 token=0x6004309 RVA=0x1D6FA90"); }
    }

    [Token(Token = "0x17000A92")]
    public float skinWidth
    {
        [Token(Token = "0x600430A")]
        [Address(RVA = "0x1D6FB30", Offset = "0x1D6E530", VA = "0x181D6FB30", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600430A token=0x600430A RVA=0x1D6FB30"); }
        [Token(Token = "0x600430B")]
        [Address(RVA = "0x1D6FBD0", Offset = "0x1D6E5D0", VA = "0x181D6FBD0", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600430B token=0x600430B RVA=0x1D6FBD0"); }
    }

    [Token(Token = "0x17000A93")]
    public float radius
    {
        [Token(Token = "0x600430C")]
        [Address(RVA = "0x1D6FBF0", Offset = "0x1D6E5F0", VA = "0x181D6FBF0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600430C token=0x600430C RVA=0x1D6FBF0"); }
        [Token(Token = "0x600430D")]
        [Address(RVA = "0x1D6FC90", Offset = "0x1D6E690", VA = "0x181D6FC90", Slot = "17")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600430D token=0x600430D RVA=0x1D6FC90"); }
    }

    [Token(Token = "0x17000A94")]
    public float slopeLimit
    {
        [Token(Token = "0x600430E")]
        [Address(RVA = "0x1D6FCB0", Offset = "0x1D6E6B0", VA = "0x181D6FCB0", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600430E token=0x600430E RVA=0x1D6FCB0"); }
        [Token(Token = "0x600430F")]
        [Address(RVA = "0x1D6FD50", Offset = "0x1D6E750", VA = "0x181D6FD50", Slot = "19")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600430F token=0x600430F RVA=0x1D6FD50"); }
    }

    [Token(Token = "0x17000A95")]
    public float stepOffset
    {
        [Token(Token = "0x6004310")]
        [Address(RVA = "0x1D6FD70", Offset = "0x1D6E770", VA = "0x181D6FD70", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004310 token=0x6004310 RVA=0x1D6FD70"); }
        [Token(Token = "0x6004311")]
        [Address(RVA = "0x1D6FE10", Offset = "0x1D6E810", VA = "0x181D6FE10", Slot = "21")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004311 token=0x6004311 RVA=0x1D6FE10"); }
    }

    [Token(Token = "0x17000A96")]
    public Vector3 velocity
    {
        [Token(Token = "0x6004312")]
        [Address(RVA = "0x1D6FE30", Offset = "0x1D6E830", VA = "0x181D6FE30", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004312 token=0x6004312 RVA=0x1D6FE30"); }
    }

    [Token(Token = "0x17000A97")]
    public Rigidbody attachedRigidbody
    {
        [Token(Token = "0x6004313")]
        [Address(RVA = "0x1D6FF00", Offset = "0x1D6E900", VA = "0x181D6FF00", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004313 token=0x6004313 RVA=0x1D6FF00"); }
    }

    [Token(Token = "0x17000A98")]
    public Bounds bounds
    {
        [Token(Token = "0x6004314")]
        [Address(RVA = "0x1D6FF20", Offset = "0x1D6E920", VA = "0x181D6FF20", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004314 token=0x6004314 RVA=0x1D6FF20"); }
    }

    [Token(Token = "0x17000A99")]
    public float contactOffset
    {
        [Token(Token = "0x6004315")]
        [Address(RVA = "0x1D6FD70", Offset = "0x1D6E770", VA = "0x181D6FD70", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004315 token=0x6004315 RVA=0x1D6FD70"); }
        [Token(Token = "0x6004316")]
        [Address(RVA = "0x1D6FE10", Offset = "0x1D6E810", VA = "0x181D6FE10", Slot = "26")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004316 token=0x6004316 RVA=0x1D6FE10"); }
    }

    [Token(Token = "0x17000A9A")]
    public bool ShouldStickToGround
    {
        [Token(Token = "0x600431E")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "33")]
        get
        {
            // Reimplemented token=0x0600431E nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x140000C5")]
    public event Action<float> OnHeightChanged
    {
        [Token(Token = "0x60042FD")]
        [Address(RVA = "0x1D6F3E0", Offset = "0x1D6DDE0", VA = "0x181D6F3E0", Slot = "40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042FD token=0x60042FD RVA=0x1D6F3E0"); }
        [Token(Token = "0x60042FE")]
        [Address(RVA = "0x1D6F4F0", Offset = "0x1D6DEF0", VA = "0x181D6F4F0", Slot = "41")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042FE token=0x60042FE RVA=0x1D6F4F0"); }
    }

    [Token(Token = "0x60042F6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "35")]
    public void SetSteerDirection(Vector3 steerDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042F6 token=0x60042F6 RVA=0x6C2000");
    }

    [Token(Token = "0x60042FF")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public PlayerCharacterController(CharacterController cc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042FF token=0x60042FF RVA=0x700780");
    }

    [Token(Token = "0x6004317")]
    [Address(RVA = "0x1D70000", Offset = "0x1D6EA00", VA = "0x181D70000", Slot = "27")]
    public CollisionFlags Move(Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004317 token=0x6004317 RVA=0x1D70000");
    }

    [Token(Token = "0x6004318")]
    [Address(RVA = "0x1D700B0", Offset = "0x1D6EAB0", VA = "0x181D700B0", Slot = "28")]
    public bool SimpleMove(Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004318 token=0x6004318 RVA=0x1D700B0");
    }

    [Token(Token = "0x6004319")]
    [Address(RVA = "0x1D0EE90", Offset = "0x1D0D890", VA = "0x181D0EE90", Slot = "29")]
    public void CopyFields(ICharacterController characterController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004319 token=0x6004319 RVA=0x1D0EE90");
    }

    [Token(Token = "0x600431A")]
    [Address(RVA = "0x1D0EEA0", Offset = "0x1D0D8A0", VA = "0x181D0EEA0", Slot = "30")]
    public void CopyFields(CharacterControllerFootprint footprint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600431A token=0x600431A RVA=0x1D0EEA0");
    }

    [Token(Token = "0x600431B")]
    [Address(RVA = "0x1D0EEE0", Offset = "0x1D0D8E0", VA = "0x181D0EEE0", Slot = "31")]
    public CharacterControllerFootprint GetFootprint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600431B token=0x600431B RVA=0x1D0EEE0");
    }

    [Token(Token = "0x600431C")]
    [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "32")]
    public Collider GetCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600431C token=0x600431C RVA=0x747140");
    }

    [Token(Token = "0x600431D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    public void SetEnableVerticalDepenetration(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600431D token=0x600431D RVA=0x6C2000");
    }
}
