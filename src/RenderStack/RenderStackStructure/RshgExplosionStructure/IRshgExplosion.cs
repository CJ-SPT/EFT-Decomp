// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.RshgExplosionStructure;

[Token(Token = "0x2000173")]
public interface IRshgExplosion : IFeature
{
    [Token(Token = "0x1700042F")]
    bool IsIndoor
    {
        [Token(Token = "0x6000A12")]
        get;
        [Token(Token = "0x6000A13")]
        set;
    }

    [Token(Token = "0x6000A14")]
    void Launch(float particleSize, float duration, Gradient gradient);

    [Token(Token = "0x6000A15")]
    IEnumerator Proceed(IReadOnlyList<Vector3> edgeWorldPositions, IReadOnlyList<Vector3> randomGridWorldPositions);

    [Token(Token = "0x6000A16")]
    void DrawEdge(IReadOnlyList<Vector3> edgeWorldPositions);
}
