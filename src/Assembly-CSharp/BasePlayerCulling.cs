// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BBA")]
public class BasePlayerCulling : IDisposable
{
    [Token(Token = "0x2000BBB")]
    public enum EMode
    {
        [Token(Token = "0x400464A")]
        Disabled,

        [Token(Token = "0x400464B")]
        Hidden,

        [Token(Token = "0x400464C")]
        Visible,

        [Token(Token = "0x400464D")]
        Auto,
    }

    [Token(Token = "0x2000BBC")]
    private class CullingStateToggle : IDisposable
    {
        [Token(Token = "0x400464E")]
        private const float TOGGLE_DEBOUNCE_TIME = 2.5f;

        [Token(Token = "0x400464F")]
        [FieldOffset(Offset = "0x10")]
        private readonly float _cullingDistanceSqrt;

        [Token(Token = "0x4004650")]
        [FieldOffset(Offset = "0x14")]
        private bool _isVisibleByCulling;

        [Token(Token = "0x4004651")]
        [FieldOffset(Offset = "0x15")]
        private bool _isVisibleByBallistics;

        [Token(Token = "0x4004652")]
        [FieldOffset(Offset = "0x18")]
        private float _stateChangeTime;

        [Token(Token = "0x4004653")]
        [FieldOffset(Offset = "0x1C")]
        private bool _state;

        [Token(Token = "0x4004654")]
        [FieldOffset(Offset = "0x20")]
        private ObservedCullingObject _cullingObject;

        [Token(Token = "0x4004655")]
        [FieldOffset(Offset = "0x28")]
        public Action<bool> OnChange;

        [Token(Token = "0x17000CD7")]
        public bool State
        {
            [Token(Token = "0x600531B")]
            [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
            get
            {
                // Reimplemented token=0x0600531B nativeRVA=0x804E80.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._state;
            }
        }

        [Token(Token = "0x600531C")]
        [Address(RVA = "0x1EB4D10", Offset = "0x1EB3710", VA = "0x181EB4D10")]
        public CullingStateToggle(ObservedCullingObject cullingObject, float cullingDistanceSqrt)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600531C token=0x600531C RVA=0x1EB4D10");
        }

        [Token(Token = "0x600531D")]
        [Address(RVA = "0x1EB4E00", Offset = "0x1EB3800", VA = "0x181EB4E00")]
        public void ManualUpdate()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600531D token=0x600531D RVA=0x1EB4E00");
        }

