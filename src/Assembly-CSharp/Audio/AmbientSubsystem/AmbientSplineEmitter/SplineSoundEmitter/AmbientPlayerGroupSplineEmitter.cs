// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter;

[Token(Token = "0x20012C7")]
public class AmbientPlayerGroupSplineEmitter : AbstractSplineMappedEmitter
{
    [Serializable]
    [Token(Token = "0x20012C8")]
    public class SoundPlayerConfig
    {
        [Token(Token = "0x40071E0")]
        [FieldOffset(Offset = "0x10")]
        public BaseAmbientSoundPlayer soundPlayer;

        [Token(Token = "0x40071E1")]
        [FieldOffset(Offset = "0x18")]
        public Vector2 spreadRange;

        [Token(Token = "0x6007A63")]
        [Address(RVA = "0x2268C30", Offset = "0x2267630", VA = "0x182268C30")]
        public SoundPlayerConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A63 token=0x6007A63 RVA=0x2268C30");
        }
    }

    [Token(Token = "0x40071DB")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<SoundPlayerConfig> _configs;

    [Token(Token = "0x40071DC")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private new Action m_StartEmit;

    [Token(Token = "0x40071DD")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private new Action m_Emitted;

    [Token(Token = "0x40071DE")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private new Action m_Stopped;

    [Token(Token = "0x40071DF")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Vector3 EmitterPosition__BackingField;

    [Token(Token = "0x17001273")]
    public override Vector3 EmitterPosition
    {
        [Token(Token = "0x6007A58")]
        [Address(RVA = "0x1B05210", Offset = "0x1B03C10", VA = "0x181B05210", Slot = "12")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A58 token=0x6007A58 RVA=0x1B05210"); }
        [Token(Token = "0x6007A59")]
        [Address(RVA = "0x21DA8C0", Offset = "0x21D92C0", VA = "0x1821DA8C0", Slot = "13")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A59 token=0x6007A59 RVA=0x21DA8C0"); }
    }

    [Token(Token = "0x14000150")]
    public override event Action StartEmit
    {
        [Token(Token = "0x6007A4E")]
        [Address(RVA = "0x22671D0", Offset = "0x2265BD0", VA = "0x1822671D0", Slot = "6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A4E token=0x6007A4E RVA=0x22671D0"); }
        [Token(Token = "0x6007A4F")]
        [Address(RVA = "0x22672C0", Offset = "0x2265CC0", VA = "0x1822672C0", Slot = "7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A4F token=0x6007A4F RVA=0x22672C0"); }
    }

    [Token(Token = "0x14000151")]
    public override event Action Emitted
    {
        [Token(Token = "0x6007A50")]
        [Address(RVA = "0x22673B0", Offset = "0x2265DB0", VA = "0x1822673B0", Slot = "8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A50 token=0x6007A50 RVA=0x22673B0"); }
        [Token(Token = "0x6007A51")]
        [Address(RVA = "0x22674A0", Offset = "0x2265EA0", VA = "0x1822674A0", Slot = "9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A51 token=0x6007A51 RVA=0x22674A0"); }
    }

    [Token(Token = "0x14000152")]
    public override event Action Stopped
    {
        [Token(Token = "0x6007A52")]
        [Address(RVA = "0x2267590", Offset = "0x2265F90", VA = "0x182267590", Slot = "10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A52 token=0x6007A52 RVA=0x2267590"); }
        [Token(Token = "0x6007A53")]
        [Address(RVA = "0x2267680", Offset = "0x2266080", VA = "0x182267680", Slot = "11")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A53 token=0x6007A53 RVA=0x2267680"); }
    }

    [Token(Token = "0x6007A54")]
    [Address(RVA = "0x2267770", Offset = "0x2266170", VA = "0x182267770", Slot = "5")]
    protected override void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A54 token=0x6007A54 RVA=0x2267770");
    }

    [Token(Token = "0x6007A55")]
    [Address(RVA = "0xCA0860", Offset = "0xC9F260", VA = "0x180CA0860")]
    private void PlayedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A55 token=0x6007A55 RVA=0xCA0860");
    }

    [Token(Token = "0x6007A56")]
    [Address(RVA = "0xC9E640", Offset = "0xC9D040", VA = "0x180C9E640")]
    private void StoppedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A56 token=0x6007A56 RVA=0xC9E640");
    }

    [Token(Token = "0x6007A57")]
    [Address(RVA = "0xEB1020", Offset = "0xEAFA20", VA = "0x180EB1020")]
    private void StartPlayHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A57 token=0x6007A57 RVA=0xEB1020");
    }

    [Token(Token = "0x6007A5A")]
    [Address(RVA = "0x2267C30", Offset = "0x2266630", VA = "0x182267C30", Slot = "14")]
    public override void Translate(Vector3 newPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A5A token=0x6007A5A RVA=0x2267C30");
    }

    [Token(Token = "0x6007A5B")]
    [Address(RVA = "0x2267F30", Offset = "0x2266930", VA = "0x182267F30", Slot = "15")]
    public override void SetSpreadRange(Vector2 spreadRange)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A5B token=0x6007A5B RVA=0x2267F30");
    }

    [Token(Token = "0x6007A5C")]
    [Address(RVA = "0x22680C0", Offset = "0x2266AC0", VA = "0x1822680C0", Slot = "16")]
    public override void UpdateSpread(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A5C token=0x6007A5C RVA=0x22680C0");
    }

    [Token(Token = "0x6007A5D")]
    [Address(RVA = "0x2268260", Offset = "0x2266C60", VA = "0x182268260", Slot = "17")]
    public override void UpdateSpatialBlend(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A5D token=0x6007A5D RVA=0x2268260");
    }

    [Token(Token = "0x6007A5E")]
    [Address(RVA = "0x22683E0", Offset = "0x2266DE0", VA = "0x1822683E0", Slot = "18")]
    public override void ScaleMaxDistance(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A5E token=0x6007A5E RVA=0x22683E0");
    }

    [Token(Token = "0x6007A5F")]
    [Address(RVA = "0x22685D0", Offset = "0x2266FD0", VA = "0x1822685D0", Slot = "19")]
    public override void FadeOut(float fadeOutSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A5F token=0x6007A5F RVA=0x22685D0");
    }

    [Token(Token = "0x6007A60")]
    [Address(RVA = "0x2268750", Offset = "0x2267150", VA = "0x182268750", Slot = "20")]
    public override void FadeIn(float fadeInSec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A60 token=0x6007A60 RVA=0x2268750");
    }

    [Token(Token = "0x6007A61")]
    [Address(RVA = "0x22688D0", Offset = "0x22672D0", VA = "0x1822688D0", Slot = "21")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A61 token=0x6007A61 RVA=0x22688D0");
    }

    [Token(Token = "0x6007A62")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AmbientPlayerGroupSplineEmitter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007A62 token=0x6007A62 RVA=0x6C3700");
    }
}
