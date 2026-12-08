// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200033C")]
public class BotGrenadeToPortal : BotData
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200033D")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x40010E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float d;
    }

    [Token(Token = "0x40010D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _nextCheck;

    [Token(Token = "0x40010D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private int _indexAng;

    [Token(Token = "0x40010DA")]
    private const float THROW_PLACE_POSSIBLE_THROW = 15f;

    [Token(Token = "0x40010DB")]
    private const float MaxThrowSDist = 2500f;

    [Token(Token = "0x40010DC")]
    private const float MaxEnemyToPortalSDist = 100f;

    [Token(Token = "0x40010DD")]
    private const float PERIOD_GRENADE_TO_PORTALS = 25f;

    [Token(Token = "0x40010DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private bool _canThrow;

    [Token(Token = "0x40010DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static List<List<AIGreandeAng>> _listOfPossibleAng;

    [Token(Token = "0x6001501")]
    [Address(RVA = "0xA574A0", Offset = "0xA55EA0", VA = "0x180A574A0")]
    public BotGrenadeToPortal(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001501 token=0x6001501 RVA=0xA574A0");
    }

    [Token(Token = "0x6001502")]
    [Address(RVA = "0xA57580", Offset = "0xA55F80", VA = "0x180A57580")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001502 token=0x6001502 RVA=0xA57580");
    }

    [Token(Token = "0x6001503")]
    [Address(RVA = "0xA57640", Offset = "0xA56040", VA = "0x180A57640")]
    private void Check()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001503 token=0x6001503 RVA=0xA57640");
    }

    [Token(Token = "0x6001504")]
    [Address(RVA = "0xA57A30", Offset = "0xA56430", VA = "0x180A57A30")]
    private void CheckThrowPlace(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001504 token=0x6001504 RVA=0xA57A30");
    }

    [Token(Token = "0x6001505")]
    [Address(RVA = "0xA57B70", Offset = "0xA56570", VA = "0x180A57B70")]
    private void CheckThrowPlace(IAIDataGrenedaThrowPlace grenedaThrowPlace, EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001505 token=0x6001505 RVA=0xA57B70");
    }

    [Token(Token = "0x6001506")]
    [Address(RVA = "0xA589C0", Offset = "0xA573C0", VA = "0x180A589C0")]
    private bool CheckPortalsToThrow(List<ISpatialPortal> portals, EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001506 token=0x6001506 RVA=0xA589C0");
    }

    [Token(Token = "0x6001507")]
    [Address(RVA = "0xA59490", Offset = "0xA57E90", VA = "0x180A59490")]
    private bool CanDoThrow(ISpatialPortal portal, out AIGreanageThrowData aiGreanageThrowData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001507 token=0x6001507 RVA=0xA59490");
    }

    [Token(Token = "0x6001508")]
    [Address(RVA = "0xA59830", Offset = "0xA58230", VA = "0x180A59830")]
    private void DirectionOffset(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001508 token=0x6001508 RVA=0xA59830");
    }

    [Token(Token = "0x6001509")]
    [Address(RVA = "0xA59C00", Offset = "0xA58600", VA = "0x180A59C00")]
    static BotGrenadeToPortal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001509 token=0x6001509 RVA=0xA59C00");
    }

    [Token(Token = "0x600150A")]
    [Address(RVA = "0xA59FD0", Offset = "0xA589D0", VA = "0x180A59FD0")]
    [CompilerGenerated]
    private static float _003CDirectionOffset_003Eg__oneOff_007C15_0(ref _003C_003Ec__DisplayClass15_0 P_0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150A token=0x600150A RVA=0xA59FD0");
    }
}
