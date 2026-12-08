// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200385C")]
public sealed class GreenTeamMarkerView : MonoBehaviour
{
    [Token(Token = "0x401226E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private GameObject _operatorIcon;

    [Token(Token = "0x401226F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GameObject _candidateIcon;

    [Token(Token = "0x4012270")]
    [FieldOffset(Offset = "0x30")]
    private Image _operatorImage;

    [Token(Token = "0x4012271")]
    [FieldOffset(Offset = "0x38")]
    private Image _candidateImage;

    [Token(Token = "0x4012272")]
    [FieldOffset(Offset = "0x40")]
    private bool _imagesBound;

    [Token(Token = "0x601590F")]
    [Address(RVA = "0x1509F30", Offset = "0x1508930", VA = "0x181509F30")]
    public void Show(string otherAccountId, bool includeSelf = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601590F token=0x601590F RVA=0x1509F30");
    }

    [Token(Token = "0x6015910")]
    [Address(RVA = "0x1509FA0", Offset = "0x15089A0", VA = "0x181509FA0")]
    public void Show(string accountId, EPlayerSide side, bool includeSelf = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015910 token=0x6015910 RVA=0x1509FA0");
    }

    [Token(Token = "0x6015911")]
    [Address(RVA = "0x150A020", Offset = "0x1508A20", VA = "0x18150A020")]
    public void Show(EGreenTeamRelation relation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015911 token=0x6015911 RVA=0x150A020");
    }

    [Token(Token = "0x6015912")]
    [Address(RVA = "0x150A070", Offset = "0x1508A70", VA = "0x18150A070")]
    public static EGreenTeamRelation ResolveLocalRelation(string otherAccountId, bool includeSelf = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015912 token=0x6015912 RVA=0x150A070");
    }

    [Token(Token = "0x6015913")]
    [Address(RVA = "0x150A320", Offset = "0x1508D20", VA = "0x18150A320")]
    private static Profile GetLocalPmcProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015913 token=0x6015913 RVA=0x150A320");
    }

    [Token(Token = "0x6015914")]
    [Address(RVA = "0x150A450", Offset = "0x1508E50", VA = "0x18150A450")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015914 token=0x6015914 RVA=0x150A450");
    }

    [Token(Token = "0x6015915")]
    [Address(RVA = "0x150A460", Offset = "0x1508E60", VA = "0x18150A460")]
    private void BindImages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015915 token=0x6015915 RVA=0x150A460");
    }

    [Token(Token = "0x6015916")]
    [Address(RVA = "0x150A6E0", Offset = "0x15090E0", VA = "0x18150A6E0")]
    private static void SetIconVisible(GameObject icon, Image image, bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015916 token=0x6015916 RVA=0x150A6E0");
    }

    [Token(Token = "0x6015917")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public GreenTeamMarkerView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015917 token=0x6015917 RVA=0x6C3700");
    }
}
