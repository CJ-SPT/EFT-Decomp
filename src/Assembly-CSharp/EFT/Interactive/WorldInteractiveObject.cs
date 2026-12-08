// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.LanguageExtensions;
using EFT.AssetsManager;
using EFT.GameTriggers;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

namespace EFT.Interactive;

[Token(Token = "0x20035A9")]
public class WorldInteractiveObject : InteractableObject, IMapEditable, ITriggerEntity
{
    [Token(Token = "0x20035AA")]
    protected class InteractionState
    {
        [Token(Token = "0x4011318")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private float _initAngle;

        [Token(Token = "0x4011319")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        private float _deltaAngle;

        [Token(Token = "0x401131A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private AnimationCurve _progressCurve;

        [Token(Token = "0x401131B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [CompilerGenerated]
        private EDoorState ResultState__BackingField;

        [Token(Token = "0x401131C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x21")]
        [CompilerGenerated]
        private bool Break__BackingField;

        [Token(Token = "0x401131D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        [CompilerGenerated]
        private float ResultAngle__BackingField;

        [Token(Token = "0x401131E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private float ProgressTime__BackingField;

        [Token(Token = "0x401131F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        [CompilerGenerated]
        private float Duration__BackingField;

        [Token(Token = "0x4011320")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [CompilerGenerated]
        private float Speed__BackingField;

        [Token(Token = "0x4011321")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        [CompilerGenerated]
        private float StartTime__BackingField;

        [Token(Token = "0x4011322")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private float EndTime__BackingField;

        [Token(Token = "0x4011323")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        [CompilerGenerated]
        private bool IsConfirmed__BackingField;

        [Token(Token = "0x170035F2")]
        public EDoorState ResultState
        {
            [Token(Token = "0x60149CB")]
            [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060149CB nativeRVA=0x6C3750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ResultState__BackingField;
            }
            [Token(Token = "0x60149CC")]
            [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060149CC nativeRVA=0x6C3760.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ResultState__BackingField = value;
            }
        }

        [Token(Token = "0x170035F3")]
        public bool Break
        {
            [Token(Token = "0x60149CD")]
            [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060149CD nativeRVA=0x6C3770.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Break__BackingField;
            }
            [Token(Token = "0x60149CE")]
            [Address(RVA = "0x6C3780", Offset = "0x6C2180", VA = "0x1806C3780")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060149CE nativeRVA=0x6C3780.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Break__BackingField = value;
            }
        }

        [Token(Token = "0x170035F4")]
        public float ResultAngle
        {
            [Token(Token = "0x60149CF")]
            [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060149CF nativeRVA=0x8CD1E0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ResultAngle__BackingField;
            }
            [Token(Token = "0x60149D0")]
            [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060149D0 nativeRVA=0x8CD380.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ResultAngle__BackingField = value;
            }
        }

        [Token(Token = "0x170035F5")]
        public float ProgressTime
        {
            [Token(Token = "0x60149D1")]
            [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060149D1 nativeRVA=0x8BCB50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ProgressTime__BackingField;
            }
            [Token(Token = "0x60149D2")]
            [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060149D2 nativeRVA=0x8BCB60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.ProgressTime__BackingField = value;
            }
        }

        [Token(Token = "0x170035F6")]
        public float Duration
        {
            [Token(Token = "0x60149D3")]
            [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060149D3 nativeRVA=0x8E9200.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Duration__BackingField;
            }
            [Token(Token = "0x60149D4")]
            [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060149D4 nativeRVA=0x8E9210.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Duration__BackingField = value;
            }
        }

        [Token(Token = "0x170035F7")]
        public float Speed
        {
            [Token(Token = "0x60149D5")]
            [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060149D5 nativeRVA=0x8AF510.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Speed__BackingField;
            }
            [Token(Token = "0x60149D6")]
            [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060149D6 nativeRVA=0x8AF520.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Speed__BackingField = value;
            }
        }

        [Token(Token = "0x170035F8")]
        public float StartTime
        {
            [Token(Token = "0x60149D7")]
            [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060149D7 nativeRVA=0xCE5970.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.StartTime__BackingField;
            }
            [Token(Token = "0x60149D8")]
            [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060149D8 nativeRVA=0xE7E640.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.StartTime__BackingField = value;
            }
        }

        [Token(Token = "0x170035F9")]
        public float EndTime
        {
            [Token(Token = "0x60149D9")]
            [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060149D9 nativeRVA=0x715F00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.EndTime__BackingField;
            }
            [Token(Token = "0x60149DA")]
            [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060149DA nativeRVA=0x715F10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.EndTime__BackingField = value;
            }
        }

        [Token(Token = "0x170035FA")]
        public bool IsConfirmed
        {
            [Token(Token = "0x60149DB")]
            [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060149DB nativeRVA=0xBD7B00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsConfirmed__BackingField;
            }
            [Token(Token = "0x60149DC")]
            [Address(RVA = "0xC1C790", Offset = "0xC1B190", VA = "0x180C1C790")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x060149DC nativeRVA=0xC1C790.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsConfirmed__BackingField = value;
            }
        }

        [Token(Token = "0x170035FB")]
        public bool TimeIsOver
        {
            [Token(Token = "0x60149DD")]
            [Address(RVA = "0x13B3330", Offset = "0x13B1D30", VA = "0x1813B3330")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149DD token=0x60149DD RVA=0x13B3330"); }
        }

        [Token(Token = "0x170035FC")]
        public bool IsInProgress
        {
            [Token(Token = "0x60149DE")]
            [Address(RVA = "0x13B3340", Offset = "0x13B1D40", VA = "0x1813B3340")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149DE token=0x60149DE RVA=0x13B3340"); }
        }

        [Token(Token = "0x170035FD")]
        public float CurrentAngle
        {
            [Token(Token = "0x60149DF")]
            [Address(RVA = "0x13B3360", Offset = "0x13B1D60", VA = "0x1813B3360")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149DF token=0x60149DF RVA=0x13B3360"); }
        }

        [Token(Token = "0x170035FE")]
        public bool NearToResult
        {
            [Token(Token = "0x60149E0")]
            [Address(RVA = "0x13B3420", Offset = "0x13B1E20", VA = "0x1813B3420")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E0 token=0x60149E0 RVA=0x13B3420"); }
        }

        [Token(Token = "0x170035FF")]
        public AnimationCurve ProgressCurve
        {
            [Token(Token = "0x60149E1")]
            [Address(RVA = "0x13B3480", Offset = "0x13B1E80", VA = "0x1813B3480")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E1 token=0x60149E1 RVA=0x13B3480"); }
            [Token(Token = "0x60149E2")]
            [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E2 token=0x60149E2 RVA=0x759C30"); }
        }

        [Token(Token = "0x60149E3")]
        [Address(RVA = "0x13B34B0", Offset = "0x13B1EB0", VA = "0x1813B34B0")]
        public void UpdateTime(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E3 token=0x60149E3 RVA=0x13B34B0");
        }

        [Token(Token = "0x60149E4")]
        [Address(RVA = "0x13B34C0", Offset = "0x13B1EC0", VA = "0x1813B34C0")]
        public void SyncAngle(float angle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E4 token=0x60149E4 RVA=0x13B34C0");
        }

        [Token(Token = "0x60149E5")]
        [Address(RVA = "0x13B35C0", Offset = "0x13B1FC0", VA = "0x1813B35C0")]
        public void InitSmoothOpen(
            EDoorState state,
            float initAngle,
            float resultAngle,
            [Optional] AnimationCurve progressCurve,
            bool confirmed = false
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E5 token=0x60149E5 RVA=0x13B35C0");
        }

        [Token(Token = "0x60149E6")]
        [Address(RVA = "0x13B3890", Offset = "0x13B2290", VA = "0x1813B3890")]
        public void SetEndData(EDoorState state, AnimationCurve curve)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E6 token=0x60149E6 RVA=0x13B3890");
        }

        [Token(Token = "0x60149E7")]
        [Address(RVA = "0x13B3990", Offset = "0x13B2390", VA = "0x1813B3990")]
        public void SetEndData(InteractionState otherState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E7 token=0x60149E7 RVA=0x13B3990");
        }

        [Token(Token = "0x60149E8")]
        [Address(RVA = "0x13B39E0", Offset = "0x13B23E0", VA = "0x1813B39E0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E8 token=0x60149E8 RVA=0x13B39E0");
        }

        [Token(Token = "0x60149E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public InteractionState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149E9 token=0x60149E9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20035AB")]
    public enum EDoorAxis
    {
        [Token(Token = "0x4011325")]
        X,

        [Token(Token = "0x4011326")]
        Y,

        [Token(Token = "0x4011327")]
        Z,

        [Token(Token = "0x4011328")]
        XNegative,

        [Token(Token = "0x4011329")]
        YNegative,

        [Token(Token = "0x401132A")]
        ZNegative,
    }

    [Token(Token = "0x20035AC")]
    public enum EDoorInteractionAction
    {
        [Token(Token = "0x401132C")]
        Pull,

        [Token(Token = "0x401132D")]
        Push,
    }

    [Token(Token = "0x20035AD")]
    public enum EDoorHingePosition
    {
        [Token(Token = "0x401132F")]
        HingeRight,

        [Token(Token = "0x4011330")]
        HingeLeft,
    }

    [Token(Token = "0x20035AE")]
    public enum ERotationInterpolationMode
    {
        [Token(Token = "0x4011332")]
        ViewTarget,

        [Token(Token = "0x4011333")]
        ViewTargetWithZeroPitch,

        [Token(Token = "0x4011334")]
        ViewTargetAsOrientation,
    }

    [Token(Token = "0x20035AF")]
    public struct InteractiveObjectStatusInfo
    {
        [Token(Token = "0x4011335")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string Id;

        [Token(Token = "0x4011336")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public byte State;

        [Token(Token = "0x4011337")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public float Angle;

        [Token(Token = "0x4011338")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool Updated;

        [Token(Token = "0x4011339")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x11")]
        public bool IsBroken;

        [Token(Token = "0x401133A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        [CompilerGenerated]
        private int NetId__BackingField;

        [Token(Token = "0x17003600")]
        public int NetId
        {
            [Token(Token = "0x60149EB")]
            [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149EB token=0x60149EB RVA=0x871A20");
            }
            [Token(Token = "0x60149EC")]
            [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149EC token=0x60149EC RVA=0x871A30"); }
        }

        [Token(Token = "0x60149EA")]
        [Address(RVA = "0x13B3D80", Offset = "0x13B2780", VA = "0x1813B3D80")]
        public InteractiveObjectStatusInfo(string id, EDoorState state, float angle)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149EA token=0x60149EA RVA=0x13B3D80");
        }
    }

    [Token(Token = "0x20035B0")]
    public struct InteractionParameters
    {
        [Token(Token = "0x401133B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EDoorState InitialState;

        [Token(Token = "0x401133C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public Vector3 ViewTarget;

        [Token(Token = "0x401133D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Vector3 InteractionPosition;

        [Token(Token = "0x401133E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GripPose Grip;

        [Token(Token = "0x401133F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int AnimationId;

        [Token(Token = "0x4011340")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public bool Snap;

        [Token(Token = "0x4011341")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2D")]
        public bool Sit;

        [Token(Token = "0x4011342")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ERotationInterpolationMode RotationMode;

        [Token(Token = "0x4011343")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public bool BlockChangePosLevel;
    }

    [Serializable]
    [Token(Token = "0x20035B1")]
    private struct TriggerOnStatePair
    {
        [Token(Token = "0x4011344")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EDoorState State;

        [Token(Token = "0x4011345")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public string TriggerId;
    }

    [Serializable]
    [Token(Token = "0x20035B2")]
    public class MBOITRenderer
    {
        [Token(Token = "0x4011346")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string id;

        [Token(Token = "0x4011347")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MeshRenderer renderer;

        [Token(Token = "0x60149ED")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MBOITRenderer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149ED token=0x60149ED RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20035B3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011348")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011349")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Collider, bool> _003C_003E9__132_0;

        [Token(Token = "0x401134A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Keyframe, bool> _003C_003E9__168_0;

        [Token(Token = "0x60149EE")]
        [Address(RVA = "0x13B3DF0", Offset = "0x13B27F0", VA = "0x1813B3DF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149EE token=0x60149EE RVA=0x13B3DF0");
        }

        [Token(Token = "0x60149EF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149EF token=0x60149EF RVA=0x6C2000");
        }

        [Token(Token = "0x60149F0")]
        [Address(RVA = "0x13B3E90", Offset = "0x13B2890", VA = "0x1813B3E90")]
        internal bool _003COnEnable_003Eb__132_0(Collider c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F0 token=0x60149F0 RVA=0x13B3E90");
        }

        [Token(Token = "0x60149F1")]
        [Address(RVA = "0x13942A0", Offset = "0x1392CA0", VA = "0x1813942A0")]
        internal bool _003CSmoothDoorOpenCoroutine_003Eb__168_0(Keyframe k)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F1 token=0x60149F1 RVA=0x13942A0");
        }
    }

    [Token(Token = "0x20035B4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass175_0
    {
        [Token(Token = "0x401134B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public InteractionResult interactionResult;

        [Token(Token = "0x401134C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public WorldInteractiveObject _003C_003E4__this;

        [Token(Token = "0x60149F2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass175_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F2 token=0x60149F2 RVA=0x6C2000");
        }

        [Token(Token = "0x60149F3")]
        [Address(RVA = "0x13B3FA0", Offset = "0x13B29A0", VA = "0x1813B3FA0")]
        internal void _003CInteract_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F3 token=0x60149F3 RVA=0x13B3FA0");
        }
    }

    [Token(Token = "0x20035B5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass203_0
    {
        [Token(Token = "0x401134D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string oldId;

        [Token(Token = "0x60149F4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass203_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F4 token=0x60149F4 RVA=0x6C2000");
        }

        [Token(Token = "0x60149F5")]
        [Address(RVA = "0x136D210", Offset = "0x136BC10", VA = "0x18136D210")]
        internal bool _003CTryRenameId_003Eb__0(TriggerOnStatePair triggerPair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F5 token=0x60149F5 RVA=0x136D210");
        }
    }

    [Token(Token = "0x20035B6")]
    [CompilerGenerated]
    private sealed class _003CSmoothDoorOpenCoroutine_003Ed__168 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401134E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401134F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011350")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WorldInteractiveObject _003C_003E4__this;

        [Token(Token = "0x4011351")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float speed;

        [Token(Token = "0x4011352")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private int _003CmaxInteractionStepsCount_003E5__2;

        [Token(Token = "0x17003601")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60149F9")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F9 token=0x60149F9 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003602")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60149FB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149FB token=0x60149FB RVA=0x765DD0"); }
        }

        [Token(Token = "0x60149F6")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSmoothDoorOpenCoroutine_003Ed__168(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F6 token=0x60149F6 RVA=0x6C2010");
        }

        [Token(Token = "0x60149F7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F7 token=0x60149F7 RVA=0x6C2000");
        }

        [Token(Token = "0x60149F8")]
        [Address(RVA = "0x13B40B0", Offset = "0x13B2AB0", VA = "0x1813B40B0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149F8 token=0x60149F8 RVA=0x13B40B0");
        }

        [Token(Token = "0x60149FA")]
        [Address(RVA = "0x13B4910", Offset = "0x13B3310", VA = "0x1813B4910", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149FA token=0x60149FA RVA=0x13B4910");
        }
    }

    [Token(Token = "0x20035B7")]
    [CompilerGenerated]
    private sealed class _003CUnlockCoroutine_003Ed__183 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011353")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011354")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011355")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WorldInteractiveObject _003C_003E4__this;

        [Token(Token = "0x17003603")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60149FF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149FF token=0x60149FF RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003604")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014A01")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A01 token=0x6014A01 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60149FC")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUnlockCoroutine_003Ed__183(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149FC token=0x60149FC RVA=0x6C2010");
        }

        [Token(Token = "0x60149FD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149FD token=0x60149FD RVA=0x6C2000");
        }

        [Token(Token = "0x60149FE")]
        [Address(RVA = "0x13B4950", Offset = "0x13B3350", VA = "0x1813B4950", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149FE token=0x60149FE RVA=0x13B4950");
        }

        [Token(Token = "0x6014A00")]
        [Address(RVA = "0x13B4B80", Offset = "0x13B3580", VA = "0x1813B4B80", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A00 token=0x6014A00 RVA=0x13B4B80");
        }
    }

    [Token(Token = "0x20035B8")]
    [CompilerGenerated]
    private sealed class _003CUnlockCoroutineWrapper_003Ed__180 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011356")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011357")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011358")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WorldInteractiveObject _003C_003E4__this;

        [Token(Token = "0x17003605")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014A05")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A05 token=0x6014A05 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003606")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014A07")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A07 token=0x6014A07 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014A02")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUnlockCoroutineWrapper_003Ed__180(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A02 token=0x6014A02 RVA=0x6C2010");
        }

        [Token(Token = "0x6014A03")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A03 token=0x6014A03 RVA=0x6C2000");
        }

        [Token(Token = "0x6014A04")]
        [Address(RVA = "0x13B4BC0", Offset = "0x13B35C0", VA = "0x1813B4BC0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A04 token=0x6014A04 RVA=0x13B4BC0");
        }

        [Token(Token = "0x6014A06")]
        [Address(RVA = "0x13B4CF0", Offset = "0x13B36F0", VA = "0x1813B4CF0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A06 token=0x6014A06 RVA=0x13B4CF0");
        }
    }

    [Token(Token = "0x20035B9")]
    [CompilerGenerated]
    private sealed class _003CWaitForServerMotionConfirmation_003Ed__158 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011359")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401135A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x401135B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WorldInteractiveObject _003C_003E4__this;

        [Token(Token = "0x401135C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private float _003CstartTime_003E5__2;

        [Token(Token = "0x401135D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private bool _003Creported_003E5__3;

        [Token(Token = "0x17003607")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014A0B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A0B token=0x6014A0B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003608")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014A0D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A0D token=0x6014A0D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014A08")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CWaitForServerMotionConfirmation_003Ed__158(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A08 token=0x6014A08 RVA=0x6C2010");
        }

        [Token(Token = "0x6014A09")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A09 token=0x6014A09 RVA=0x6C2000");
        }

        [Token(Token = "0x6014A0A")]
        [Address(RVA = "0x13B4D30", Offset = "0x13B3730", VA = "0x1813B4D30", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A0A token=0x6014A0A RVA=0x13B4D30");
        }

        [Token(Token = "0x6014A0C")]
        [Address(RVA = "0x13B4EA0", Offset = "0x13B38A0", VA = "0x1813B4EA0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A0C token=0x6014A0C RVA=0x13B4EA0");
        }
    }

    [Token(Token = "0x20035BA")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__200
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401135E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401135F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4011360")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x17003609")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6014A11")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A11 token=0x6014A11 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700360A")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014A13")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A13 token=0x6014A13 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014A0E")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__200(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A0E token=0x6014A0E RVA=0x76B320");
        }

        [Token(Token = "0x6014A0F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A0F token=0x6014A0F RVA=0x6C2000");
        }

        [Token(Token = "0x6014A10")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A10 token=0x6014A10 RVA=0x117AC60");
        }

        [Token(Token = "0x6014A12")]
        [Address(RVA = "0x13B4EE0", Offset = "0x13B38E0", VA = "0x1813B4EE0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A12 token=0x6014A12 RVA=0x13B4EE0");
        }

        [Token(Token = "0x6014A14")]
        [Address(RVA = "0x13B4F20", Offset = "0x13B3920", VA = "0x1813B4F20", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A14 token=0x6014A14 RVA=0x13B4F20");
        }

        [Token(Token = "0x6014A15")]
        [Address(RVA = "0x13B4F20", Offset = "0x13B3920", VA = "0x1813B4F20", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A15 token=0x6014A15 RVA=0x13B4F20");
        }
    }

    [Token(Token = "0x20035BB")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__202
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4011361")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011362")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4011363")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4011364")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public WorldInteractiveObject _003C_003E4__this;

        [Token(Token = "0x4011365")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TriggerOnStatePair[] _003C_003E7__wrap1;

        [Token(Token = "0x4011366")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x1700360B")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6014A19")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A19 token=0x6014A19 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700360C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014A1B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A1B token=0x6014A1B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014A16")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__202(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A16 token=0x6014A16 RVA=0x76B320");
        }

        [Token(Token = "0x6014A17")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A17 token=0x6014A17 RVA=0x6C2000");
        }

        [Token(Token = "0x6014A18")]
        [Address(RVA = "0x13B4FB0", Offset = "0x13B39B0", VA = "0x1813B4FB0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A18 token=0x6014A18 RVA=0x13B4FB0");
        }

        [Token(Token = "0x6014A1A")]
        [Address(RVA = "0x13B5160", Offset = "0x13B3B60", VA = "0x1813B5160", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A1A token=0x6014A1A RVA=0x13B5160");
        }

        [Token(Token = "0x6014A1C")]
        [Address(RVA = "0x13B51A0", Offset = "0x13B3BA0", VA = "0x1813B51A0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A1C token=0x6014A1C RVA=0x13B51A0");
        }

        [Token(Token = "0x6014A1D")]
        [Address(RVA = "0x13B51A0", Offset = "0x13B3BA0", VA = "0x1813B51A0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A1D token=0x6014A1D RVA=0x13B51A0");
        }
    }

    [Token(Token = "0x40112D7")]
    public const int NETWORK_ANGLE_BITS = 9;

    [Token(Token = "0x40112D8")]
    public const int NETWORK_ANGLE_OFFSET = 180;

    [Token(Token = "0x40112D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private WorldInteractiveObjectInteract m_OnDoorStateChanged;

    [Token(Token = "0x40112DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int NextNetId;

    [Token(Token = "0x40112DB")]
    private const float MAX_APPROPRIATE_STATE_CHANGE_DELTA = 1f;

    [Token(Token = "0x40112DC")]
    private const float SERVER_MOTION_CONFIRMATION_TIMEOUT = 4f;

    [Token(Token = "0x40112DD")]
    private const float MAX_ALLOWED_ANGLE_DESYNC = 20f;

    [Token(Token = "0x40112DE")]
    private const float ANGLE_SYNC_FOR_SYNC = 30f;

    [Token(Token = "0x40112DF")]
    private const int MAX_SMOOTH_INTERACT_STEPS = 1000;

    [Token(Token = "0x40112E0")]
    private const float LOCK_DISTANCE = 0.8f;

    [Token(Token = "0x40112E1")]
    private const float PIVOT_2_LOCK = 0.1f;

    [Token(Token = "0x40112E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private TriggerOnStatePair[] TriggersMap;

    [Token(Token = "0x40112E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [Header("States that take control of a player")]
    [EnumBitMask(typeof(EDoorState))]
    public EDoorState Snap;

    [Token(Token = "0x40112E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [Space]
    [Header("KeyRequirement")]
    public string KeyId;

    [Token(Token = "0x40112E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [Space]
    [Header("SkillLevelRequirement")]
    public bool HasSkillRequirement;

    [Token(Token = "0x40112E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    public ESkillId SkillRequirement;

    [Token(Token = "0x40112E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    public int SkillMinLevelRequirement;

    [Token(Token = "0x40112E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [Space]
    public string Id;

    [Token(Token = "0x40112E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    protected float _currentAngle;

    [Token(Token = "0x40112EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private bool _keepRotation;

    [Token(Token = "0x40112EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public Vector3 interactPosition1;

    [Token(Token = "0x40112EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    public Vector3 interactPosition2;

    [Token(Token = "0x40112ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public Vector3 viewTarget1;

    [Token(Token = "0x40112EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [ClassStateStorageIgnore]
    public DoorHandle LockHandle;

    [Token(Token = "0x40112EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public float OpenAngle;

    [Token(Token = "0x40112F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    public float CloseAngle;

    [Token(Token = "0x40112F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public EDoorAxis DoorAxis;

    [Token(Token = "0x40112F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    public EDoorAxis DoorForward;

    [Token(Token = "0x40112F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [Header("Animations")]
    public bool interactWithoutAnimation;

    [Token(Token = "0x40112F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    public float ShutShift;

    [Token(Token = "0x40112F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public NavMeshObstacle Obstacle;

    [Token(Token = "0x40112F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    protected EDoorState _doorState;

    [Token(Token = "0x40112F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [ClassStateStorageIgnore]
    protected InteractionState _interaction;

    [Token(Token = "0x40112F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [ClassStateStorageIgnore]
    protected InteractionState _previousInteraction;

    [Token(Token = "0x40112F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    protected DoorHandle _handle;

    [Token(Token = "0x40112FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [ClassStateStorageIgnore]
    protected GripPose[] Grips;

    [Token(Token = "0x40112FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    public bool NoInteractionsAllowed;

    [Token(Token = "0x40112FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
    [SerializeField]
    private float _maxAllowedDistance;

    [Token(Token = "0x40112FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [ClassStateStorageIgnore]
    [SerializeField]
    private MBOITRenderer[] _mboitRenderers;

    [Token(Token = "0x40112FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Dictionary<Renderer, MBOITRenderer> _rendererToMBOITRenderer;

    [Token(Token = "0x40112FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public EInteraction DoorKeyOpenInteraction;

    [Token(Token = "0x4011300")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x121")]
    [Header("Actions")]
    [Space(10f)]
    public bool Operatable;

    [Token(Token = "0x4011301")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
    private int _netId;

    [Token(Token = "0x4011302")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    protected bool _forceSync;

    [Token(Token = "0x4011303")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x129")]
    private bool _currentAngleChanged;

    [Token(Token = "0x4011304")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x12A")]
    private EDoorState _syncState;

    [Token(Token = "0x4011305")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x12C")]
    private float _syncAngle;

    [Token(Token = "0x4011306")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    protected bool _shutPlayed;

    [Token(Token = "0x4011307")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x131")]
    private bool _waitingServerMotionStart;

    [Token(Token = "0x4011308")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x132")]
    private EDoorState _pendingMotionState;

    [Token(Token = "0x4011309")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x134")]
    private float _pendingMotionSpeed;

    [Token(Token = "0x401130A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private Coroutine _unlockCoroutine;

    [Token(Token = "0x401130B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private Coroutine _serverMotionConfirmationCoroutine;

    [Token(Token = "0x401130C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [Header("Sound")]
    [Space]
    [ClassStateStorageIgnore]
    public AudioClip[] ShutSound;

    [Token(Token = "0x401130D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [ClassStateStorageIgnore]
    public AudioClip[] SqueakSound;

    [Token(Token = "0x401130E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [ClassStateStorageIgnore]
    public AudioClip[] OpenSound;

    [Token(Token = "0x401130F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [SerializeField]
    protected int _shutSoundRolloff;

    [Token(Token = "0x4011310")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x164")]
    [SerializeField]
    protected int _squeakSoundRolloff;

    [Token(Token = "0x4011311")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [SerializeField]
    protected int _openSoundRolloff;

    [Token(Token = "0x4011312")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [SerializeField]
    private AnimationCurve _spreadSoundCurve;

    [Token(Token = "0x4011313")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private bool _shouldUpdateTransformWindowsManager;

    [Token(Token = "0x4011314")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [CompilerGenerated]
    private IPlayer InteractingPlayer__BackingField;

    [Token(Token = "0x4011315")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [CompilerGenerated]
    private Collider Collider__BackingField;

    [Token(Token = "0x4011316")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [CompilerGenerated]
    private EDoorState FallbackState__BackingField;

    [Token(Token = "0x4011317")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x191")]
    [CompilerGenerated]
    private EDoorState InitialDoorState__BackingField;

    [Token(Token = "0x170035D9")]
    public static bool InteractionShouldBeConfirmed
    {
        [Token(Token = "0x6014961")]
        [Address(RVA = "0x13A9F70", Offset = "0x13A8970", VA = "0x1813A9F70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014961 token=0x6014961 RVA=0x13A9F70"); }
    }

    [Token(Token = "0x170035DA")]
    public float MaxAllowedDistance
    {
        [Token(Token = "0x6014962")]
        [Address(RVA = "0x13AA180", Offset = "0x13A8B80", VA = "0x1813AA180")]
        get
        {
            // Reimplemented token=0x06014962 nativeRVA=0x13AA180.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxAllowedDistance;
        }
    }

    [Token(Token = "0x170035DB")]
    public IPlayer InteractingPlayer
    {
        [Token(Token = "0x6014965")]
        [Address(RVA = "0x8098B0", Offset = "0x8082B0", VA = "0x1808098B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014965 nativeRVA=0x8098B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractingPlayer__BackingField;
        }
        [Token(Token = "0x6014966")]
        [Address(RVA = "0x8098C0", Offset = "0x8082C0", VA = "0x1808098C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014966 token=0x6014966 RVA=0x8098C0"); }
    }

    [Token(Token = "0x170035DC")]
    private string EFT_002EInteractive_002EIMapEditable_002EIdEditable
    {
        [Token(Token = "0x6014967")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "20")]
        get
        {
            // Reimplemented token=0x06014967 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
        [Token(Token = "0x6014968")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970", Slot = "21")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014968 token=0x6014968 RVA=0x722970"); }
    }

    [Token(Token = "0x170035DD")]
    public int NetId
    {
        [Token(Token = "0x6014969")]
        [Address(RVA = "0x13AA1F0", Offset = "0x13A8BF0", VA = "0x1813AA1F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014969 token=0x6014969 RVA=0x13AA1F0"); }
        [Token(Token = "0x601496A")]
        [Address(RVA = "0x729CE0", Offset = "0x7286E0", VA = "0x180729CE0")]
        set
        {
            // Reimplemented token=0x0601496A nativeRVA=0x729CE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._netId = value;
        }
    }

    [Token(Token = "0x170035DE")]
    public virtual float CurrentAngle
    {
        [Token(Token = "0x601496B")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0", Slot = "29")]
        get
        {
            // Reimplemented token=0x0601496B nativeRVA=0x8094C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentAngle;
        }
        [Token(Token = "0x601496C")]
        [Address(RVA = "0x13AA250", Offset = "0x13A8C50", VA = "0x1813AA250", Slot = "30")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601496C token=0x601496C RVA=0x13AA250"); }
    }

    [Token(Token = "0x170035DF")]
    public virtual EDoorState DoorState
    {
        [Token(Token = "0x601496D")]
        [Address(RVA = "0xA991A0", Offset = "0xA97BA0", VA = "0x180A991A0", Slot = "31")]
        get
        {
            // Reimplemented token=0x0601496D nativeRVA=0xA991A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._doorState;
        }
        [Token(Token = "0x601496E")]
        [Address(RVA = "0x13AA890", Offset = "0x13A9290", VA = "0x1813AA890", Slot = "32")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601496E token=0x601496E RVA=0x13AA890"); }
    }

    [Token(Token = "0x170035E0")]
    private GameObject EFT_002EInteractive_002EIMapEditable_002EGameObject
    {
        [Token(Token = "0x601496F")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601496F token=0x601496F RVA=0x1229920"); }
    }

    [Token(Token = "0x170035E1")]
    public virtual float AngleSyncForSync
    {
        [Token(Token = "0x6014970")]
        [Address(RVA = "0x13AAAD0", Offset = "0x13A94D0", VA = "0x1813AAAD0", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014970 token=0x6014970 RVA=0x13AAAD0"); }
    }

    [Token(Token = "0x170035E2")]
    public virtual float MaxAllowedAngleDesync
    {
        [Token(Token = "0x6014971")]
        [Address(RVA = "0x13AAAE0", Offset = "0x13A94E0", VA = "0x1813AAAE0", Slot = "34")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014971 token=0x6014971 RVA=0x13AAAE0"); }
    }

    [Token(Token = "0x170035E3")]
    protected virtual bool RequiresServerMotionStart
    {
        [Token(Token = "0x6014972")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "35")]
        get
        {
            // Reimplemented token=0x06014972 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170035E4")]
    public bool IsWaitingServerMotionStart
    {
        [Token(Token = "0x6014973")]
        [Address(RVA = "0x13AAAF0", Offset = "0x13A94F0", VA = "0x1813AAAF0")]
        get
        {
            // Reimplemented token=0x06014973 nativeRVA=0x13AAAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._waitingServerMotionStart;
        }
    }

    [Token(Token = "0x170035E5")]
    public virtual string TypeKey
    {
        [Token(Token = "0x6014974")]
        [Address(RVA = "0x13AAB00", Offset = "0x13A9500", VA = "0x1813AAB00", Slot = "36")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014974 token=0x6014974 RVA=0x13AAB00"); }
    }

    [Token(Token = "0x170035E6")]
    public virtual AnimationCurve ProgressCurve
    {
        [Token(Token = "0x6014975")]
        [Address(RVA = "0x13AAB40", Offset = "0x13A9540", VA = "0x1813AAB40", Slot = "37")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014975 token=0x6014975 RVA=0x13AAB40"); }
    }

    [Token(Token = "0x170035E7")]
    public virtual float LockDistance
    {
        [Token(Token = "0x6014976")]
        [Address(RVA = "0x13AAB70", Offset = "0x13A9570", VA = "0x1813AAB70", Slot = "38")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014976 token=0x6014976 RVA=0x13AAB70"); }
    }

    [Token(Token = "0x170035E8")]
    public Collider Collider
    {
        [Token(Token = "0x6014977")]
        [Address(RVA = "0x809920", Offset = "0x808320", VA = "0x180809920")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014977 nativeRVA=0x809920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Collider__BackingField;
        }
        [Token(Token = "0x6014978")]
        [Address(RVA = "0x809930", Offset = "0x808330", VA = "0x180809930")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014978 token=0x6014978 RVA=0x809930"); }
    }

    [Token(Token = "0x170035E9")]
    public EDoorState FallbackState
    {
        [Token(Token = "0x6014979")]
        [Address(RVA = "0x13AAB80", Offset = "0x13A9580", VA = "0x1813AAB80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014979 nativeRVA=0x13AAB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FallbackState__BackingField;
        }
        [Token(Token = "0x601497A")]
        [Address(RVA = "0x13AAB90", Offset = "0x13A9590", VA = "0x1813AAB90")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0601497A nativeRVA=0x13AAB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FallbackState__BackingField = value;
        }
    }

    [Token(Token = "0x170035EA")]
    public EDoorState InitialDoorState
    {
        [Token(Token = "0x601497B")]
        [Address(RVA = "0x13AABA0", Offset = "0x13A95A0", VA = "0x1813AABA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601497B nativeRVA=0x13AABA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InitialDoorState__BackingField;
        }
        [Token(Token = "0x601497C")]
        [Address(RVA = "0x13AABB0", Offset = "0x13A95B0", VA = "0x1813AABB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601497C nativeRVA=0x13AABB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InitialDoorState__BackingField = value;
        }
    }

    [Token(Token = "0x170035EB")]
    public Transform Handle
    {
        [Token(Token = "0x601497D")]
        [Address(RVA = "0x13AABC0", Offset = "0x13A95C0", VA = "0x1813AABC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601497D token=0x601497D RVA=0x13AABC0"); }
    }

    [Token(Token = "0x170035EC")]
    protected virtual Vector2 OpenSoundVolumeRange
    {
        [Token(Token = "0x601497E")]
        [Address(RVA = "0x13AABF0", Offset = "0x13A95F0", VA = "0x1813AABF0", Slot = "39")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601497E token=0x601497E RVA=0x13AABF0"); }
    }

    [Token(Token = "0x170035ED")]
    protected virtual Vector2 ShutSoundVolumeRange
    {
        [Token(Token = "0x601497F")]
        [Address(RVA = "0x13AAC10", Offset = "0x13A9610", VA = "0x1813AAC10", Slot = "40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601497F token=0x601497F RVA=0x13AAC10"); }
    }

    [Token(Token = "0x170035EE")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x60149C5")]
        [Address(RVA = "0x13B2CC0", Offset = "0x13B16C0", VA = "0x1813B2CC0", Slot = "24")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__200))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149C5 token=0x60149C5 RVA=0x13B2CC0"); }
    }

    [Token(Token = "0x170035EF")]
    public virtual IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x60149C6")]
        [Address(RVA = "0x13B2D10", Offset = "0x13B1710", VA = "0x1813B2D10", Slot = "72")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__202))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149C6 token=0x60149C6 RVA=0x13B2D10"); }
    }

    [Token(Token = "0x170035F0")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x60149C8")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "27")]
        get
        {
            // Reimplemented token=0x060149C8 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170035F1")]
    public GameObject GameObject
    {
        [Token(Token = "0x60149C9")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149C9 token=0x60149C9 RVA=0x1229920"); }
    }

    [Token(Token = "0x1400041E")]
    public event WorldInteractiveObjectInteract OnDoorStateChanged
    {
        [Token(Token = "0x601495F")]
        [Address(RVA = "0x13A9D90", Offset = "0x13A8790", VA = "0x1813A9D90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601495F token=0x601495F RVA=0x13A9D90"); }
        [Token(Token = "0x6014960")]
        [Address(RVA = "0x13A9E80", Offset = "0x13A8880", VA = "0x1813A9E80")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014960 token=0x6014960 RVA=0x13A9E80"); }
    }

    [Token(Token = "0x601495D")]
    [Address(RVA = "0x13A9D50", Offset = "0x13A8750", VA = "0x1813A9D50")]
    public static uint EncodeNetworkAngle(float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601495D token=0x601495D RVA=0x13A9D50");
    }

    [Token(Token = "0x601495E")]
    [Address(RVA = "0x13A9D80", Offset = "0x13A8780", VA = "0x1813A9D80")]
    public static float DecodeNetworkAngle(uint bits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601495E token=0x601495E RVA=0x13A9D80");
    }

    [Token(Token = "0x6014963")]
    [Address(RVA = "0x13AA190", Offset = "0x13A8B90", VA = "0x1813AA190")]
    public int mboitRenderersCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014963 token=0x6014963 RVA=0x13AA190");
    }

    [Token(Token = "0x6014964")]
    [Address(RVA = "0x13AA1B0", Offset = "0x13A8BB0", VA = "0x1813AA1B0")]
    public string mboitRendererId(int idx)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014964 token=0x6014964 RVA=0x13AA1B0");
    }

    [Token(Token = "0x6014980")]
    [Address(RVA = "0x13AAC30", Offset = "0x13A9630", VA = "0x1813AAC30")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014980 token=0x6014980 RVA=0x13AAC30");
    }

    [Token(Token = "0x6014981")]
    [Address(RVA = "0x13AAC60", Offset = "0x13A9660", VA = "0x1813AAC60", Slot = "41")]
    protected virtual void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014981 token=0x6014981 RVA=0x13AAC60");
    }

    [Token(Token = "0x6014982")]
    [Address(RVA = "0x13AAE80", Offset = "0x13A9880", VA = "0x1813AAE80", Slot = "42")]
    public virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014982 token=0x6014982 RVA=0x13AAE80");
    }

    [Token(Token = "0x6014983")]
    [Address(RVA = "0x13AB8E0", Offset = "0x13AA2E0", VA = "0x1813AB8E0")]
    public void Interact(EInteractionType interactionType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014983 token=0x6014983 RVA=0x13AB8E0");
    }

    [Token(Token = "0x6014984")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    protected virtual void DoorStateChanged(EDoorState newState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014984 token=0x6014984 RVA=0x6C2000");
    }

    [Token(Token = "0x6014985")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "44")]
    protected virtual int CalculateInteractionIndex(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014985 token=0x6014985 RVA=0x6C36F0");
    }

    [Token(Token = "0x6014986")]
    [Address(RVA = "0x13AB9C0", Offset = "0x13AA3C0", VA = "0x1813AB9C0", Slot = "14")]
    public override void OnReturnToPool(AssetPoolObject assetPoolObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014986 token=0x6014986 RVA=0x13AB9C0");
    }

    [Token(Token = "0x6014987")]
    [Address(RVA = "0x13ABAE0", Offset = "0x13AA4E0", VA = "0x1813ABAE0", Slot = "45")]
    public virtual GripPose GetClosestGrip(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014987 token=0x6014987 RVA=0x13ABAE0");
    }

    [Token(Token = "0x6014988")]
    [Address(RVA = "0x13ABDB0", Offset = "0x13AA7B0", VA = "0x1813ABDB0", Slot = "46")]
    public virtual Vector3 GetInteractionPosition(Vector3 yourPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014988 token=0x6014988 RVA=0x13ABDB0");
    }

    [Token(Token = "0x6014989")]
    [Address(RVA = "0x13AC740", Offset = "0x13AB140", VA = "0x1813AC740")]
    public bool SetMBOITRenderers(MeshRenderer[] renderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014989 token=0x6014989 RVA=0x13AC740");
    }

    [Token(Token = "0x601498A")]
    [Address(RVA = "0x13ACC50", Offset = "0x13AB650", VA = "0x1813ACC50")]
    private Dictionary<Renderer, MBOITRenderer> GenerateRenderersToMBOITRendererDict(MBOITRenderer[] renderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601498A token=0x601498A RVA=0x13ACC50");
    }

    [Token(Token = "0x601498B")]
    [Address(RVA = "0x13ACE10", Offset = "0x13AB810", VA = "0x1813ACE10")]
    public string GetRendererId(Renderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601498B token=0x601498B RVA=0x13ACE10");
    }

    [Token(Token = "0x601498C")]
    [Address(RVA = "0x13ACF30", Offset = "0x13AB930", VA = "0x1813ACF30")]
    public void LockForInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601498C token=0x601498C RVA=0x13ACF30");
    }

    [Token(Token = "0x601498D")]
    [Address(RVA = "0x13ACF40", Offset = "0x13AB940", VA = "0x1813ACF40")]
    public void LockForInteraction(EDoorState resultState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601498D token=0x601498D RVA=0x13ACF40");
    }

    [Token(Token = "0x601498E")]
    [Address(RVA = "0x13ACF70", Offset = "0x13AB970", VA = "0x1813ACF70")]
    public void LockForInteractionAs(EDoorState lockState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601498E token=0x601498E RVA=0x13ACF70");
    }

    [Token(Token = "0x601498F")]
    [Address(RVA = "0x13AD000", Offset = "0x13ABA00", VA = "0x1813AD000", Slot = "47")]
    public virtual void CancelInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601498F token=0x601498F RVA=0x13AD000");
    }

    [Token(Token = "0x6014990")]
    [Address(RVA = "0x13AD0A0", Offset = "0x13ABAA0", VA = "0x1813AD0A0")]
    public void ForceLockedState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014990 token=0x6014990 RVA=0x13AD0A0");
    }

    [Token(Token = "0x6014991")]
    [Address(RVA = "0x13AD3A0", Offset = "0x13ABDA0", VA = "0x1813AD3A0", Slot = "48")]
    public virtual void ResetToInitialState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014991 token=0x6014991 RVA=0x13AD3A0");
    }

    [Token(Token = "0x6014992")]
    [Address(RVA = "0x13AD400", Offset = "0x13ABE00", VA = "0x1813AD400", Slot = "49")]
    public virtual void SetInitialSyncState(InteractiveObjectStatusInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014992 token=0x6014992 RVA=0x13AD400");
    }

    [Token(Token = "0x6014993")]
    [Address(RVA = "0x13AD4E0", Offset = "0x13ABEE0", VA = "0x1813AD4E0", Slot = "50")]
    public virtual void SyncInteractState(InteractiveObjectStatusInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014993 token=0x6014993 RVA=0x13AD4E0");
    }

    [Token(Token = "0x6014994")]
    [Address(RVA = "0x13ADAC0", Offset = "0x13AC4C0", VA = "0x1813ADAC0", Slot = "51")]
    protected virtual float GetSyncResultAngle(EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014994 token=0x6014994 RVA=0x13ADAC0");
    }

    [Token(Token = "0x6014995")]
    [Address(RVA = "0x13ADAE0", Offset = "0x13AC4E0", VA = "0x1813ADAE0")]
    private bool LocalMotionLeadsTo(EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014995 token=0x6014995 RVA=0x13ADAE0");
    }

    [Token(Token = "0x6014996")]
    [Address(RVA = "0x13ADB60", Offset = "0x13AC560", VA = "0x1813ADB60")]
    private bool CurrentAngleInNormalSyncRange(float syncAngle, EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014996 token=0x6014996 RVA=0x13ADB60");
    }

    [Token(Token = "0x6014997")]
    [Address(RVA = "0x13ADD20", Offset = "0x13AC720", VA = "0x1813ADD20")]
    protected void WaitForServerMotionStart(EDoorState state, float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014997 token=0x6014997 RVA=0x13ADD20");
    }

    [Token(Token = "0x6014998")]
    [Address(RVA = "0x13ADE80", Offset = "0x13AC880", VA = "0x1813ADE80")]
    protected void CancelServerMotionWait()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014998 token=0x6014998 RVA=0x13ADE80");
    }

    [Token(Token = "0x6014999")]
    [Address(RVA = "0x13ADE90", Offset = "0x13AC890", VA = "0x1813ADE90")]
    protected void StartServerConfirmedMotion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014999 token=0x6014999 RVA=0x13ADE90");
    }

    [Token(Token = "0x601499A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "52")]
    protected virtual void OnServerMotionStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601499A token=0x601499A RVA=0x6C2000");
    }

    [Token(Token = "0x601499B")]
    [Address(RVA = "0x13ADF20", Offset = "0x13AC920", VA = "0x1813ADF20")]
    protected void StartServerMotionConfirmationWait()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601499B token=0x601499B RVA=0x13ADF20");
    }

    [Token(Token = "0x601499C")]
    [Address(RVA = "0x13AE050", Offset = "0x13ACA50", VA = "0x1813AE050")]
    [IteratorStateMachine(typeof(_003CWaitForServerMotionConfirmation_003Ed__158))]
    private IEnumerator WaitForServerMotionConfirmation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601499C token=0x601499C RVA=0x13AE050");
    }

    [Token(Token = "0x601499D")]
    [Address(RVA = "0x13AE0F0", Offset = "0x13ACAF0", VA = "0x1813AE0F0")]
    private void RollbackUnconfirmedInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601499D token=0x601499D RVA=0x13AE0F0");
    }

    [Token(Token = "0x601499E")]
    [Address(RVA = "0x13AE470", Offset = "0x13ACE70", VA = "0x1813AE470", Slot = "53")]
    protected virtual bool CanStartInteraction(EDoorState state, bool logFalse = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601499E token=0x601499E RVA=0x13AE470");
    }

    [Token(Token = "0x601499F")]
    [Address(RVA = "0x13AE520", Offset = "0x13ACF20", VA = "0x1813AE520")]
    protected void SetDoorState(EDoorState state, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601499F token=0x601499F RVA=0x13AE520");
    }

    [Token(Token = "0x60149A0")]
    [Address(RVA = "0x13AE890", Offset = "0x13AD290", VA = "0x1813AE890")]
    private void PushTriggers(EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A0 token=0x60149A0 RVA=0x13AE890");
    }

    [Token(Token = "0x60149A1")]
    [Address(RVA = "0x13AE9F0", Offset = "0x13AD3F0", VA = "0x1813AE9F0", Slot = "54")]
    protected virtual void InitializeSmoothOpenInteraction(EDoorState state, bool confirmed = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A1 token=0x60149A1 RVA=0x13AE9F0");
    }

    [Token(Token = "0x60149A2")]
    [Address(RVA = "0x13AEAC0", Offset = "0x13AD4C0", VA = "0x1813AEAC0", Slot = "55")]
    public virtual void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A2 token=0x60149A2 RVA=0x13AEAC0");
    }

    [Token(Token = "0x60149A3")]
    [Address(RVA = "0x13AEB60", Offset = "0x13AD560", VA = "0x1813AEB60")]
    public Quaternion GetDoorRotation(float currentAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A3 token=0x60149A3 RVA=0x13AEB60");
    }

    [Token(Token = "0x60149A4")]
    [Address(RVA = "0x13AEC40", Offset = "0x13AD640", VA = "0x1813AEC40")]
    public static Vector3 GetRotationAxis(EDoorAxis doorAxis, Transform objectTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A4 token=0x60149A4 RVA=0x13AEC40");
    }

    [Token(Token = "0x60149A5")]
    [Address(RVA = "0x13AEEC0", Offset = "0x13AD8C0", VA = "0x1813AEEC0")]
    protected void PlaySound(EDoorState state, float volume = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A5 token=0x60149A5 RVA=0x13AEEC0");
    }

    [Token(Token = "0x60149A6")]
    [Address(RVA = "0x13AF270", Offset = "0x13ADC70", VA = "0x1813AF270", Slot = "56")]
    [IteratorStateMachine(typeof(_003CSmoothDoorOpenCoroutine_003Ed__168))]
    protected virtual IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A6 token=0x60149A6 RVA=0x13AF270");
    }

    [Token(Token = "0x60149A7")]
    [Address(RVA = "0x13AF330", Offset = "0x13ADD30", VA = "0x1813AF330")]
    protected void PlayShut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A7 token=0x60149A7 RVA=0x13AF330");
    }

    [Token(Token = "0x60149A8")]
    [Address(RVA = "0x13AF650", Offset = "0x13AE050", VA = "0x1813AF650", Slot = "57")]
    public virtual float GetAngle(EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A8 token=0x60149A8 RVA=0x13AF650");
    }

    [Token(Token = "0x60149A9")]
    [Address(RVA = "0x13AF690", Offset = "0x13AE090", VA = "0x1813AF690")]
    public float GetInitAngle(EDoorState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149A9 token=0x60149A9 RVA=0x13AF690");
    }

    [Token(Token = "0x60149AA")]
    [Address(RVA = "0x13AF6C0", Offset = "0x13AE0C0", VA = "0x1813AF6C0", Slot = "19")]
    public override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149AA token=0x60149AA RVA=0x13AF6C0");
    }

    [Token(Token = "0x60149AB")]
    [Address(RVA = "0x13B0650", Offset = "0x13AF050", VA = "0x1813B0650", Slot = "58")]
    public virtual InteractionParameters GetInteractionParameters(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149AB token=0x60149AB RVA=0x13B0650");
    }

    [Token(Token = "0x60149AC")]
    [Address(RVA = "0x8098C0", Offset = "0x8082C0", VA = "0x1808098C0", Slot = "59")]
    public virtual void SetUser(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149AC token=0x60149AC RVA=0x8098C0");
    }

    [Token(Token = "0x60149AD")]
    [Address(RVA = "0x13B07F0", Offset = "0x13AF1F0", VA = "0x1813B07F0", Slot = "60")]
    public virtual void Interact(InteractionResult interactionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149AD token=0x60149AD RVA=0x13B07F0");
    }

    [Token(Token = "0x60149AE")]
    [Address(RVA = "0x13B0980", Offset = "0x13AF380", VA = "0x1813B0980")]
    protected void Lock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149AE token=0x60149AE RVA=0x13B0980");
    }

    [Token(Token = "0x60149AF")]
    [Address(RVA = "0x13B0A10", Offset = "0x13AF410", VA = "0x1813B0A10", Slot = "61")]
    protected virtual void Seal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149AF token=0x60149AF RVA=0x13B0A10");
    }

    [Token(Token = "0x60149B0")]
    [Address(RVA = "0x13B0AA0", Offset = "0x13AF4A0", VA = "0x1813B0AA0", Slot = "62")]
    protected virtual void Unseal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B0 token=0x60149B0 RVA=0x13B0AA0");
    }

    [Token(Token = "0x60149B1")]
    [Address(RVA = "0x13B0B30", Offset = "0x13AF530", VA = "0x1813B0B30")]
    protected void Unlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B1 token=0x60149B1 RVA=0x13B0B30");
    }

    [Token(Token = "0x60149B2")]
    [Address(RVA = "0x13B0C50", Offset = "0x13AF650", VA = "0x1813B0C50")]
    [IteratorStateMachine(typeof(_003CUnlockCoroutineWrapper_003Ed__180))]
    private IEnumerator UnlockCoroutineWrapper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B2 token=0x60149B2 RVA=0x13B0C50");
    }

    [Token(Token = "0x60149B3")]
    [Address(RVA = "0xF6C0C0", Offset = "0xF6AAC0", VA = "0x180F6C0C0")]
    private void StopUnlockCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B3 token=0x60149B3 RVA=0xF6C0C0");
    }

    [Token(Token = "0x60149B4")]
    [Address(RVA = "0x13B0CF0", Offset = "0x13AF6F0", VA = "0x1813B0CF0", Slot = "63")]
    public virtual void PlayObservedUnlock(bool succeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B4 token=0x60149B4 RVA=0x13B0CF0");
    }

    [Token(Token = "0x60149B5")]
    [Address(RVA = "0x13B0EA0", Offset = "0x13AF8A0", VA = "0x1813B0EA0", Slot = "64")]
    [IteratorStateMachine(typeof(_003CUnlockCoroutine_003Ed__183))]
    protected virtual IEnumerator UnlockCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B5 token=0x60149B5 RVA=0x13B0EA0");
    }

    [Token(Token = "0x60149B6")]
    [Address(RVA = "0x13B0F40", Offset = "0x13AF940", VA = "0x1813B0F40", Slot = "65")]
    protected virtual void Open()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B6 token=0x60149B6 RVA=0x13B0F40");
    }

    [Token(Token = "0x60149B7")]
    [Address(RVA = "0x13B0F50", Offset = "0x13AF950", VA = "0x1813B0F50")]
    protected void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B7 token=0x60149B7 RVA=0x13B0F50");
    }

    [Token(Token = "0x60149B8")]
    [Address(RVA = "0x13B0F60", Offset = "0x13AF960", VA = "0x1813B0F60")]
    public void ForceCloseLocalDoor(bool playSound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B8 token=0x60149B8 RVA=0x13B0F60");
    }

    [Token(Token = "0x60149B9")]
    [Address(RVA = "0x13B0FA0", Offset = "0x13AF9A0", VA = "0x1813B0FA0", Slot = "66")]
    public virtual Vector3 GetViewDirection(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149B9 token=0x60149B9 RVA=0x13B0FA0");
    }

    [Token(Token = "0x60149BA")]
    [Address(RVA = "0x13B14F0", Offset = "0x13AFEF0", VA = "0x1813B14F0")]
    public void SetFromStatusInfo(InteractiveObjectStatusInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149BA token=0x60149BA RVA=0x13B14F0");
    }

    [Token(Token = "0x60149BB")]
    [Address(RVA = "0x13B1500", Offset = "0x13AFF00", VA = "0x1813B1500")]
    public bool IsInteractionSuitsCurrentState(EInteractionType interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149BB token=0x60149BB RVA=0x13B1500");
    }

    [Token(Token = "0x60149BC")]
    [Address(RVA = "0x13B1590", Offset = "0x13AFF90", VA = "0x1813B1590", Slot = "67")]
    public virtual InteractiveObjectStatusInfo GetStatusInfo(bool solidState = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149BC token=0x60149BC RVA=0x13B1590");
    }

    [Token(Token = "0x60149BD")]
    [Address(RVA = "0x13B1750", Offset = "0x13B0150", VA = "0x1813B1750", Slot = "68")]
    public virtual Option<UnlockResult> UnlockOperation(KeyComponent key, Player player, WorldInteractiveObject wio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149BD token=0x60149BD RVA=0x13B1750");
    }

    [Token(Token = "0x60149BE")]
    [Address(RVA = "0x13B1F60", Offset = "0x13B0960", VA = "0x1813B1F60")]
    protected AudioHandle PlaySoundAtPoint(
        Vector3 position,
        AudioClip clip,
        BetterAudio.AudioSourceGroupType groupType,
        int rolloff,
        float volume,
        bool loop = false,
        bool useSpreadCurve = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149BE token=0x60149BE RVA=0x13B1F60");
    }

    [Token(Token = "0x60149BF")]
    [Address(RVA = "0x13B22F0", Offset = "0x13B0CF0", VA = "0x1813B22F0")]
    protected float GetSqrDistanceToMyPlayer(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149BF token=0x60149BF RVA=0x13B22F0");
    }

    [Token(Token = "0x60149C0")]
    [Address(RVA = "0x13B24E0", Offset = "0x13B0EE0", VA = "0x1813B24E0", Slot = "69")]
    protected virtual void ProcessOcclusion(BetterSource source, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149C0 token=0x60149C0 RVA=0x13B24E0");
    }

    [Token(Token = "0x60149C1")]
    [Address(RVA = "0x13B25A0", Offset = "0x13B0FA0", VA = "0x1813B25A0")]
    protected EOcclusionTest GetSoundOcclusionTest(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149C1 token=0x60149C1 RVA=0x13B25A0");
    }

    [Token(Token = "0x60149C2")]
    [Address(RVA = "0x13B2730", Offset = "0x13B1130", VA = "0x1813B2730", Slot = "70")]
    protected virtual Vector3 GetSoundPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149C2 token=0x60149C2 RVA=0x13B2730");
    }

    [Token(Token = "0x60149C3")]
    [Address(RVA = "0x13B28F0", Offset = "0x13B12F0", VA = "0x1813B28F0")]
    protected Vector3 GetSoundOcclusionOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149C3 token=0x60149C3 RVA=0x13B28F0");
    }

    [Token(Token = "0x60149C4")]
    [Address(RVA = "0x13B2A30", Offset = "0x13B1430", VA = "0x1813B2A30", Slot = "71")]
    protected virtual void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149C4 token=0x60149C4 RVA=0x13B2A30");
    }

    [Token(Token = "0x60149C7")]
    [Address(RVA = "0x13B2DC0", Offset = "0x13B17C0", VA = "0x1813B2DC0", Slot = "73")]
    public virtual bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149C7 token=0x60149C7 RVA=0x13B2DC0");
    }

    [Token(Token = "0x60149CA")]
    [Address(RVA = "0x13B3120", Offset = "0x13B1B20", VA = "0x1813B3120")]
    public WorldInteractiveObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060149CA token=0x60149CA RVA=0x13B3120");
    }
}
