// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x2004156")]
public interface IExplosionPropagationModel
{
    [Token(Token = "0x2004157")]
    public delegate bool OnColliderDetected(Collider collider, ComputableUnit unit);

    [Token(Token = "0x17003E05")]
    IEnumerable<ComputableUnit> RandomInnerGrid
    {
        [Token(Token = "0x6018E77")]
        get;
    }

    [Token(Token = "0x1400050C")]
    event OnColliderDetected OnColliderDetectedEvent;

    [Token(Token = "0x6018E76")]
    IEnumerator StartPropagation(Vector3 epicenter);
}
