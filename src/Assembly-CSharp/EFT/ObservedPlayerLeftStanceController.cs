// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BE4")]
public class ObservedPlayerLeftStanceController : LeftStanceController
{
    [Serializable]
    [Token(Token = "0x2001BE5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A337")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A338")]
        [FieldOffset(Offset = "0x8")]
        public static Action<bool> _003C_003E9__0_0;

        [Token(Token = "0x400A339")]
        [FieldOffset(Offset = "0x10")]
        public static Action _003C_003E9__0_1;

        [Token(Token = "0x600B921")]
        [Address(RVA = "0x8AB1F0", Offset = "0x8A9BF0", VA = "0x1808AB1F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B921 token=0x600B921 RVA=0x8AB1F0");
        }

        [Token(Token = "0x600B922")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B922 token=0x600B922 RVA=0x6C2000");
        }

        [Token(Token = "0x600B923")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ector_003Eb__0_0(bool x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B923 token=0x600B923 RVA=0x6C2000");
        }

        [Token(Token = "0x600B924")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ector_003Eb__0_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B924 token=0x600B924 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400A332")]
    [FieldOffset(Offset = "0x40")]
    private bool _leftStance;

    [Token(Token = "0x400A333")]
    [FieldOffset(Offset = "0x41")]
    private bool _lastAnimValue;

    [Token(Token = "0x400A334")]
    [FieldOffset(Offset = "0x48")]
    private Action<bool> _setLeftStanceFromPacket;

    [Token(Token = "0x400A335")]
    [FieldOffset(Offset = "0x50")]
    private bool _blockLeftStance;

    [Token(Token = "0x400A336")]
    [FieldOffset(Offset = "0x51")]
    private bool _wantedLeftStanceFromPacket;

    [Token(Token = "0x17001BE4")]
    public override bool LeftStance
    {
        [Token(Token = "0x600B91A")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600B91A nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._leftStance;
        }
        [Token(Token = "0x600B91B")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840", Slot = "5")]
        protected set
        {
            // Reimplemented token=0x0600B91B nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._leftStance = value;
        }
    }

    [Token(Token = "0x17001BE5")]
    public override bool LastAnimValue
    {
        [Token(Token = "0x600B91C")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600B91C nativeRVA=0x8AB140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastAnimValue;
        }
        [Token(Token = "0x600B91D")]
        [Address(RVA = "0x8AB150", Offset = "0x8A9B50", VA = "0x1808AB150", Slot = "7")]
        protected set
        {
            // Reimplemented token=0x0600B91D nativeRVA=0x8AB150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._lastAnimValue = value;
        }
    }

    [Token(Token = "0x17001BE6")]
    public bool WantedLeftStanceFromPacket
    {
        [Token(Token = "0x600B91E")]
        [Address(RVA = "0x8AB160", Offset = "0x8A9B60", VA = "0x1808AB160")]
        get
        {
            // Reimplemented token=0x0600B91E nativeRVA=0x8AB160.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._wantedLeftStanceFromPacket;
        }
    }

    [Token(Token = "0x600B919")]
    [Address(RVA = "0x8AAE50", Offset = "0x8A9850", VA = "0x1808AAE50")]
    public ObservedPlayerLeftStanceController(Action<bool> setLeftStanceFromPacket, Func<bool> canSetAnimatorLeftStanceToCacheValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B919 token=0x600B919 RVA=0x8AAE50");
    }

    [Token(Token = "0x600B91F")]
    [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
    public void ToggleBlockLeftStance(bool blockLeftStance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B91F token=0x600B91F RVA=0x718800");
    }

    [Token(Token = "0x600B920")]
    [Address(RVA = "0x8AB170", Offset = "0x8A9B70", VA = "0x1808AB170")]
    public void SetLeftStanceInAnimatorFromPacket(bool inLeftStance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B920 token=0x600B920 RVA=0x8AB170");
    }
}
