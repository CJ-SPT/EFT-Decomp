// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C97")]
public class UIJittingStabilizer : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2003C98")]
    public class JittedUiElement
    {
        [Token(Token = "0x401391F")]
        [FieldOffset(Offset = "0x10")]
        public GameObject GameObjectCached;

        [Token(Token = "0x4013920")]
        [FieldOffset(Offset = "0x18")]
        public RectTransform RectTransformCached;

        [Token(Token = "0x4013921")]
        [FieldOffset(Offset = "0x20")]
        public Vector2 LastFramePosition;

        [Token(Token = "0x4013922")]
        [FieldOffset(Offset = "0x28")]
        public bool Stabilize;

        [Token(Token = "0x4013923")]
        [FieldOffset(Offset = "0x29")]
        public bool IsJitted;

        [Token(Token = "0x60170A8")]
        [Address(RVA = "0x1759900", Offset = "0x1758300", VA = "0x181759900")]
        public JittedUiElement(RectTransform rectTransform)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A8 token=0x60170A8 RVA=0x1759900");
        }

        [Token(Token = "0x60170A9")]
        [Address(RVA = "0x1759A00", Offset = "0x1758400", VA = "0x181759A00")]
        public void UpdatePosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A9 token=0x60170A9 RVA=0x1759A00");
        }
    }

    [Token(Token = "0x2003C99")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4013924")]
        [FieldOffset(Offset = "0x10")]
        public Transform thisTransform;

        [Token(Token = "0x4013925")]
        [FieldOffset(Offset = "0x18")]
        public Func<RectTransform, bool> _003C_003E9__0;

        [Token(Token = "0x60170AA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170AA token=0x60170AA RVA=0x6C2000");
        }

        [Token(Token = "0x60170AB")]
        [Address(RVA = "0x1759C00", Offset = "0x1758600", VA = "0x181759C00")]
        internal bool _003CStart_003Eb__0(RectTransform t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170AB token=0x60170AB RVA=0x1759C00");
        }
    }

    [Token(Token = "0x2003C9A")]
    [CompilerGenerated]
    private sealed class _003CAntiJitter_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4013926")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4013927")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4013928")]
        [FieldOffset(Offset = "0x20")]
        public UIJittingStabilizer _003C_003E4__this;

        [Token(Token = "0x17003A8E")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x60170AF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170AF token=0x60170AF RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003A8F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60170B1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170B1 token=0x60170B1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60170AC")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CAntiJitter_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170AC token=0x60170AC RVA=0x6C2010");
        }

        [Token(Token = "0x60170AD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170AD token=0x60170AD RVA=0x6C2000");
        }

        [Token(Token = "0x60170AE")]
        [Address(RVA = "0x1759D50", Offset = "0x1758750", VA = "0x181759D50", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170AE token=0x60170AE RVA=0x1759D50");
        }

        [Token(Token = "0x60170B0")]
        [Address(RVA = "0x175A110", Offset = "0x1758B10", VA = "0x18175A110", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170B0 token=0x60170B0 RVA=0x175A110");
        }
    }

    [Token(Token = "0x4013919")]
    [FieldOffset(Offset = "0x0")]
    public static float MinDeltaDistance;

    [Token(Token = "0x401391A")]
    [FieldOffset(Offset = "0x20")]
    public ScrollRect ScrollRectCached;

    [Token(Token = "0x401391B")]
    [FieldOffset(Offset = "0x28")]
    public List<JittedUiElement> ControlledElements;

    [Token(Token = "0x401391C")]
    [FieldOffset(Offset = "0x30")]
    private ScrollRect.MovementType _movementTypeCached;

    [Token(Token = "0x401391D")]
    [FieldOffset(Offset = "0x34")]
    private bool _somethingJitted;

    [Token(Token = "0x401391E")]
    [FieldOffset(Offset = "0x38")]
    private float _nextValidationTime;

    [Token(Token = "0x601709E")]
    [Address(RVA = "0x1758D40", Offset = "0x1757740", VA = "0x181758D40")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601709E token=0x601709E RVA=0x1758D40");
    }

    [Token(Token = "0x601709F")]
    [Address(RVA = "0x1759350", Offset = "0x1757D50", VA = "0x181759350")]
    private void OnScrollValueChanged(Vector2 arg0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601709F token=0x601709F RVA=0x1759350");
    }

    [Token(Token = "0x60170A0")]
    [Address(RVA = "0x1759470", Offset = "0x1757E70", VA = "0x181759470")]
    private void SetNextValidationTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A0 token=0x60170A0 RVA=0x1759470");
    }

    [Token(Token = "0x60170A1")]
    [Address(RVA = "0x17594D0", Offset = "0x1757ED0", VA = "0x1817594D0")]
    private bool CanChangeMovementType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A1 token=0x60170A1 RVA=0x17594D0");
    }

    [Token(Token = "0x60170A2")]
    [Address(RVA = "0x1759530", Offset = "0x1757F30", VA = "0x181759530")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A2 token=0x60170A2 RVA=0x1759530");
    }

    [Token(Token = "0x60170A3")]
    [Address(RVA = "0xE86D40", Offset = "0xE85740", VA = "0x180E86D40")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A3 token=0x60170A3 RVA=0xE86D40");
    }

    [Token(Token = "0x60170A4")]
    [Address(RVA = "0x17595E0", Offset = "0x1757FE0", VA = "0x1817595E0")]
    [IteratorStateMachine(typeof(_003CAntiJitter_003Ed__13))]
    private IEnumerator AntiJitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A4 token=0x60170A4 RVA=0x17595E0");
    }

    [Token(Token = "0x60170A5")]
    [Address(RVA = "0x1759680", Offset = "0x1758080", VA = "0x181759680")]
    private bool ScrollsInRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A5 token=0x60170A5 RVA=0x1759680");
    }

    [Token(Token = "0x60170A6")]
    [Address(RVA = "0x17597C0", Offset = "0x17581C0", VA = "0x1817597C0")]
    public UIJittingStabilizer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A6 token=0x60170A6 RVA=0x17597C0");
    }

    [Token(Token = "0x60170A7")]
    [Address(RVA = "0x17598C0", Offset = "0x17582C0", VA = "0x1817598C0")]
    static UIJittingStabilizer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170A7 token=0x60170A7 RVA=0x17598C0");
    }
}
