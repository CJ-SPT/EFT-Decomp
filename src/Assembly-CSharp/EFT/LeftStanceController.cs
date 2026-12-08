// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BD4")]
public class LeftStanceController
{
    [Token(Token = "0x2001BD5")]
    public enum ELeftStanceBodyActionType
    {
        [Token(Token = "0x400A1FA")]
        None,

        [Token(Token = "0x400A1FB")]
        DisableAnimLeftStance,

        [Token(Token = "0x400A1FC")]
        SetToCacheValue,
    }

    [Token(Token = "0x400A1EF")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool LeftStance__BackingField;

    [Token(Token = "0x400A1F0")]
    [FieldOffset(Offset = "0x18")]
    private Action<bool> _setLeftStanceInPlayerAnimator;

    [Token(Token = "0x400A1F1")]
    [FieldOffset(Offset = "0x20")]
    private Action _setLeftStanceInOneFrameInPlayerAnimator;

    [Token(Token = "0x400A1F2")]
    [FieldOffset(Offset = "0x28")]
    private Func<bool> _canSetAnimatorLeftStanceToCacheValue;

    [Token(Token = "0x400A1F3")]
    [FieldOffset(Offset = "0x30")]
    private ELeftStanceBodyActionType _lastBodyActionTypeRequest;

    [Token(Token = "0x400A1F4")]
    [FieldOffset(Offset = "0x34")]
    private bool _allowBodyChangeAnim;

    [Token(Token = "0x400A1F5")]
    [FieldOffset(Offset = "0x35")]
    private bool _allowBodyChangeAnimOnUnblockFromBodyAction;

    [Token(Token = "0x400A1F6")]
    [FieldOffset(Offset = "0x36")]
    private bool _blockingLeftStanceOperationInProcess;

    [Token(Token = "0x400A1F7")]
    [FieldOffset(Offset = "0x37")]
    private bool _blockChangeToLeftStanceFromBodyAction;

    [Token(Token = "0x400A1F8")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool LastAnimValue__BackingField;

    [Token(Token = "0x17001B4B")]
    public virtual bool LeftStance
    {
        [Token(Token = "0x600B6AC")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B6AC nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LeftStance__BackingField;
        }
        [Token(Token = "0x600B6AD")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040", Slot = "5")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600B6AD nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LeftStance__BackingField = value;
        }
    }

    [Token(Token = "0x17001B4C")]
    public virtual bool LastAnimValue
    {
        [Token(Token = "0x600B6AE")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B6AE nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastAnimValue__BackingField;
        }
        [Token(Token = "0x600B6AF")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80", Slot = "7")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600B6AF nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastAnimValue__BackingField = value;
        }
    }

    [Token(Token = "0x600B6B0")]
    [Address(RVA = "0x8A26E0", Offset = "0x8A10E0", VA = "0x1808A26E0")]
    public LeftStanceController(
        Action<bool> setLeftStanceInPlayerAnimator,
        Action setLeftStanceInOneFrameInPlayerAnimator,
        Func<bool> canSetAnimatorLeftStanceToCacheValue
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B0 token=0x600B6B0 RVA=0x8A26E0");
    }

    [Token(Token = "0x600B6B1")]
    [Address(RVA = "0x8A2800", Offset = "0x8A1200", VA = "0x1808A2800")]
    public void ToggleLeftStance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B1 token=0x600B6B1 RVA=0x8A2800");
    }

    [Token(Token = "0x600B6B2")]
    [Address(RVA = "0x8A28C0", Offset = "0x8A12C0", VA = "0x1808A28C0")]
    public void SetLeftStanceForce(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B2 token=0x600B6B2 RVA=0x8A28C0");
    }

    [Token(Token = "0x600B6B3")]
    [Address(RVA = "0x8A2910", Offset = "0x8A1310", VA = "0x1808A2910")]
    public void DisableLeftStanceAnimFromBodyAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B3 token=0x600B6B3 RVA=0x8A2910");
    }

    [Token(Token = "0x600B6B4")]
    [Address(RVA = "0x8A2980", Offset = "0x8A1380", VA = "0x1808A2980")]
    public void DisableLeftStanceAnimFromHandsAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B4 token=0x600B6B4 RVA=0x8A2980");
    }

    [Token(Token = "0x600B6B5")]
    [Address(RVA = "0x8A29D0", Offset = "0x8A13D0", VA = "0x1808A29D0")]
    public void DisableLeftStanceAnimFromOpenInventory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B5 token=0x600B6B5 RVA=0x8A29D0");
    }

    [Token(Token = "0x600B6B6")]
    [Address(RVA = "0x8A2A20", Offset = "0x8A1420", VA = "0x1808A2A20")]
    public void UnblockChangeAnimationFromBodyAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B6 token=0x600B6B6 RVA=0x8A2A20");
    }

    [Token(Token = "0x600B6B7")]
    [Address(RVA = "0x8A2A30", Offset = "0x8A1430", VA = "0x1808A2A30")]
    public void BlockChangeAnimationFromBodyAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B7 token=0x600B6B7 RVA=0x8A2A30");
    }

    [Token(Token = "0x600B6B8")]
    [Address(RVA = "0x8A2A40", Offset = "0x8A1440", VA = "0x1808A2A40")]
    public void SetAnimatorLeftStanceToCacheFromBodyAction(bool forceInOneFrame = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B8 token=0x600B6B8 RVA=0x8A2A40");
    }

    [Token(Token = "0x600B6B9")]
    [Address(RVA = "0x8A2B40", Offset = "0x8A1540", VA = "0x1808A2B40")]
    public void SetAnimatorLeftStanceToCacheFromCloseInventory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6B9 token=0x600B6B9 RVA=0x8A2B40");
    }

    [Token(Token = "0x600B6BA")]
    [Address(RVA = "0x8A2B50", Offset = "0x8A1550", VA = "0x1808A2B50")]
    public void SetAnimatorLeftStanceToCacheFromHandsAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6BA token=0x600B6BA RVA=0x8A2B50");
    }

    [Token(Token = "0x600B6BB")]
    [Address(RVA = "0x8A2C70", Offset = "0x8A1670", VA = "0x1808A2C70")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6BB token=0x600B6BB RVA=0x8A2C70");
    }
}
