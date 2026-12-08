// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DG.Tweening;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.DigitalGlitchStructure;
using UnityEngine;
using UnityEngine.UI;

namespace UI;

[Token(Token = "0x2000FBE")]
public class SpectatorNoSignalEffectController : MonoBehaviour
{
    [Token(Token = "0x2000FBF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x400625B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SpectatorNoSignalEffectController _003C_003E4__this;

        [Token(Token = "0x400625C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action onNoSignalActiveAction;

        [Token(Token = "0x6006A52")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A52 token=0x6006A52 RVA=0x6C2000");
        }

        [Token(Token = "0x6006A53")]
        [Address(RVA = "0x21363D0", Offset = "0x2134DD0", VA = "0x1821363D0")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A53 token=0x6006A53 RVA=0x21363D0");
        }
    }

    [Token(Token = "0x2000FC0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x400625D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Image line;

        [Token(Token = "0x400625E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public SpectatorNoSignalEffectController _003C_003E4__this;

        [Token(Token = "0x6006A54")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A54 token=0x6006A54 RVA=0x6C2000");
        }

        [Token(Token = "0x6006A55")]
        [Address(RVA = "0x2136420", Offset = "0x2134E20", VA = "0x182136420")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A55 token=0x6006A55 RVA=0x2136420");
        }
    }

    [Token(Token = "0x4006253")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _noSignal;

    [Token(Token = "0x4006254")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Image[] _lines;

    [Token(Token = "0x4006255")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Camera _camera;

    [Token(Token = "0x4006256")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Color _activeLineColor;

    [Token(Token = "0x4006257")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Color _inactiveLineColor;

    [Token(Token = "0x4006258")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _noSignalDelay;

    [Token(Token = "0x4006259")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private RenderStackStructure.ImageEffects.DigitalGlitchStructure.DigitalGlitch _effect;

    [Token(Token = "0x400625A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private Sequence _tween;

    [Token(Token = "0x6006A4C")]
    [Address(RVA = "0x21359F0", Offset = "0x21343F0", VA = "0x1821359F0")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A4C token=0x6006A4C RVA=0x21359F0");
    }

    [Token(Token = "0x6006A4D")]
    [Address(RVA = "0x2135C70", Offset = "0x2134670", VA = "0x182135C70")]
    public void Show(float lineDelay, [Optional] Action onNoSignalActiveAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A4D token=0x6006A4D RVA=0x2135C70");
    }

    [Token(Token = "0x6006A4E")]
    [Address(RVA = "0x2135F20", Offset = "0x2134920", VA = "0x182135F20")]
    public void Show([Optional] Action onNoSignalActiveAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A4E token=0x6006A4E RVA=0x2135F20");
    }

    [Token(Token = "0x6006A4F")]
    [Address(RVA = "0x21362C0", Offset = "0x2134CC0", VA = "0x1821362C0")]
    public void SetActiveLinesCount(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A4F token=0x6006A4F RVA=0x21362C0");
    }

    [Token(Token = "0x6006A50")]
    [Address(RVA = "0x2136360", Offset = "0x2134D60", VA = "0x182136360")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A50 token=0x6006A50 RVA=0x2136360");
    }

    [Token(Token = "0x6006A51")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SpectatorNoSignalEffectController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A51 token=0x6006A51 RVA=0x6C3700");
    }
}
