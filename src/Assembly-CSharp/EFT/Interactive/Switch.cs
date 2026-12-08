// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200359D")]
public class Switch : WorldInteractiveObject
{
    [Serializable]
    [Token(Token = "0x200359E")]
    public class SwitchAndOperation
    {
        [Token(Token = "0x40112AD")]
        [FieldOffset(Offset = "0x10")]
        public Switch Switch;

        [Token(Token = "0x40112AE")]
        [FieldOffset(Offset = "0x18")]
        public EInteractionType Operation;

        [Token(Token = "0x6014924")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SwitchAndOperation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014924 token=0x6014924 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200359F")]
    [CompilerGenerated]
    private sealed class _003CHandleTurnOff_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40112AF")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40112B0")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40112B1")]
        [FieldOffset(Offset = "0x20")]
        public Switch _003C_003E4__this;

        [Token(Token = "0x170035CA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014928")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014928 token=0x6014928 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170035CB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601492A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601492A token=0x601492A RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014925")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CHandleTurnOff_003Ed__36(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014925 token=0x6014925 RVA=0x6C2010");
        }

        [Token(Token = "0x6014926")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014926 token=0x6014926 RVA=0x6C2000");
        }

        [Token(Token = "0x6014927")]
        [Address(RVA = "0x13A6B40", Offset = "0x13A5540", VA = "0x1813A6B40", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014927 token=0x6014927 RVA=0x13A6B40");
        }

        [Token(Token = "0x6014929")]
        [Address(RVA = "0x13A6C20", Offset = "0x13A5620", VA = "0x1813A6C20", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014929 token=0x6014929 RVA=0x13A6C20");
        }
    }

    [Token(Token = "0x20035A0")]
    [CompilerGenerated]
    private sealed class _003CSmoothDoorOpenCoroutine_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40112B2")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40112B3")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40112B4")]
        [FieldOffset(Offset = "0x20")]
        public Switch _003C_003E4__this;

        [Token(Token = "0x40112B5")]
        [FieldOffset(Offset = "0x28")]
        public EDoorState state;

        [Token(Token = "0x40112B6")]
        [FieldOffset(Offset = "0x29")]
        public bool isLocalInteraction;

        [Token(Token = "0x40112B7")]
        [FieldOffset(Offset = "0x2C")]
        public float speed;

        [Token(Token = "0x170035CC")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x601492E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601492E token=0x601492E RVA=0x765DD0"); }
        }

