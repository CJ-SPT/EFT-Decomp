// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.CameraControl;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.VignetteStructure;
using UnityEngine;

[Token(Token = "0x2000AF6")]
public class FlyingBulletSoundPlayer : BulletSoundPlayer
{
    [Token(Token = "0x2000AF7")]
    [CompilerGenerated]
    private sealed class _003CFrameCoroutine_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004238")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004239")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400423A")]
        [FieldOffset(Offset = "0x20")]
        public FlyingBulletSoundPlayer _003C_003E4__this;

        [Token(Token = "0x400423B")]
        [FieldOffset(Offset = "0x28")]
        public string id;

        [Token(Token = "0x400423C")]
        [FieldOffset(Offset = "0x30")]
        public float magnitude;

        [Token(Token = "0x400423D")]
        [FieldOffset(Offset = "0x34")]
        public Vector3 forward;

        [Token(Token = "0x400423E")]
        [FieldOffset(Offset = "0x40")]
        public Vector3 normal;

        [Token(Token = "0x17000C13")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6004DC5")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC5 token=0x6004DC5 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C14")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004DC7")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC7 token=0x6004DC7 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004DC2")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFrameCoroutine_003Ed__24(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC2 token=0x6004DC2 RVA=0x6C2010");
        }

        [Token(Token = "0x6004DC3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC3 token=0x6004DC3 RVA=0x6C2000");
        }

        [Token(Token = "0x6004DC4")]
        [Address(RVA = "0x1E3E9A0", Offset = "0x1E3D3A0", VA = "0x181E3E9A0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC4 token=0x6004DC4 RVA=0x1E3E9A0");
        }

        [Token(Token = "0x6004DC6")]
        [Address(RVA = "0x1E3EDC0", Offset = "0x1E3D7C0", VA = "0x181E3EDC0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC6 token=0x6004DC6 RVA=0x1E3EDC0");
        }
    }

    [Token(Token = "0x2000AF8")]
    [CompilerGenerated]
    private sealed class _003CFrameCoroutineWithRandomParameters_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400423F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004240")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004241")]
        [FieldOffset(Offset = "0x20")]
        public FlyingBulletSoundPlayer _003C_003E4__this;

        [Token(Token = "0x17000C15")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6004DCB")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DCB token=0x6004DCB RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C16")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004DCD")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DCD token=0x6004DCD RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004DC8")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CFrameCoroutineWithRandomParameters_003Ed__25(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC8 token=0x6004DC8 RVA=0x6C2010");
        }

        [Token(Token = "0x6004DC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC9 token=0x6004DC9 RVA=0x6C2000");
        }

        [Token(Token = "0x6004DCA")]
        [Address(RVA = "0x1E3EE00", Offset = "0x1E3D800", VA = "0x181E3EE00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DCA token=0x6004DCA RVA=0x1E3EE00");
        }

        [Token(Token = "0x6004DCC")]
        [Address(RVA = "0x1E3F190", Offset = "0x1E3DB90", VA = "0x181E3F190", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DCC token=0x6004DCC RVA=0x1E3F190");
        }
    }

    [Token(Token = "0x2000AF9")]
    [CompilerGenerated]
    private sealed class _003CPulseVignetteEffect_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004242")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004243")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4004244")]
        [FieldOffset(Offset = "0x20")]
        public FlyingBulletSoundPlayer _003C_003E4__this;

        [Token(Token = "0x4004245")]
        [FieldOffset(Offset = "0x28")]
        public float coef;

        [Token(Token = "0x4004246")]
        [FieldOffset(Offset = "0x2C")]
        private float _003Cstart_003E5__2;

        [Token(Token = "0x17000C17")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6004DD1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD1 token=0x6004DD1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C18")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6004DD3")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD3 token=0x6004DD3 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6004DCE")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPulseVignetteEffect_003Ed__28(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DCE token=0x6004DCE RVA=0x6C2010");
        }

        [Token(Token = "0x6004DCF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DCF token=0x6004DCF RVA=0x6C2000");
        }

        [Token(Token = "0x6004DD0")]
        [Address(RVA = "0x1E3F1D0", Offset = "0x1E3DBD0", VA = "0x181E3F1D0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD0 token=0x6004DD0 RVA=0x1E3F1D0");
        }

        [Token(Token = "0x6004DD2")]
        [Address(RVA = "0x1E3F490", Offset = "0x1E3DE90", VA = "0x181E3F490", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DD2 token=0x6004DD2 RVA=0x1E3F490");
        }
    }

    [Token(Token = "0x4004227")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioClip[] _sources;

    [Token(Token = "0x4004228")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [MinMaxVec2(0f, 10f, -1f)]
    private Vector2 _minMaxRadius;

    [Token(Token = "0x4004229")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AnimationCurve _vignette;

    [Token(Token = "0x400422A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _vignetteTime;

    [Token(Token = "0x400422B")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _vignetteDelta;

    [Token(Token = "0x400422C")]
    [FieldOffset(Offset = "0x40")]
    private List<BallisticsCalculator> _ballisticCalculators;

    [Token(Token = "0x400422D")]
    [FieldOffset(Offset = "0x48")]
    private Dictionary<string, int> _shotDistances;

    [Token(Token = "0x400422E")]
    [FieldOffset(Offset = "0x50")]
    private string[] _playedShots;

    [Token(Token = "0x400422F")]
    [FieldOffset(Offset = "0x58")]
    private int _shotIndex;

    [Token(Token = "0x4004230")]
    [FieldOffset(Offset = "0x60")]
    private Vignette _vignetteEffect;

    [Token(Token = "0x4004231")]
    [FieldOffset(Offset = "0x68")]
    private float _savedInnerRadius;

    [Token(Token = "0x4004232")]
    [FieldOffset(Offset = "0x70")]
    private IEnumerator _vignettingCoroutine;

    [Token(Token = "0x4004233")]
    [FieldOffset(Offset = "0x78")]
    private Player _player;

    [Token(Token = "0x4004234")]
    [FieldOffset(Offset = "0x80")]
    private Coroutine _frameCoroutine;

    [Token(Token = "0x4004235")]
    [FieldOffset(Offset = "0x88")]
    private float _lastClipPlayingTime;

    [Token(Token = "0x4004236")]
    [FieldOffset(Offset = "0x8C")]
    private bool _isPlayerInitialized;

    [Token(Token = "0x4004237")]
    [FieldOffset(Offset = "0x8D")]
    private bool _isSourcesInit;

    [Token(Token = "0x6004DB3")]
    [Address(RVA = "0x1E3D4C0", Offset = "0x1E3BEC0", VA = "0x181E3D4C0", Slot = "4")]
    public override void Init(Camera camera, PlayerCameraController playerCameraController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB3 token=0x6004DB3 RVA=0x1E3D4C0");
    }

    [Token(Token = "0x6004DB4")]
    [Address(RVA = "0x1E3D6F0", Offset = "0x1E3C0F0", VA = "0x181E3D6F0", Slot = "5")]
    public override void TryShot(Shot shot, Camera camera, string id, int currentIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB4 token=0x6004DB4 RVA=0x1E3D6F0");
    }

    [Token(Token = "0x6004DB5")]
    [Address(RVA = "0x1E3DB10", Offset = "0x1E3C510", VA = "0x181E3DB10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB5 token=0x6004DB5 RVA=0x1E3DB10");
    }

    [Token(Token = "0x6004DB6")]
    [Address(RVA = "0x1E3DD40", Offset = "0x1E3C740", VA = "0x181E3DD40")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB6 token=0x6004DB6 RVA=0x1E3DD40");
    }

    [Token(Token = "0x6004DB7")]
    [Address(RVA = "0x1E3DEE0", Offset = "0x1E3C8E0", VA = "0x181E3DEE0")]
    private void OnSniperZoneShoot(SonicBulletSoundPlayer.SonicInfo obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB7 token=0x6004DB7 RVA=0x1E3DEE0");
    }

    [Token(Token = "0x6004DB8")]
    [Address(RVA = "0x1E3DF90", Offset = "0x1E3C990", VA = "0x181E3DF90")]
    private void PlaySound(Shot shot, Vector3 forward, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB8 token=0x6004DB8 RVA=0x1E3DF90");
    }

    [Token(Token = "0x6004DB9")]
    [Address(RVA = "0x1E3E2A0", Offset = "0x1E3CCA0", VA = "0x181E3E2A0")]
    private void InsertId(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DB9 token=0x6004DB9 RVA=0x1E3E2A0");
    }

    [Token(Token = "0x6004DBA")]
    [Address(RVA = "0x1E3E2E0", Offset = "0x1E3CCE0", VA = "0x181E3E2E0")]
    [IteratorStateMachine(typeof(_003CFrameCoroutine_003Ed__24))]
    private IEnumerator FrameCoroutine(string id, Vector3 forward, Vector3 normal, float magnitude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DBA token=0x6004DBA RVA=0x1E3E2E0");
    }

    [Token(Token = "0x6004DBB")]
    [Address(RVA = "0x1E3E430", Offset = "0x1E3CE30", VA = "0x181E3E430")]
    [IteratorStateMachine(typeof(_003CFrameCoroutineWithRandomParameters_003Ed__25))]
    private IEnumerator FrameCoroutineWithRandomParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DBB token=0x6004DBB RVA=0x1E3E430");
    }

    [Token(Token = "0x6004DBC")]
    [Address(RVA = "0x1E3E4D0", Offset = "0x1E3CED0", VA = "0x181E3E4D0")]
    private void StartVignetteEffect(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DBC token=0x6004DBC RVA=0x1E3E4D0");
    }

    [Token(Token = "0x6004DBD")]
    [Address(RVA = "0x1E3E640", Offset = "0x1E3D040", VA = "0x181E3E640")]
    private void StopVignetteEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DBD token=0x6004DBD RVA=0x1E3E640");
    }

    [Token(Token = "0x6004DBE")]
    [Address(RVA = "0x1E3E6D0", Offset = "0x1E3D0D0", VA = "0x181E3E6D0")]
    [IteratorStateMachine(typeof(_003CPulseVignetteEffect_003Ed__28))]
    private IEnumerator PulseVignetteEffect(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DBE token=0x6004DBE RVA=0x1E3E6D0");
    }

    [Token(Token = "0x6004DBF")]
    [Address(RVA = "0x1E3E790", Offset = "0x1E3D190", VA = "0x181E3E790")]
    private void SetInnerRadius(float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DBF token=0x6004DBF RVA=0x1E3E790");
    }

    [Token(Token = "0x6004DC0")]
    [Address(RVA = "0x1E3E830", Offset = "0x1E3D230", VA = "0x181E3E830")]
    private void StopFrameCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC0 token=0x6004DC0 RVA=0x1E3E830");
    }

    [Token(Token = "0x6004DC1")]
    [Address(RVA = "0x1E3E8B0", Offset = "0x1E3D2B0", VA = "0x181E3E8B0")]
    public FlyingBulletSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004DC1 token=0x6004DC1 RVA=0x1E3E8B0");
    }
}
