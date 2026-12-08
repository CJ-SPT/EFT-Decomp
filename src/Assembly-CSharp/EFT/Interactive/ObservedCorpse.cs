// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035F7")]
public class ObservedCorpse : Corpse
{
    [Token(Token = "0x20035F8")]
    private struct CorpseSnapshot : Snapshot
    {
        [Token(Token = "0x4011480")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private double remoteTime__BackingField;

        [Token(Token = "0x4011481")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private double localTime__BackingField;

        [Token(Token = "0x4011482")]
        [FieldOffset(Offset = "0x10")]
        public CorpseTransformSyncs TransformSyncs;

        [Token(Token = "0x4011483")]
        [FieldOffset(Offset = "0x160")]
        public bool Done;

        [Token(Token = "0x17003642")]
        public double remoteTime
        {
            [Token(Token = "0x6014B59")]
            [Address(RVA = "0xF3F1D0", Offset = "0xF3DBD0", VA = "0x180F3F1D0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B59 token=0x6014B59 RVA=0xF3F1D0");
            }
            [Token(Token = "0x6014B5A")]
            [Address(RVA = "0xF3F1E0", Offset = "0xF3DBE0", VA = "0x180F3F1E0", Slot = "5")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B5A token=0x6014B5A RVA=0xF3F1E0"); }
        }

        [Token(Token = "0x17003643")]
        public double localTime
        {
            [Token(Token = "0x6014B5B")]
            [Address(RVA = "0xF3F1F0", Offset = "0xF3DBF0", VA = "0x180F3F1F0", Slot = "6")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B5B token=0x6014B5B RVA=0xF3F1F0");
            }
            [Token(Token = "0x6014B5C")]
            [Address(RVA = "0xF3F200", Offset = "0xF3DC00", VA = "0x180F3F200", Slot = "7")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B5C token=0x6014B5C RVA=0xF3F200"); }
        }

        [Token(Token = "0x6014B5D")]
        [Address(RVA = "0x13CFDC0", Offset = "0x13CE7C0", VA = "0x1813CFDC0")]
        public static CorpseSnapshot FromPacket(CorpseSyncPacket packet, float remoteTime, float localTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B5D token=0x6014B5D RVA=0x13CFDC0");
        }

        [Token(Token = "0x6014B5E")]
        [Address(RVA = "0x13CFFE0", Offset = "0x13CE9E0", VA = "0x1813CFFE0")]
        public static CorpseSnapshot Interpolate(CorpseSnapshot from, CorpseSnapshot to, float t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B5E token=0x6014B5E RVA=0x13CFFE0");
        }
    }

    [Token(Token = "0x4011467")]
    private const int SERVER_FRAMERATE = 30;

    [Token(Token = "0x4011468")]
    private const float DONE_SNAP_THRESHOLD = 0.25f;

    [Token(Token = "0x4011469")]
    private const float PACKET_STARVE_TIMEOUT = 2f;

    [Token(Token = "0x401146A")]
    private const float SETTLE_SPEED = 1.5f;

    [Token(Token = "0x401146B")]
    private const float SETTLE_MIN_DURATION = 0.05f;

    [Token(Token = "0x401146C")]
    private const float SETTLE_MAX_DURATION = 0.35f;

    [Token(Token = "0x401146D")]
    private const float BUFFER_FILL_TIMESCALE = 0.5f;

    [Token(Token = "0x401146E")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Func<CorpseSnapshot, CorpseSnapshot, float, CorpseSnapshot> InterpolateSnapshot;

    [Token(Token = "0x401146F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly SnapshotInterpolator.SnapshotInterpolatorOptions InterpolatorOptions;

    [Token(Token = "0x4011470")]
    [FieldOffset(Offset = "0x1A0")]
    private Transform _rightPalm;

    [Token(Token = "0x4011471")]
    [FieldOffset(Offset = "0x1A8")]
    private bool _isDone;

    [Token(Token = "0x4011472")]
    [FieldOffset(Offset = "0x1A9")]
    private bool _doneByPacketLoss;

    [Token(Token = "0x4011473")]
    [FieldOffset(Offset = "0x1AA")]
    private bool _isStill;

    [Token(Token = "0x4011474")]
    [FieldOffset(Offset = "0x1AB")]
    private bool _forceTransformSyncOnDone;

    [Token(Token = "0x4011475")]
    [FieldOffset(Offset = "0x1AC")]
    private bool _networkAuthority;

    [Token(Token = "0x4011476")]
    [FieldOffset(Offset = "0x1AD")]
    private bool _bufferReady;

    [Token(Token = "0x4011477")]
    [FieldOffset(Offset = "0x1B0")]
    private float _lastPacketTime;

    [Token(Token = "0x4011478")]
    [FieldOffset(Offset = "0x1B8")]
    private SnapshotInterpolator<CorpseSnapshot> _interpolator;

    [Token(Token = "0x4011479")]
    [FieldOffset(Offset = "0x1C0")]
    private bool _hasAppliedSyncs;

    [Token(Token = "0x401147A")]
    [FieldOffset(Offset = "0x1C4")]
    private CorpseTransformSyncs _appliedSyncs;

    [Token(Token = "0x401147B")]
    [FieldOffset(Offset = "0x314")]
    private bool _isSettling;

    [Token(Token = "0x401147C")]
    [FieldOffset(Offset = "0x318")]
    private float _settleTime;

    [Token(Token = "0x401147D")]
    [FieldOffset(Offset = "0x31C")]
    private float _settleDuration;

    [Token(Token = "0x401147E")]
    [FieldOffset(Offset = "0x320")]
    private CorpseTransformSyncs _settleFrom;

    [Token(Token = "0x401147F")]
    [FieldOffset(Offset = "0x470")]
    private CorpseTransformSyncs _settleTo;

    [Token(Token = "0x1700363F")]
    public bool IsDone
    {
        [Token(Token = "0x6014B40")]
        [Address(RVA = "0xFCA3C0", Offset = "0xFC8DC0", VA = "0x180FCA3C0")]
        get
        {
            // Reimplemented token=0x06014B40 nativeRVA=0xFCA3C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isDone;
        }
    }

    [Token(Token = "0x17003640")]
    public override float PhysicsQuality
    {
        [Token(Token = "0x6014B55")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B55 token=0x6014B55 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x17003641")]
    protected override CollisionDetectionMode CollisionDetectionMode
    {
        [Token(Token = "0x6014B56")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B56 token=0x6014B56 RVA=0xB5B000"); }
    }

    [Token(Token = "0x6014B41")]
    [Address(RVA = "0x13CD3C0", Offset = "0x13CBDC0", VA = "0x1813CD3C0", Slot = "34")]
    protected override bool CheckCorpseIsStill(bool sleeping, float timePass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B41 token=0x6014B41 RVA=0x13CD3C0");
    }

    [Token(Token = "0x6014B42")]
    [Address(RVA = "0x13CD3F0", Offset = "0x13CBDF0", VA = "0x1813CD3F0")]
    public void ClearWeaponInHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B42 token=0x6014B42 RVA=0x13CD3F0");
    }

    [Token(Token = "0x6014B43")]
    [Address(RVA = "0x760DB0", Offset = "0x75F7B0", VA = "0x180760DB0")]
    public void SetSpecificSettings(Transform rightPalm)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B43 token=0x6014B43 RVA=0x760DB0");
    }

    [Token(Token = "0x6014B44")]
    [Address(RVA = "0x13CD4B0", Offset = "0x13CBEB0", VA = "0x1813CD4B0")]
    public void ForceTransformSyncOnDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B44 token=0x6014B44 RVA=0x13CD4B0");
    }

    [Token(Token = "0x6014B45")]
    [Address(RVA = "0x13CD4C0", Offset = "0x13CBEC0", VA = "0x1813CD4C0")]
    public void ApplyNetPacket(CorpseSyncPacket packet, float remoteTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B45 token=0x6014B45 RVA=0x13CD4C0");
    }

    [Token(Token = "0x6014B46")]
    [Address(RVA = "0x13CDF10", Offset = "0x13CC910", VA = "0x1813CDF10", Slot = "32")]
    protected override void OnRagdollCreated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B46 token=0x6014B46 RVA=0x13CDF10");
    }

    [Token(Token = "0x6014B47")]
    [Address(RVA = "0x13CDF30", Offset = "0x13CC930", VA = "0x1813CDF30")]
    private bool ShouldSnapToDone(double doneRemoteTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B47 token=0x6014B47 RVA=0x13CDF30");
    }

    [Token(Token = "0x6014B48")]
    [Address(RVA = "0x13CE210", Offset = "0x13CCC10", VA = "0x1813CE210")]
    private void EnsureInterpolator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B48 token=0x6014B48 RVA=0x13CE210");
    }

    [Token(Token = "0x6014B49")]
    [Address(RVA = "0x13CE4C0", Offset = "0x13CCEC0", VA = "0x1813CE4C0")]
    private void BeginNetworkAuthority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B49 token=0x6014B49 RVA=0x13CE4C0");
    }

    [Token(Token = "0x6014B4A")]
    [Address(RVA = "0x13CE560", Offset = "0x13CCF60", VA = "0x1813CE560")]
    public void ForceStill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B4A token=0x6014B4A RVA=0x13CE560");
    }

    [Token(Token = "0x6014B4B")]
    [Address(RVA = "0x13CE5A0", Offset = "0x13CCFA0", VA = "0x1813CE5A0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B4B token=0x6014B4B RVA=0x13CE5A0");
    }

    [Token(Token = "0x6014B4C")]
    [Address(RVA = "0x13CEB80", Offset = "0x13CD580", VA = "0x1813CEB80")]
    private void ResumeAfterPacketLoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B4C token=0x6014B4C RVA=0x13CEB80");
    }

    [Token(Token = "0x6014B4D")]
    [Address(RVA = "0x13CEBF0", Offset = "0x13CD5F0", VA = "0x1813CEBF0")]
    private bool IsBufferReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B4D token=0x6014B4D RVA=0x13CEBF0");
    }

