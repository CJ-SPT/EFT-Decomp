// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B5A")]
public class TwistRelax : MonoBehaviour
{
    [Token(Token = "0x4004411")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("The weight of relaxing the twist of this Transform")]
    [Range(0f, 1f)]
    public float weight;

    [Token(Token = "0x4004412")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip(
        "If 0.5, this Transform will be twisted half way from parent to child. If 1, the twist angle will be locked to the child and will rotate with along with it."
    )]
    [Range(0f, 1f)]
    public float parentChildCrossfade;

    [Token(Token = "0x4004413")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("The parent Transform, does not need to be the actual transform.parent.")]
    public Transform parent;

    [Token(Token = "0x4004414")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("The child Transform, does not need to be the direct child, you can skip bones in the hierarchy.")]
    public Transform child;

    [Token(Token = "0x4004415")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("The local axis of this Transform that it will be twisted around (the axis pointing towards the parent).")]
    public Vector3 twistAxis;

    [Token(Token = "0x4004416")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip("Another axis, orthogonal to twistAxis.")]
    public Vector3 axis;

    [Token(Token = "0x4004417")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Vector3 _axisRelativeToParentDefault;

    [Token(Token = "0x4004418")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private Vector3 _axisRelativeToChildDefault;

    [Token(Token = "0x6005070")]
    [Address(RVA = "0x1E87BC0", Offset = "0x1E865C0", VA = "0x181E87BC0")]
    [ContextMenu("Store values")]
    private void StoreValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005070 token=0x6005070 RVA=0x1E87BC0");
    }

    [Token(Token = "0x6005071")]
    [Address(RVA = "0x1E88220", Offset = "0x1E86C20", VA = "0x181E88220")]
    [ContextMenu("Relax")]
    public void Relax()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005071 token=0x6005071 RVA=0x1E88220");
    }

    [Token(Token = "0x6005072")]
    [Address(RVA = "0x1E88C20", Offset = "0x1E87620", VA = "0x181E88C20")]
    public TwistRelax()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005072 token=0x6005072 RVA=0x1E88C20");
    }
}
