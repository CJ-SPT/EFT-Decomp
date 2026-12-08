// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20036D1")]
[RequireComponent(typeof(BattleUIComponentAnimation))]
public sealed class BattleStancePanel : UIElement
{
    [Serializable]
    [Token(Token = "0x20036D2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40118DF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40118E0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BattleStance, float> _003C_003E9__28_0;

        [Token(Token = "0x6014FF2")]
        [Address(RVA = "0x14583E0", Offset = "0x1456DE0", VA = "0x1814583E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FF2 token=0x6014FF2 RVA=0x14583E0");
        }

        [Token(Token = "0x6014FF3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FF3 token=0x6014FF3 RVA=0x6C2000");
        }

        [Token(Token = "0x6014FF4")]
        [Address(RVA = "0x14559D0", Offset = "0x14543D0", VA = "0x1814559D0")]
        internal float _003CChangeStanceImage_003Eb__28_0(BattleStance x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FF4 token=0x6014FF4 RVA=0x14559D0");
        }
    }

    [Token(Token = "0x20036D3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x40118E1")]
        [FieldOffset(Offset = "0x10")]
        public BattleStancePanel _003C_003E4__this;

        [Token(Token = "0x40118E2")]
        [FieldOffset(Offset = "0x18")]
        public int current;

        [Token(Token = "0x40118E3")]
        [FieldOffset(Offset = "0x1C")]
        public int to;

        [Token(Token = "0x40118E4")]
        [FieldOffset(Offset = "0x20")]
        public bool direction;

        [Token(Token = "0x6014FF5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FF5 token=0x6014FF5 RVA=0x6C2000");
        }

        [Token(Token = "0x6014FF6")]
        [Address(RVA = "0x1458480", Offset = "0x1456E80", VA = "0x181458480")]
        internal void _003CLadderSetActive_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FF6 token=0x6014FF6 RVA=0x1458480");
        }
    }

    [Token(Token = "0x20036D4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass33_0
    {
        [Token(Token = "0x40118E5")]
        [FieldOffset(Offset = "0x10")]
        public float value;

        [Token(Token = "0x6014FF7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass33_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FF7 token=0x6014FF7 RVA=0x6C2000");
        }

        [Token(Token = "0x6014FF8")]
        [Address(RVA = "0x14584C0", Offset = "0x1456EC0", VA = "0x1814584C0")]
        internal float _003CGetClosestValue_003Eb__0(float x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FF8 token=0x6014FF8 RVA=0x14584C0");
        }
    }

    [Token(Token = "0x40118CB")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private List<BattleStance> _battleStances;

    [Token(Token = "0x40118CC")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private BattleUINoiseLevel _noiseLevel;

    [Token(Token = "0x40118CD")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private BattleStanceNotch _battleStanceNotchTemplate;

    [Token(Token = "0x40118CE")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private BattleUiVoipPanel _voipPanel;

    [Token(Token = "0x40118CF")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private BattleStanceNotch _finalNotch;

    [Token(Token = "0x40118D0")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private BattleUiBipodPanel _bipodPanel;

    [Token(Token = "0x40118D1")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _notchesPlaceholder;

    [Token(Token = "0x40118D2")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Slider _stanceSlider;

    [Token(Token = "0x40118D3")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Slider _speedSlider;

    [Token(Token = "0x40118D4")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _sprintFillImage;

    [Token(Token = "0x40118D5")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _handsFillImage;

    [Token(Token = "0x40118D6")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Sprite _defaultFillSprite;

    [Token(Token = "0x40118D7")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Sprite _defaultFillSpriteForHands;

    [Token(Token = "0x40118D8")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Sprite _exhaustedFillSprite;

    [Token(Token = "0x40118D9")]
    [FieldOffset(Offset = "0xE0")]
    private BattleUIComponentAnimation _animation;

    [Token(Token = "0x40118DA")]
    [FieldOffset(Offset = "0xE8")]
    private Player _player;

    [Token(Token = "0x40118DB")]
    [FieldOffset(Offset = "0xF0")]
    private int _currentStanceIndex;

    [Token(Token = "0x40118DC")]
    [FieldOffset(Offset = "0xF8")]
    private Coroutine _ladderSetActiveCoroutine;

    [Token(Token = "0x40118DD")]
    [FieldOffset(Offset = "0x100")]
    private float _currentStanceImageType;

    [Token(Token = "0x40118DE")]
    [FieldOffset(Offset = "0x108")]
    private readonly Dictionary<BattleStanceNotch, float> _notches;

    [Token(Token = "0x6014FE2")]
    [Address(RVA = "0x1455DD0", Offset = "0x14547D0", VA = "0x181455DD0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FE2 token=0x6014FE2 RVA=0x1455DD0");
    }

    [Token(Token = "0x6014FE3")]
    [Address(RVA = "0x1456040", Offset = "0x1454A40", VA = "0x181456040")]
    public void SetNoiseLevel(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FE3 token=0x6014FE3 RVA=0x1456040");
    }

    [Token(Token = "0x6014FE4")]
    [Address(RVA = "0x1456190", Offset = "0x1454B90", VA = "0x181456190")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FE4 token=0x6014FE4 RVA=0x1456190");
    }

    [Token(Token = "0x6014FE5")]
    [Address(RVA = "0x1456310", Offset = "0x1454D10", VA = "0x181456310")]
    public void Show(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FE5 token=0x6014FE5 RVA=0x1456310");
    }

    [Token(Token = "0x6014FE6")]
    [Address(RVA = "0x1456920", Offset = "0x1455320", VA = "0x181456920")]
    public void AnimatedShow(bool autohide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FE6 token=0x6014FE6 RVA=0x1456920");
    }

    [Token(Token = "0x6014FE7")]
    [Address(RVA = "0x1456AB0", Offset = "0x14554B0", VA = "0x181456AB0")]
    public void AnimatedHide(float delaySeconds = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FE7 token=0x6014FE7 RVA=0x1456AB0");
    }

    [Token(Token = "0x6014FE8")]
    [Address(RVA = "0x1456C40", Offset = "0x1455640", VA = "0x181456C40")]
    private void RemoveHandlers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FE8 token=0x6014FE8 RVA=0x1456C40");
    }

    [Token(Token = "0x6014FE9")]
    [Address(RVA = "0x1456ED0", Offset = "0x14558D0", VA = "0x181456ED0")]
    private void OnSprintStateChangedEvent(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FE9 token=0x6014FE9 RVA=0x1456ED0");
    }

    [Token(Token = "0x6014FEA")]
    [Address(RVA = "0x1456F10", Offset = "0x1455910", VA = "0x181456F10")]
    private void ChangeStanceImage(float type, int noise)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FEA token=0x6014FEA RVA=0x1456F10");
    }

    [Token(Token = "0x6014FEB")]
    [Address(RVA = "0x14576C0", Offset = "0x14560C0", VA = "0x1814576C0")]
    private void LadderSetActive(int current, int to, bool direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FEB token=0x6014FEB RVA=0x14576C0");
    }

    [Token(Token = "0x6014FEC")]
    [Address(RVA = "0x1457C20", Offset = "0x1456620", VA = "0x181457C20")]
    private void StopLadderSetActive()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FEC token=0x6014FEC RVA=0x1457C20");
    }

    [Token(Token = "0x6014FED")]
    [Address(RVA = "0x1457C40", Offset = "0x1456640", VA = "0x181457C40")]
    private void ChangeSpeed(float inputSpeed, float maxCharacterSpeed = 1f, int noise = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FED token=0x6014FED RVA=0x1457C40");
    }

    [Token(Token = "0x6014FEE")]
    [Address(RVA = "0x1457CC0", Offset = "0x14566C0", VA = "0x181457CC0")]
    private void ChangeMaxSpeed(float stateSpeedLimit, float clampedSpeed, float maxSpeed = 1f, int noise = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FEE token=0x6014FEE RVA=0x1457CC0");
    }

    [Token(Token = "0x6014FEF")]
    [Address(RVA = "0x1458050", Offset = "0x1456A50", VA = "0x181458050")]
    private static float GetClosestValue(IEnumerable<float> values, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FEF token=0x6014FEF RVA=0x1458050");
    }

    [Token(Token = "0x6014FF0")]
    [Address(RVA = "0x1458190", Offset = "0x1456B90", VA = "0x181458190", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FF0 token=0x6014FF0 RVA=0x1458190");
    }

    [Token(Token = "0x6014FF1")]
    [Address(RVA = "0x1458310", Offset = "0x1456D10", VA = "0x181458310")]
    public BattleStancePanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014FF1 token=0x6014FF1 RVA=0x1458310");
    }
}