    [Token(Token = "0x6014B4E")]
    [Address(RVA = "0x13CEDE0", Offset = "0x13CD7E0", VA = "0x1813CEDE0")]
    private void BeginSettle(in CorpseTransformSyncs target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B4E token=0x6014B4E RVA=0x13CEDE0");
    }

    [Token(Token = "0x6014B4F")]
    [Address(RVA = "0x13CF270", Offset = "0x13CDC70", VA = "0x1813CF270")]
    private void UpdateSettle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B4F token=0x6014B4F RVA=0x13CF270");
    }

    [Token(Token = "0x6014B50")]
    [Address(RVA = "0x13CF440", Offset = "0x13CDE40", VA = "0x1813CF440")]
    private static float MaxBoneOffset(in CorpseTransformSyncs from, in CorpseTransformSyncs to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B50 token=0x6014B50 RVA=0x13CF440");
    }

    [Token(Token = "0x6014B51")]
    [Address(RVA = "0x13CF640", Offset = "0x13CE040", VA = "0x1813CF640")]
    private void ApplySnapshot(ref CorpseSnapshot snapshot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B51 token=0x6014B51 RVA=0x13CF640");
    }

    [Token(Token = "0x6014B52")]
    [Address(RVA = "0x13CF650", Offset = "0x13CE050", VA = "0x1813CF650")]
    private void ApplyTransformSyncs(in CorpseTransformSyncs transformSyncs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B52 token=0x6014B52 RVA=0x13CF650");
    }

    [Token(Token = "0x6014B53")]
    [Address(RVA = "0x13CF7B0", Offset = "0x13CE1B0", VA = "0x1813CF7B0")]
    private void CompleteNetworkSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B53 token=0x6014B53 RVA=0x13CF7B0");
    }

    [Token(Token = "0x6014B54")]
    [Address(RVA = "0x13CF850", Offset = "0x13CE250", VA = "0x1813CF850")]
    private void AttachWeaponToPalm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B54 token=0x6014B54 RVA=0x13CF850");
    }

    [Token(Token = "0x6014B57")]
    [Address(RVA = "0x1370F90", Offset = "0x136F990", VA = "0x181370F90")]
    public ObservedCorpse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B57 token=0x6014B57 RVA=0x1370F90");
    }

    [Token(Token = "0x6014B58")]
    [Address(RVA = "0x13CFBF0", Offset = "0x13CE5F0", VA = "0x1813CFBF0")]
    static ObservedCorpse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B58 token=0x6014B58 RVA=0x13CFBF0");
    }
}
