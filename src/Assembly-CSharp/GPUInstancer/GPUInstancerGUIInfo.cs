// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001359")]
public class GPUInstancerGUIInfo : MonoBehaviour
{
    [Token(Token = "0x40076E5")]
    [FieldOffset(Offset = "0x20")]
    public bool showRenderedAmount;

    [Token(Token = "0x40076E6")]
    [FieldOffset(Offset = "0x21")]
    public bool showPrototypesSeparate;

    [Token(Token = "0x40076E7")]
    [FieldOffset(Offset = "0x22")]
    public bool showPrefabManagers;

    [Token(Token = "0x40076E8")]
    [FieldOffset(Offset = "0x23")]
    public bool showDetailManagers;

    [Token(Token = "0x40076E9")]
    [FieldOffset(Offset = "0x24")]
    public bool showTreeManagers;

    [Token(Token = "0x40076EA")]
    [FieldOffset(Offset = "0x0")]
    private static List<GPUInstancerRuntimeData> singlesList;

    [Token(Token = "0x6007D8F")]
    [Address(RVA = "0x22ECA20", Offset = "0x22EB420", VA = "0x1822ECA20")]
    private void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D8F token=0x6007D8F RVA=0x22ECA20");
    }

    [Token(Token = "0x6007D90")]
    [Address(RVA = "0x22ED410", Offset = "0x22EBE10", VA = "0x1822ED410")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D90 token=0x6007D90 RVA=0x22ED410");
    }

    [Token(Token = "0x6007D91")]
    [Address(RVA = "0x22ED470", Offset = "0x22EBE70", VA = "0x1822ED470")]
    private static void DebugOnManagerGUI(
        string name,
        List<GPUInstancerRuntimeData> runtimeDataList,
        bool showRenderedAmount,
        int startPos,
        int enabledCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D91 token=0x6007D91 RVA=0x22ED470");
    }

    [Token(Token = "0x6007D92")]
    private static string GetRenderedAmountsGUITextFromArgs<T>(List<T> runtimeData, bool isShadow = false)
        where T : GPUInstancerRuntimeData
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D92 token=0x6007D92 RVA=unavailable");
    }

    [Token(Token = "0x6007D93")]
    [Address(RVA = "0x22EDC10", Offset = "0x22EC610", VA = "0x1822EDC10")]
    public GPUInstancerGUIInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D93 token=0x6007D93 RVA=0x22EDC10");
    }

    [Token(Token = "0x6007D94")]
    [Address(RVA = "0x22EDC60", Offset = "0x22EC660", VA = "0x1822EDC60")]
    static GPUInstancerGUIInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007D94 token=0x6007D94 RVA=0x22EDC60");
    }
}