        [Token(Token = "0x600531E")]
        [Address(RVA = "0x1EB4FC0", Offset = "0x1EB39C0", VA = "0x181EB4FC0")]
        private void CheckBallisticState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600531E token=0x600531E RVA=0x1EB4FC0");
        }

        [Token(Token = "0x600531F")]
        [Address(RVA = "0xBFB2F0", Offset = "0xBF9CF0", VA = "0x180BFB2F0")]
        private void OnVisibilityChanged(bool isVisible)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600531F token=0x600531F RVA=0xBFB2F0");
        }

        [Token(Token = "0x6005320")]
        [Address(RVA = "0x1EB5090", Offset = "0x1EB3A90", VA = "0x181EB5090")]
        private bool CheckBallistic(IBallisticsCalculator ballisticsCalculator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005320 token=0x6005320 RVA=0x1EB5090");
        }

        [Token(Token = "0x6005321")]
        [Address(RVA = "0x1EB5310", Offset = "0x1EB3D10", VA = "0x181EB5310", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005321 token=0x6005321 RVA=0x1EB5310");
        }

        [Token(Token = "0x6005322")]
        [Address(RVA = "0x1EB53B0", Offset = "0x1EB3DB0", VA = "0x181EB53B0")]
        private static float AngleFromToPoint(Vector3 fromPoint, Vector3 toPoint, Vector3 zeroDirection)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005322 token=0x6005322 RVA=0x1EB53B0");
        }
    }

    [Token(Token = "0x4004645")]
    [FieldOffset(Offset = "0x10")]
    private ObservedCullingObject _cullingObject;

    [Token(Token = "0x4004646")]
    [FieldOffset(Offset = "0x18")]
    private CullingStateToggle _cullingStateToggle;

    [Token(Token = "0x4004647")]
    [FieldOffset(Offset = "0x20")]
    protected readonly List<Renderer> _renderersCache;

    [Token(Token = "0x4004648")]
    [FieldOffset(Offset = "0x28")]
    private EMode _mode;

    [Token(Token = "0x17000CD4")]
    public bool IsVisible
    {
        [Token(Token = "0x600530B")]
        [Address(RVA = "0x1EB41A0", Offset = "0x1EB2BA0", VA = "0x181EB41A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600530B token=0x600530B RVA=0x1EB41A0"); }
    }

    [Token(Token = "0x17000CD5")]
    public bool IsCloseToMyPlayerCamera
    {
        [Token(Token = "0x600530C")]
        [Address(RVA = "0x1EB41E0", Offset = "0x1EB2BE0", VA = "0x181EB41E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600530C token=0x600530C RVA=0x1EB41E0"); }
    }

    [Token(Token = "0x17000CD6")]
    public EMode Mode
    {
        [Token(Token = "0x600530D")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x0600530D nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._mode;
        }
    }

    [Token(Token = "0x600530E")]
    [Address(RVA = "0x1EB4210", Offset = "0x1EB2C10", VA = "0x181EB4210", Slot = "5")]
    public virtual bool SetMode(EMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600530E token=0x600530E RVA=0x1EB4210");
    }

    [Token(Token = "0x600530F")]
    [Address(RVA = "0x1EB4240", Offset = "0x1EB2C40", VA = "0x181EB4240")]
    public void OnRenderersChanged(List<Renderer> previous, List<Renderer> next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600530F token=0x600530F RVA=0x1EB4240");
    }

    [Token(Token = "0x6005310")]
    [Address(RVA = "0x1EB42D0", Offset = "0x1EB2CD0", VA = "0x181EB42D0")]
    private void SetForceRenderingOff(List<Renderer> renderers, bool forceOff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005310 token=0x6005310 RVA=0x1EB42D0");
    }

    [Token(Token = "0x6005311")]
    [Address(RVA = "0x1EB4460", Offset = "0x1EB2E60", VA = "0x181EB4460")]
    protected void Initialize(PlayerBones playerBones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005311 token=0x6005311 RVA=0x1EB4460");
    }

    [Token(Token = "0x6005312")]
    [Address(RVA = "0xED29A0", Offset = "0xED13A0", VA = "0x180ED29A0")]
    private void OnStateChanged(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005312 token=0x6005312 RVA=0xED29A0");
    }

    [Token(Token = "0x6005313")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    protected virtual void ApplyVisibleState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005313 token=0x6005313 RVA=0x6C2000");
    }

    [Token(Token = "0x6005314")]
    [Address(RVA = "0x1EB4890", Offset = "0x1EB3290", VA = "0x181EB4890")]
    public void ManualUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005314 token=0x6005314 RVA=0x1EB4890");
    }

    [Token(Token = "0x6005315")]
    [Address(RVA = "0x1EB48C0", Offset = "0x1EB32C0", VA = "0x181EB48C0")]
    public void Enable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005315 token=0x6005315 RVA=0x1EB48C0");
    }

    [Token(Token = "0x6005316")]
    [Address(RVA = "0x1EB48E0", Offset = "0x1EB32E0", VA = "0x181EB48E0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005316 token=0x6005316 RVA=0x1EB48E0");
    }

    [Token(Token = "0x6005317")]
    [Address(RVA = "0x7A5710", Offset = "0x7A4110", VA = "0x1807A5710")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005317 token=0x6005317 RVA=0x7A5710");
    }

    [Token(Token = "0x6005318")]
    [Address(RVA = "0x1EB4900", Offset = "0x1EB3300", VA = "0x181EB4900")]
    public void DisableCullingOnDead()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005318 token=0x6005318 RVA=0x1EB4900");
    }

    [Token(Token = "0x6005319")]
    [Address(RVA = "0x1EB4940", Offset = "0x1EB3340", VA = "0x181EB4940", Slot = "7")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005319 token=0x6005319 RVA=0x1EB4940");
    }

    [Token(Token = "0x600531A")]
    [Address(RVA = "0x1EB4BE0", Offset = "0x1EB35E0", VA = "0x181EB4BE0")]
    public BasePlayerCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600531A token=0x600531A RVA=0x1EB4BE0");
    }
}
