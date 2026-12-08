// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using RenderStackStructure.ImageEffects.TextureMaskStructure;
using RenderStackStructure.ThermalVisionStructure;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034B9")]
public class ThermalVisionController : IThermalVision, ITextureMaskHolder, IDisposable
{
    [Serializable]
    [Token(Token = "0x20034BA")]
    public class Settings
    {
        [Token(Token = "0x4010D99")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private Texture2D _thermalMaskTexture;

        [Token(Token = "0x4010D9A")]
        [FieldOffset(Offset = "0x18")]
        [SerializeField]
        private Texture2D _anvisMaskTexture;

        [Token(Token = "0x4010D9B")]
        [FieldOffset(Offset = "0x20")]
        [SerializeField]
        private Texture2D _binocularMaskTexture;

        [Token(Token = "0x4010D9C")]
        [FieldOffset(Offset = "0x28")]
        [SerializeField]
        private Texture2D _gasMaskTexture;

        [Token(Token = "0x4010D9D")]
        [FieldOffset(Offset = "0x30")]
        [SerializeField]
        private Texture2D _oldMonocularMaskTexture;

        [Token(Token = "0x4010D9E")]
        [FieldOffset(Offset = "0x38")]
        [SerializeField]
        private AnimationCurve _blackFlashGoingToOn;

        [Token(Token = "0x4010D9F")]
        [FieldOffset(Offset = "0x40")]
        [SerializeField]
        private AnimationCurve _blackFlashGoingToOff;

        [Token(Token = "0x17003497")]
        public AnimationCurve BlackFlashGoingToOn
        {
            [Token(Token = "0x601405B")]
            [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
            get
            {
                // Reimplemented token=0x0601405B nativeRVA=0x72C150.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._blackFlashGoingToOn;
            }
        }

        [Token(Token = "0x17003498")]
        public AnimationCurve BlackFlashGoingToOff
        {
            [Token(Token = "0x601405C")]
            [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
            get
            {
                // Reimplemented token=0x0601405C nativeRVA=0x7397A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._blackFlashGoingToOff;
            }
        }

        [Token(Token = "0x601405D")]
        [Address(RVA = "0x12DC5A0", Offset = "0x12DAFA0", VA = "0x1812DC5A0")]
        public Texture2D Get(NightVisionComponent.EMask mask)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601405D token=0x601405D RVA=0x12DC5A0");
        }

        [Token(Token = "0x601405E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Settings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601405E token=0x601405E RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4010D90")]
    [FieldOffset(Offset = "0x10")]
    private readonly Settings _settings;

    [Token(Token = "0x4010D91")]
    [FieldOffset(Offset = "0x18")]
    private readonly RenderStackStructure.Data.CameraType _cameraType;

    [Token(Token = "0x4010D92")]
    [FieldOffset(Offset = "0x20")]
    private readonly StateSwitcher _switcher;

    [Token(Token = "0x4010D93")]
    [FieldOffset(Offset = "0x28")]
    private readonly bool _isOptic;

    [Token(Token = "0x4010D94")]
    [FieldOffset(Offset = "0x30")]
    private RenderStackStructure.ThermalVisionStructure.IThermalVision _thermalVision;

    [Token(Token = "0x4010D95")]
    [FieldOffset(Offset = "0x38")]
    private TextureMask _textureMaskEffect;

    [Token(Token = "0x4010D96")]
    [FieldOffset(Offset = "0x40")]
    private bool? _targetState;

    [Token(Token = "0x4010D97")]
    [FieldOffset(Offset = "0x42")]
    private bool _firstTime;

    [Token(Token = "0x4010D98")]
    [FieldOffset(Offset = "0x43")]
    [CompilerGenerated]
    private bool On__BackingField;

    [Token(Token = "0x17003494")]
    public bool On
    {
        [Token(Token = "0x601404A")]
        [Address(RVA = "0x12DB8F0", Offset = "0x12DA2F0", VA = "0x1812DB8F0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601404A nativeRVA=0x12DB8F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.On__BackingField;
        }
        [Token(Token = "0x601404B")]
        [Address(RVA = "0x12DB900", Offset = "0x12DA300", VA = "0x1812DB900")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601404B nativeRVA=0x12DB900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.On__BackingField = value;
        }
    }

    [Token(Token = "0x17003495")]
    public bool Enabled
    {
        [Token(Token = "0x601404C")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x0601404C nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003496")]
    public bool InProcessSwitching
    {
        [Token(Token = "0x601404D")]
        [Address(RVA = "0x12DB910", Offset = "0x12DA310", VA = "0x1812DB910", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601404D token=0x601404D RVA=0x12DB910"); }
    }

    [Token(Token = "0x601404E")]
    [Address(RVA = "0x12DB930", Offset = "0x12DA330", VA = "0x1812DB930")]
    public ThermalVisionController(Settings settings, RenderStackStructure.Data.CameraType cameraType, bool isOptic = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601404E token=0x601404E RVA=0x12DB930");
    }

    [Token(Token = "0x601404F")]
    [Address(RVA = "0x12DBCB0", Offset = "0x12DA6B0", VA = "0x1812DBCB0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601404F token=0x601404F RVA=0x12DBCB0");
    }

    [Token(Token = "0x6014050")]
    [Address(RVA = "0x12DBDD0", Offset = "0x12DA7D0", VA = "0x1812DBDD0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014050 token=0x6014050 RVA=0x12DBDD0");
    }

    [Token(Token = "0x6014051")]
    [Address(RVA = "0x12DBF20", Offset = "0x12DA920", VA = "0x1812DBF20", Slot = "7")]
    public void StartSwitch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014051 token=0x6014051 RVA=0x12DBF20");
    }

    [Token(Token = "0x6014052")]
    [Address(RVA = "0x12DBFE0", Offset = "0x12DA9E0", VA = "0x1812DBFE0")]
    public bool ApplySettings(IThermalVisionComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014052 token=0x6014052 RVA=0x12DBFE0");
    }

    [Token(Token = "0x6014053")]
    [Address(RVA = "0x12DC240", Offset = "0x12DAC40", VA = "0x1812DC240")]
    public void SetImmediate(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014053 token=0x6014053 RVA=0x12DC240");
    }

    [Token(Token = "0x6014054")]
    [Address(RVA = "0x12DC2A0", Offset = "0x12DACA0", VA = "0x1812DC2A0", Slot = "9")]
    public void ApplyTemplate(IThermalVisionComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014054 token=0x6014054 RVA=0x12DC2A0");
    }

    [Token(Token = "0x6014055")]
    [Address(RVA = "0x12DC360", Offset = "0x12DAD60", VA = "0x1812DC360")]
    private void Switch(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014055 token=0x6014055 RVA=0x12DC360");
    }

    [Token(Token = "0x6014056")]
    [Address(RVA = "0x12DC3F0", Offset = "0x12DADF0", VA = "0x1812DC3F0", Slot = "8")]
    public void FastForwardSwitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014056 token=0x6014056 RVA=0x12DC3F0");
    }

    [Token(Token = "0x6014057")]
    [Address(RVA = "0x12DC430", Offset = "0x12DAE30", VA = "0x1812DC430")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014057 token=0x6014057 RVA=0x12DC430");
    }

    [Token(Token = "0x6014058")]
    [Address(RVA = "0x12DC500", Offset = "0x12DAF00", VA = "0x1812DC500")]
    private static float GetMaxValueTime(AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014058 token=0x6014058 RVA=0x12DC500");
    }

    [Token(Token = "0x6014059")]
    [Address(RVA = "0x12DC580", Offset = "0x12DAF80", VA = "0x1812DC580")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014059 token=0x6014059 RVA=0x12DC580");
    }

    [Token(Token = "0x601405A")]
    [Address(RVA = "0x12DC590", Offset = "0x12DAF90", VA = "0x1812DC590")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__16_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601405A token=0x601405A RVA=0x12DC590");
    }
}
