// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003813")]
public sealed class EnvironmentLabCameraAnimator : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2003814")]
    public struct RangeFloat
    {
        [Token(Token = "0x4012078")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float MinValue;

        [Token(Token = "0x4012079")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public float MaxValue;

        [Token(Token = "0x601577F")]
        [Address(RVA = "0x6E30D0", Offset = "0x6E1AD0", VA = "0x1806E30D0")]
        public RangeFloat(float minValue, float maxValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601577F token=0x601577F RVA=0x6E30D0");
        }

        [Token(Token = "0x6015780")]
        [Address(RVA = "0x14E2380", Offset = "0x14E0D80", VA = "0x1814E2380")]
        public float GetRandomValue()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015780 token=0x6015780 RVA=0x14E2380");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003815")]
    [CompilerGenerated]
    private struct _003CCalculateFollowRotation_003Ed__31 : IAsyncStateMachine
    {
        [Token(Token = "0x401207A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401207B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401207C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EnvironmentLabCameraAnimator _003C_003E4__this;

        [Token(Token = "0x401207D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Vector2 _003CscreenCenterPosition_003E5__2;

        [Token(Token = "0x401207E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015781")]
        [Address(RVA = "0x14E23A0", Offset = "0x14E0DA0", VA = "0x1814E23A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015781 token=0x6015781 RVA=0x14E23A0");
        }

        [Token(Token = "0x6015782")]
        [Address(RVA = "0x14E2BF0", Offset = "0x14E15F0", VA = "0x1814E2BF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015782 token=0x6015782 RVA=0x14E2BF0");
        }
    }

    [Token(Token = "0x401205F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Camera _camera;

    [Token(Token = "0x4012060")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform _horizontalJoint;

    [Token(Token = "0x4012061")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Transform _verticalJoint;

    [Token(Token = "0x4012062")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Transform _lens;

    [Token(Token = "0x4012063")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector3 _steadyVerticalPosition;

    [Token(Token = "0x4012064")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _autoDegreesPerSecond;

    [Token(Token = "0x4012065")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    private RangeFloat _autoRotationRate;

    [Token(Token = "0x4012066")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Vector3 _leftHorizontalPosition;

    [Token(Token = "0x4012067")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    [SerializeField]
    private Vector3 _rightHorizontalPosition;

    [Token(Token = "0x4012068")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _followDegreesPerSecond;

    [Token(Token = "0x4012069")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    [SerializeField]
    private float _followDelay;

    [Token(Token = "0x401206A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Vector3 _horizontalFollowDelta;

    [Token(Token = "0x401206B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    [SerializeField]
    private Vector3 _verticalFollowDelta;

    [Token(Token = "0x401206C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private float _lensSpeed;

    [Token(Token = "0x401206D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    [SerializeField]
    private Vector3 _lensClosePosition;

    [Token(Token = "0x401206E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Vector3 _lensFarPosition;

    [Token(Token = "0x401206F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    [SerializeField]
    private float _blinkInterval;

    [Token(Token = "0x4012070")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private GameObject _redLight;

    [Token(Token = "0x4012071")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Stopwatch _autoMoveTimer;

    [Token(Token = "0x4012072")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private float _nextIterationTime;

    [Token(Token = "0x4012073")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
    private Vector3 _steadyHorizontalPosition;

    [Token(Token = "0x4012074")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Vector3 _currentHorizontalFollowDelta;

    [Token(Token = "0x4012075")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xDC")]
    private Vector3 _currentVerticalFollowDelta;

    [Token(Token = "0x4012076")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private Vector3 _lensTargetPosition;

    [Token(Token = "0x4012077")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    private bool _autoRotation;

    [Token(Token = "0x6015778")]
    [Address(RVA = "0x14E0AC0", Offset = "0x14DF4C0", VA = "0x1814E0AC0")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015778 token=0x6015778 RVA=0x14E0AC0");
    }

    [Token(Token = "0x6015779")]
    [Address(RVA = "0x14E0C40", Offset = "0x14DF640", VA = "0x1814E0C40")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015779 token=0x6015779 RVA=0x14E0C40");
    }

    [Token(Token = "0x601577A")]
    [Address(RVA = "0x14E0F10", Offset = "0x14DF910", VA = "0x1814E0F10")]
    private void DoBlink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601577A token=0x601577A RVA=0x14E0F10");
    }

    [Token(Token = "0x601577B")]
    [Address(RVA = "0x14E0FA0", Offset = "0x14DF9A0", VA = "0x1814E0FA0")]
    private void DoRotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601577B token=0x601577B RVA=0x14E0FA0");
    }

    [Token(Token = "0x601577C")]
    [Address(RVA = "0x14E1D70", Offset = "0x14E0770", VA = "0x1814E1D70")]
    private void CalculateAutoRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601577C token=0x601577C RVA=0x14E1D70");
    }

    [Token(Token = "0x601577D")]
    [Address(RVA = "0x14E2150", Offset = "0x14E0B50", VA = "0x1814E2150")]
    [AsyncStateMachine(typeof(_003CCalculateFollowRotation_003Ed__31))]
    private Task CalculateFollowRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601577D token=0x601577D RVA=0x14E2150");
    }

    [Token(Token = "0x601577E")]
    [Address(RVA = "0x14E2300", Offset = "0x14E0D00", VA = "0x1814E2300")]
    public EnvironmentLabCameraAnimator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601577E token=0x601577E RVA=0x14E2300");
    }
}
