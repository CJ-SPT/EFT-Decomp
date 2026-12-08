// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000850")]
[ExecuteInEditMode]
public class EasySuspension : MonoBehaviour
{
    [Token(Token = "0x400300E")]
    [FieldOffset(Offset = "0x20")]
    [Range(0.1f, 20f)]
    [Tooltip("Natural frequency of the suspension springs. Describes bounciness of the suspension.")]
    public float naturalFrequency;

    [Token(Token = "0x400300F")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 3f)]
    [Tooltip("Damping ratio of the suspension springs. Describes how fast the spring returns back after a bounce. ")]
    public float dampingRatio;

    [Token(Token = "0x4003010")]
    [FieldOffset(Offset = "0x28")]
    [Range(-1f, 1f)]
    [Tooltip("The distance along the Y axis the suspension forces application point is offset below the center of mass")]
    public float forceShift;

    [Token(Token = "0x4003011")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip(
        "Adjust the length of the suspension springs according to the natural frequency and damping ratio. When off, can cause unrealistic suspension bounce."
    )]
    public bool setSuspensionDistance;

    [Token(Token = "0x4003012")]
    [FieldOffset(Offset = "0x30")]
    private Rigidbody m_Rigidbody;

    [Token(Token = "0x6003AFA")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetRigidbody(Rigidbody rigidbody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AFA token=0x6003AFA RVA=0x7D5EE0");
    }

    [Token(Token = "0x6003AFB")]
    [Address(RVA = "0x1CAECD0", Offset = "0x1CAD6D0", VA = "0x181CAECD0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AFB token=0x6003AFB RVA=0x1CAECD0");
    }

    [Token(Token = "0x6003AFC")]
    [Address(RVA = "0x1CAF5D0", Offset = "0x1CADFD0", VA = "0x181CAF5D0")]
    public EasySuspension()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AFC token=0x6003AFC RVA=0x1CAF5D0");
    }
}
