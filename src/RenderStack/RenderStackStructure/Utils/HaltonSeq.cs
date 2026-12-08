// Recovered from the matching RenderStack metadata and native instructions.
// Evidence: evidence/renderstack-utils-native.json and evidence/renderstack-utils-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002BF")]
public static class HaltonSeq
{
    [Token(Token = "0x600128C")]
    [Address(RVA = "0x4B76520", Offset = "0x4B74F20", VA = "0x184B76520")]
    public static float Get(int index, int radix)
    {
        // Reimplemented token=0x600128C nativeRVA=0x4B76520.
        // Evidence: evidence/renderstack-utils-native.json.
        float fraction = 1f / radix;
        float result = 0f;
        while (index > 0)
        {
            int remainder = index % radix;
            index /= radix;
            float contribution = remainder * fraction;
            fraction /= radix;
            result += contribution;
        }
        return result;
    }
}
