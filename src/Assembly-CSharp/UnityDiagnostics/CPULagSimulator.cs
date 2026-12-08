// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityDiagnostics;

[Token(Token = "0x200140E")]
public class CPULagSimulator : MonoBehaviour
{
    [Token(Token = "0x200140F")]
    public enum ELoadType
    {
        [Token(Token = "0x4007A29")]
        Calculation,

        [Token(Token = "0x4007A2A")]
        ThreadSleep,
    }

    [Serializable]
    [Token(Token = "0x2001410")]
    public class LagSimulator
    {
        [Token(Token = "0x4007A2B")]
        public const int MIN_LAG = 0;

        [Token(Token = "0x4007A2C")]
        public const int MAX_LAG = 5000;

        [Token(Token = "0x4007A2D")]
        [FieldOffset(Offset = "0x10")]
        private readonly Stopwatch _stopwatch;

        [Token(Token = "0x4007A2E")]
        [FieldOffset(Offset = "0x18")]
        public bool Enabled;

        [Token(Token = "0x4007A2F")]
        [FieldOffset(Offset = "0x20")]
        public TimeMeasurer TimeMesurer;

        [Token(Token = "0x4007A30")]
        [FieldOffset(Offset = "0x28")]
        public KeyCode ToggleGameKey;

        [Token(Token = "0x4007A31")]
        [FieldOffset(Offset = "0x2C")]
        [Range(0f, 5000f)]
        public int FramesBetweenSpikes;

        [Token(Token = "0x4007A32")]
        [FieldOffset(Offset = "0x30")]
        [Range(0f, 5000f)]
        public int LagDispersion;

        [Token(Token = "0x4007A33")]
        [FieldOffset(Offset = "0x34")]
        [Range(0f, 5000f)]
        public int ConstantLagMS;

        [Token(Token = "0x4007A34")]
        [FieldOffset(Offset = "0x38")]
        [CompilerGenerated]
        private int LastLag__BackingField;

        [Token(Token = "0x4007A35")]
        [FieldOffset(Offset = "0x3C")]
        public ELoadType LoadType;

        [Token(Token = "0x4007A36")]
        [FieldOffset(Offset = "0x40")]
        private int _lastLagFrame;

        [Token(Token = "0x17001329")]
        public int LastLag
        {
            [Token(Token = "0x600826C")]
            [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600826C nativeRVA=0x871A70.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.LastLag__BackingField;
            }
            [Token(Token = "0x600826D")]
            [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x0600826D nativeRVA=0x7C4DB0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.LastLag__BackingField = value;
            }
        }

        [Token(Token = "0x600826E")]
        [Address(RVA = "0x23501C0", Offset = "0x234EBC0", VA = "0x1823501C0")]
        public void MakeLag()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600826E token=0x600826E RVA=0x23501C0");
        }

        [Token(Token = "0x600826F")]
        [Address(RVA = "0x23503F0", Offset = "0x234EDF0", VA = "0x1823503F0")]
        private void CPURealLoad(long ms)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600826F token=0x600826F RVA=0x23503F0");
        }

        [Token(Token = "0x6008270")]
        [Address(RVA = "0x23505D0", Offset = "0x234EFD0", VA = "0x1823505D0")]
        private bool IsEnabled()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008270 token=0x6008270 RVA=0x23505D0");
        }

        [Token(Token = "0x6008271")]
        [Address(RVA = "0x2350640", Offset = "0x234F040", VA = "0x182350640")]
        public void CheckToggleInput()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008271 token=0x6008271 RVA=0x2350640");
        }

        [Token(Token = "0x6008272")]
        [Address(RVA = "0x23506B0", Offset = "0x234F0B0", VA = "0x1823506B0")]
        public LagSimulator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008272 token=0x6008272 RVA=0x23506B0");
        }
    }

    [Token(Token = "0x4007A25")]
    [FieldOffset(Offset = "0x20")]
    private GUIStyle _boldTextStyle;

    [Token(Token = "0x4007A26")]
    [FieldOffset(Offset = "0x28")]
    public LagSimulator FixedUpdateLagSimulator;

    [Token(Token = "0x4007A27")]
    [FieldOffset(Offset = "0x30")]
    public LagSimulator UpdateLagSimulator;

    [Token(Token = "0x6008262")]
    [Address(RVA = "0x234F250", Offset = "0x234DC50", VA = "0x18234F250")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008262 token=0x6008262 RVA=0x234F250");
    }

    [Token(Token = "0x6008263")]
    [Address(RVA = "0x234F4A0", Offset = "0x234DEA0", VA = "0x18234F4A0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008263 token=0x6008263 RVA=0x234F4A0");
    }

    [Token(Token = "0x6008264")]
    [Address(RVA = "0x234F710", Offset = "0x234E110", VA = "0x18234F710")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008264 token=0x6008264 RVA=0x234F710");
    }

    [Token(Token = "0x6008265")]
    [Address(RVA = "0x234F760", Offset = "0x234E160", VA = "0x18234F760")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008265 token=0x6008265 RVA=0x234F760");
    }

    [Token(Token = "0x6008266")]
    [Address(RVA = "0x234F780", Offset = "0x234E180", VA = "0x18234F780")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008266 token=0x6008266 RVA=0x234F780");
    }

    [Token(Token = "0x6008267")]
    [Address(RVA = "0x234FE50", Offset = "0x234E850", VA = "0x18234FE50")]
    private bool HasEnabledLagSimulators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008267 token=0x6008267 RVA=0x234FE50");
    }

    [Token(Token = "0x6008268")]
    [Address(RVA = "0x234FE90", Offset = "0x234E890", VA = "0x18234FE90")]
    private void DrawLabel(string info, Color color, Rect rect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008268 token=0x6008268 RVA=0x234FE90");
    }

    [Token(Token = "0x6008269")]
    [Address(RVA = "0x234FFB0", Offset = "0x234E9B0", VA = "0x18234FFB0")]
    public static CPULagSimulator Add()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008269 token=0x6008269 RVA=0x234FFB0");
    }

    [Token(Token = "0x600826A")]
    [Address(RVA = "0x234FFF0", Offset = "0x234E9F0", VA = "0x18234FFF0")]
    public static void Remove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600826A token=0x600826A RVA=0x234FFF0");
    }

    [Token(Token = "0x600826B")]
    [Address(RVA = "0x2350030", Offset = "0x234EA30", VA = "0x182350030")]
    public CPULagSimulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600826B token=0x600826B RVA=0x2350030");
    }
}
