// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BSG.CameraEffects;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.NightVisionStructure;
using RenderStackStructure.ImageEffects.TextureMaskStructure;
using UnityEngine;

[Token(Token = "0x2000A60")]
public class NightVisionController : INightVision, RenderStackStructure.ImageEffects.TextureMaskStructure.ITextureMaskHolder, IDisposable
{
    [Serializable]
    [Token(Token = "0x2000A61")]
    public class Settings
    {
        [Token(Token = "0x4003D46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [SerializeField]
        private Texture2D _thermalMaskTexture;

        [Token(Token = "0x4003D47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [SerializeField]
        private Texture2D _anvisMaskTexture;

        [Token(Token = "0x4003D48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [SerializeField]
        private Texture2D _binocularMaskTexture;

        [Token(Token = "0x4003D49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [SerializeField]
        private Texture2D _gasMaskTexture;

        [Token(Token = "0x4003D4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [SerializeField]
        private Texture2D _oldMonocularMaskTexture;

        [Token(Token = "0x4003D4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [SerializeField]
        private AnimationCurve _blackFlashGoingToOn;

        [Token(Token = "0x4003D4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [SerializeField]
        private AnimationCurve _blackFlashGoingToOff;

        [Token(Token = "0x17000B85")]
        public AnimationCurve BlackFlashGoingToOn
        {
            [Token(Token = "0x6004990")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
            get
            {
                // Reimplemented token=0x06004990 nativeRVA=0x72C150.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._blackFlashGoingToOn;
            }
        }

        [Token(Token = "0x17000B86")]
        public AnimationCurve BlackFlashGoingToOff
        {
            [Token(Token = "0x6004991")]
            [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
            get
            {
                // Reimplemented token=0x06004991 nativeRVA=0x7397A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._blackFlashGoingToOff;
            }
        }

        [Token(Token = "0x6004992")]
        [Address(RVA = "0x1DD9AE0", Offset = "0x1DD84E0", VA = "0x181DD9AE0")]
        public Texture2D Get(NightVisionComponent.EMask mask)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004992 token=0x6004992 RVA=0x1DD9AE0");
        }

        [Token(Token = "0x6004993")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Settings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004993 token=0x6004993 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000A62")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x4003D4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float v;

        [Token(Token = "0x4003D4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<Keyframe, bool> _003C_003E9__0;

        [Token(Token = "0x6004994")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004994 token=0x6004994 RVA=0x6C2000");
        }

        [Token(Token = "0x6004995")]
        [Address(RVA = "0x1DD9BC0", Offset = "0x1DD85C0", VA = "0x181DD9BC0")]
        internal bool _003CGetMaxValueTime_003Eb__0(Keyframe key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004995 token=0x6004995 RVA=0x1DD9BC0");
        }
    }

    [Token(Token = "0x4003D3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Settings _settings;

    [Token(Token = "0x4003D3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly RenderStackStructure.Data.CameraType _cameraType;

    [Token(Token = "0x4003D3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly bool _useNoise;

    [Token(Token = "0x4003D3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x21")]
    private readonly bool _defaultState;

    [Token(Token = "0x4003D3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly StateSwitcher _switcher;

    [Token(Token = "0x4003D40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly DepthOfFieldController _depthOfField;

    [Token(Token = "0x4003D41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private RenderStackStructure.ImageEffects.NightVisionStructure.NightVision _nightVisionEffect;

    [Token(Token = "0x4003D42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private RenderStackStructure.ImageEffects.TextureMaskStructure.TextureMask _textureMaskEffect;

    [Token(Token = "0x4003D43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private bool _firstTime;

    [Token(Token = "0x4003D44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x49")]
    private bool? _targetState;

    [Token(Token = "0x4003D45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private Color _color;

    [Token(Token = "0x17000B82")]
    public bool InProcessSwitching
    {
        [Token(Token = "0x600497F")]
        [Address(RVA = "0x1DD8890", Offset = "0x1DD7290", VA = "0x181DD8890", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600497F token=0x600497F RVA=0x1DD8890"); }
    }

    [Token(Token = "0x17000B83")]
    public bool On
    {
        [Token(Token = "0x6004980")]
        [Address(RVA = "0x1DD88B0", Offset = "0x1DD72B0", VA = "0x181DD88B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004980 token=0x6004980 RVA=0x1DD88B0"); }
    }

    [Token(Token = "0x17000B84")]
    public bool Enabled
    {
        [Token(Token = "0x6004981")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x06004981 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6004982")]
    [Address(RVA = "0x1DD88C0", Offset = "0x1DD72C0", VA = "0x181DD88C0")]
    public NightVisionController(
        Settings settings,
        RenderStackStructure.Data.CameraType cameraType,
        bool useNoise,
        [Optional] DepthOfFieldController depthOfField,
        bool defaultState = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004982 token=0x6004982 RVA=0x1DD88C0");
    }

    [Token(Token = "0x6004983")]
    [Address(RVA = "0x1DD8D90", Offset = "0x1DD7790", VA = "0x181DD8D90")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004983 token=0x6004983 RVA=0x1DD8D90");
    }

    [Token(Token = "0x6004984")]
    [Address(RVA = "0x1DD8EF0", Offset = "0x1DD78F0", VA = "0x181DD8EF0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004984 token=0x6004984 RVA=0x1DD8EF0");
    }

    [Token(Token = "0x6004985")]
    [Address(RVA = "0x1DD9000", Offset = "0x1DD7A00", VA = "0x181DD9000", Slot = "7")]
    public void FastForwardSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004985 token=0x6004985 RVA=0x1DD9000");
    }

    [Token(Token = "0x6004986")]
    [Address(RVA = "0x1DD9040", Offset = "0x1DD7A40", VA = "0x181DD9040")]
    private void OnSwitchComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004986 token=0x6004986 RVA=0x1DD9040");
    }

    [Token(Token = "0x6004987")]
    [Address(RVA = "0x1DD9070", Offset = "0x1DD7A70", VA = "0x181DD9070", Slot = "8")]
    public void StartSwitch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004987 token=0x6004987 RVA=0x1DD9070");
    }

    [Token(Token = "0x6004988")]
    [Address(RVA = "0x1DD9150", Offset = "0x1DD7B50", VA = "0x181DD9150")]
    public bool ApplySettings(INightVisionComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004988 token=0x6004988 RVA=0x1DD9150");
    }

    [Token(Token = "0x6004989")]
    [Address(RVA = "0x1DD94A0", Offset = "0x1DD7EA0", VA = "0x181DD94A0")]
    public void SetImmediate(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004989 token=0x6004989 RVA=0x1DD94A0");
    }

    [Token(Token = "0x600498A")]
    [Address(RVA = "0x1DD9510", Offset = "0x1DD7F10", VA = "0x181DD9510", Slot = "9")]
    public void ApplyTemplate(INightVisionComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600498A token=0x600498A RVA=0x1DD9510");
    }

    [Token(Token = "0x600498B")]
    [Address(RVA = "0x1DD9590", Offset = "0x1DD7F90", VA = "0x181DD9590")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600498B token=0x600498B RVA=0x1DD9590");
    }

    [Token(Token = "0x600498C")]
    [Address(RVA = "0x1DD96F0", Offset = "0x1DD80F0", VA = "0x181DD96F0")]
    private void Switch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600498C token=0x600498C RVA=0x1DD96F0");
    }

    [Token(Token = "0x600498D")]
    [Address(RVA = "0x1DD97A0", Offset = "0x1DD81A0", VA = "0x181DD97A0")]
    private static float GetMaxValueTime(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600498D token=0x600498D RVA=0x1DD97A0");
    }

    [Token(Token = "0x600498E")]
    [Address(RVA = "0x1DD9AC0", Offset = "0x1DD84C0", VA = "0x181DD9AC0")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600498E token=0x600498E RVA=0x1DD9AC0");
    }

    [Token(Token = "0x600498F")]
    [Address(RVA = "0x1DD9AD0", Offset = "0x1DD84D0", VA = "0x181DD9AD0")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__17_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600498F token=0x600498F RVA=0x1DD9AD0");
    }
}