        [Token(Token = "0x170035CD")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014930")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014930 token=0x6014930 RVA=0x765DD0"); }
        }

        [Token(Token = "0x601492B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSmoothDoorOpenCoroutine_003Ed__37(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601492B token=0x601492B RVA=0x6C2010");
        }

        [Token(Token = "0x601492C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601492C token=0x601492C RVA=0x6C2000");
        }

        [Token(Token = "0x601492D")]
        [Address(RVA = "0x13A6C60", Offset = "0x13A5660", VA = "0x1813A6C60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601492D token=0x601492D RVA=0x13A6C60");
        }

        [Token(Token = "0x601492F")]
        [Address(RVA = "0x13A71A0", Offset = "0x13A5BA0", VA = "0x1813A71A0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601492F token=0x601492F RVA=0x13A71A0");
        }
    }

    [Token(Token = "0x401129A")]
    [FieldOffset(Offset = "0x198")]
    [Header("-------------  Switch -----------")]
    [SerializeField]
    private bool _typeSpecificLogOnUse;

    [Token(Token = "0x401129B")]
    [FieldOffset(Offset = "0x1A0")]
    [SerializeField]
    private string _specificLogOnUse;

    [Token(Token = "0x401129C")]
    [FieldOffset(Offset = "0x1A8")]
    public bool DontAnimateRotation;

    [Token(Token = "0x401129D")]
    [FieldOffset(Offset = "0x1B0")]
    public string ContextMenuTip;

    [Token(Token = "0x401129E")]
    [FieldOffset(Offset = "0x1B8")]
    public float Delay;

    [Token(Token = "0x401129F")]
    [FieldOffset(Offset = "0x1C0")]
    [Header("Exfiltration Zone")]
    public ExfiltrationPoint ExfiltrationPoint;

    [Token(Token = "0x40112A0")]
    [FieldOffset(Offset = "0x1C8")]
    public EExfiltrationStatus TargetStatus;

    [Token(Token = "0x40112A1")]
    [FieldOffset(Offset = "0x1D0")]
    public EExfiltrationStatus[] ConditionStatus;

    [Token(Token = "0x40112A2")]
    [FieldOffset(Offset = "0x1D8")]
    public string ExtractionZoneTip;

    [Token(Token = "0x40112A3")]
    [FieldOffset(Offset = "0x1E0")]
    [Header("Other Switches")]
    public SwitchAndOperation[] NextSwitches;

    [Token(Token = "0x40112A4")]
    [FieldOffset(Offset = "0x1E8")]
    public Switch PreviousSwitch;

    [Token(Token = "0x40112A5")]
    [FieldOffset(Offset = "0x1F0")]
    public bool AutoTurnOff;

    [Token(Token = "0x40112A6")]
    [FieldOffset(Offset = "0x1F4")]
    public int AutoTurnOffSecondsDelay;

    [Token(Token = "0x40112A7")]
    [FieldOffset(Offset = "0x1F8")]
    [Header("Door")]
    public Door Door;

    [Token(Token = "0x40112A8")]
    [FieldOffset(Offset = "0x200")]
    public EInteractionType Interaction;

    [Token(Token = "0x40112A9")]
    [FieldOffset(Offset = "0x208")]
    [Header("Lamps")]
    public LampController[] Lamps;

    [Token(Token = "0x40112AA")]
    [FieldOffset(Offset = "0x210")]
    [Header("Curve is played 1.5x faster. Consider!")]
    public AnimationCurve CustomProgressCurve;

    [Token(Token = "0x40112AB")]
    [FieldOffset(Offset = "0x218")]
    public Vector3 ShutPosition;

    [Token(Token = "0x40112AC")]
    [FieldOffset(Offset = "0x224")]
    public Vector3 OpenPosition;

    [Token(Token = "0x170035C4")]
    public override float CurrentAngle
    {
        [Token(Token = "0x6014911")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014911 token=0x6014911 RVA=0x8094C0"); }
        [Token(Token = "0x6014912")]
        [Address(RVA = "0x13A5D50", Offset = "0x13A4750", VA = "0x1813A5D50", Slot = "30")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014912 token=0x6014912 RVA=0x13A5D50"); }
    }

    [Token(Token = "0x170035C5")]
    public bool HasAuthority
    {
        [Token(Token = "0x6014913")]
        [Address(RVA = "0x137D7D0", Offset = "0x137C1D0", VA = "0x18137D7D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014913 token=0x6014913 RVA=0x137D7D0"); }
    }

    [Token(Token = "0x170035C6")]
    public override string TypeKey
    {
        [Token(Token = "0x6014914")]
        [Address(RVA = "0x13A5E10", Offset = "0x13A4810", VA = "0x1813A5E10", Slot = "36")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014914 token=0x6014914 RVA=0x13A5E10"); }
    }

    [Token(Token = "0x170035C7")]
    public override AnimationCurve ProgressCurve
    {
        [Token(Token = "0x6014915")]
        [Address(RVA = "0x809F90", Offset = "0x808990", VA = "0x180809F90", Slot = "37")]
        get
        {
            // Reimplemented token=0x06014915 nativeRVA=0x809F90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CustomProgressCurve;
        }
    }

    [Token(Token = "0x170035C8")]
    public override float AngleSyncForSync
    {
        [Token(Token = "0x6014916")]
        [Address(RVA = "0x13775C0", Offset = "0x1375FC0", VA = "0x1813775C0", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014916 token=0x6014916 RVA=0x13775C0"); }
    }

    [Token(Token = "0x170035C9")]
    public override float MaxAllowedAngleDesync
    {
        [Token(Token = "0x6014917")]
        [Address(RVA = "0x13A5E50", Offset = "0x13A4850", VA = "0x1813A5E50", Slot = "34")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014917 token=0x6014917 RVA=0x13A5E50"); }
    }

    [Token(Token = "0x6014918")]
    [Address(RVA = "0x13A5E60", Offset = "0x13A4860", VA = "0x1813A5E60")]
    public bool CanOperateByExfiltration(int playerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014918 token=0x6014918 RVA=0x13A5E60");
    }

    [Token(Token = "0x6014919")]
    [Address(RVA = "0x13A5F80", Offset = "0x13A4980", VA = "0x1813A5F80", Slot = "60")]
    public override void Interact(InteractionResult interactionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014919 token=0x6014919 RVA=0x13A5F80");
    }

    [Token(Token = "0x601491A")]
    [Address(RVA = "0x13A6180", Offset = "0x13A4B80", VA = "0x1813A6180", Slot = "65")]
    protected override void Open()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601491A token=0x601491A RVA=0x13A6180");
    }

    [Token(Token = "0x601491B")]
    [Address(RVA = "0x13A6250", Offset = "0x13A4C50", VA = "0x1813A6250")]
    [IteratorStateMachine(typeof(_003CHandleTurnOff_003Ed__36))]
    private IEnumerator HandleTurnOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601491B token=0x601491B RVA=0x13A6250");
    }

    [Token(Token = "0x601491C")]
    [Address(RVA = "0x134EDF0", Offset = "0x134D7F0", VA = "0x18134EDF0", Slot = "56")]
    [IteratorStateMachine(typeof(_003CSmoothDoorOpenCoroutine_003Ed__37))]
    protected override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601491C token=0x601491C RVA=0x134EDF0");
    }

    [Token(Token = "0x601491D")]
    [Address(RVA = "0x13A62F0", Offset = "0x13A4CF0", VA = "0x1813A62F0")]
    private void SetLampsState(Turnable.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601491D token=0x601491D RVA=0x13A62F0");
    }

    [Token(Token = "0x601491E")]
    [Address(RVA = "0x13A6440", Offset = "0x13A4E40", VA = "0x1813A6440", Slot = "58")]
    public override InteractionParameters GetInteractionParameters(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601491E token=0x601491E RVA=0x13A6440");
    }

    [Token(Token = "0x601491F")]
    [Address(RVA = "0x13A6620", Offset = "0x13A5020", VA = "0x1813A6620")]
    public string GetTip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601491F token=0x601491F RVA=0x13A6620");
    }

    [Token(Token = "0x6014920")]
    [Address(RVA = "0x13A67B0", Offset = "0x13A51B0", VA = "0x1813A67B0", Slot = "74")]
    protected virtual void ProcessAngleAsShift(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014920 token=0x6014920 RVA=0x13A67B0");
    }

    [Token(Token = "0x6014921")]
    [Address(RVA = "0x13A6900", Offset = "0x13A5300", VA = "0x1813A6900", Slot = "69")]
    protected override void ProcessOcclusion(BetterSource source, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014921 token=0x6014921 RVA=0x13A6900");
    }

    [Token(Token = "0x6014922")]
    [Address(RVA = "0x13A69F0", Offset = "0x13A53F0", VA = "0x1813A69F0")]
    public Switch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014922 token=0x6014922 RVA=0x13A69F0");
    }

    [Token(Token = "0x6014923")]
    [Address(RVA = "0x137CD60", Offset = "0x137B760", VA = "0x18137CD60")]
    [CompilerGenerated]
    [DebuggerHidden]
    private IEnumerator _003C_003En__0(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014923 token=0x6014923 RVA=0x137CD60");
    }
}
