// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003812")]
public abstract class EnvironmentCameraMotion : MonoBehaviour, IEnvironmentCameraMotion
{
    [Token(Token = "0x170037F1")]
    public Transform CameraContainer
    {
        [Token(Token = "0x6015772")]
        [Address(RVA = "0x14E0960", Offset = "0x14DF360", VA = "0x1814E0960", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015772 token=0x6015772 RVA=0x14E0960"); }
    }

    [Token(Token = "0x170037F2")]
    protected bool IsCameraContainerActive
    {
        [Token(Token = "0x6015776")]
        [Address(RVA = "0x14E0990", Offset = "0x14DF390", VA = "0x1814E0990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015776 token=0x6015776 RVA=0x14E0990"); }
    }

    [Token(Token = "0x6015773")]
    public abstract void SetMain(bool isMain);

    [Token(Token = "0x6015774")]
    public abstract void MoveSecondary();

    [Token(Token = "0x6015775")]
    public abstract void ResetMotion();

    [Token(Token = "0x6015777")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected EnvironmentCameraMotion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015777 token=0x6015777 RVA=0x6C3700");
    }
}
