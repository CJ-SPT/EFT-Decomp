// Reimplemented from the 22 native bytes at RVA 0x49E9C10 in target SHA-256
// 7a3d51b010301b32a6b92879d86ef1e79b799d41ddaad92eace72a11db7015a3.
// See evidence/reconstruction-seed.json and evidence/behavioral-slice.json.
// This source recovers observable classification; it is not original source.
public static class CollidersHelper
{
    public static bool IsHeadCollider(this EBodyPartColliderType colliderType)
    {
        int value = (int)colliderType;
        return value == 0 || (value >= 12 && value <= 18);
    }
}
