using System;
using RenderStackStructure.ImageEffects.UltimateBloomStructure;
using UnityEngine;

internal static class CurveChecks
{
    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException("filmic curve: " + label);
    }

    private static void Near(float actual, float expected, string label)
    {
        Check(float.IsFinite(actual) && Math.Abs(actual - expected) <= 0.000003f * Math.Max(1f, Math.Abs(expected)), label);
    }

    private static void Vector(Vector4 actual, Vector4 expected, string label)
    {
        Check(actual.x == expected.x && actual.y == expected.y && actual.z == expected.z && actual.w == expected.w, label);
    }

    internal static int Run()
    {
        checks = 0;
        DeluxeFilmicCurve curve = new();
        Check(curve.m_BlackPoint == 0f && curve.m_WhitePoint == 1f && curve.m_CrossOverPoint == 0.3f, "point defaults");
        Check(curve.m_ToeStrength == 0.98f && curve.m_ShoulderStrength == 0f && curve.m_Highlights == 0.5f, "strength/highlight defaults");
        Check(curve.m_k == 0f, "constructor leaves k zero");
        Vector(curve.m_ToeCoef, default, "constructor leaves toe coefficients zero");
        Vector(curve.m_ShoulderCoef, default, "constructor leaves shoulder coefficients zero");
        Check(float.IsNaN(curve.Toe(1f, 0f, 0f, 0f, 0f, 0f, 0f)), "coefficients are not computed implicitly");

        Near(curve.ComputeK(0f, 0.25f, 0f, 0f, 1f), 0.25f, "linear crossover");
        Near(curve.ComputeK(0.5f, 0.25f, 0f, 0.5f, 1f), 0.25f, "equal strengths retain crossover ratio");
        Check(curve.ComputeK(1f, 0.25f, 0f, 0f, 1f) == 0f, "unit toe strength");
        Check(curve.ComputeK(0f, 0.25f, 0f, 1f, 1f) == 1f, "unit shoulder strength");
        Check(float.IsNaN(curve.ComputeK(1f, 0.25f, 0f, 1f, 1f)), "degenerate strengths remain NaN");
        Check(curve.ComputeK(0f, 2f, 0f, 0f, 1f) == 2f, "k is not clamped");
        Check(float.IsNegativeInfinity(curve.ComputeK(2f, 1f, 0f, 0f, 2f)), "zero denominator preserves negative infinity");
        Check(
            BitConverter.SingleToInt32Bits(curve.ComputeK(1f, 0f, 1f, 0f, 1f)) == int.MinValue,
            "negative zero numerator survives division"
        );

        curve.m_ToeCoef = new Vector4(3f, 2f, 1f, 4f);
        curve.m_ShoulderCoef = curve.m_ToeCoef;
        float[] unused = { 0f, -0f, -100f, 100f, float.NaN, float.NegativeInfinity, float.PositiveInfinity };
        foreach (float value in unused)
        {
            Check(
                curve.Toe(2f, value, value, value, value, value, value) == 0.875f,
                "toe uses stored coefficients and ignores other formals"
            );
            Check(
                curve.Shoulder(2f, value, value, value, value, value, 0.25f) == 1.125f,
                "shoulder ignores other formals but adds caller k"
            );
        }
        Check(curve.Shoulder(2f, 0f, 0f, 0f, 0f, 0f, 0.5f) == 1.375f, "shoulder k argument remains live");
        curve.m_ToeCoef = new Vector4(0f, 0f, 0.25f, 1f);
        curve.m_ShoulderCoef = new Vector4(0f, 0f, 0.75f, 1f);
        curve.m_CrossOverPoint = 0.5f;
        Check(curve.Graph(0.5f, 0f, -100f, 0f, 0f, 0f, 0.125f) == 0.25f, "crossover equality selects toe");
        Check(curve.Graph(0.75f, 0f, 100f, 0f, 0f, 0f, 0.125f) == 0.875f, "graph uses stored crossover");
        curve.m_CrossOverPoint = float.NaN;
        Check(curve.Graph(0.25f, 0f, 100f, 0f, 0f, 0f, 0.125f) == 0.875f, "unordered crossover selects shoulder");
        Check(float.IsNaN(curve.Graph(float.NaN, 0f, 0f, 0f, 0f, 0f, 0f)), "NaN x is retained");
        curve.m_ToeCoef = new Vector4(0f, 0f, 1f, 0f);
        Check(float.IsPositiveInfinity(curve.Toe(0f, 0f, 0f, 0f, 0f, 0f, 0f)), "toe denominator is not repaired");

        curve.m_ToeStrength = 0.5f;
        curve.m_CrossOverPoint = 0.25f;
        curve.m_BlackPoint = 0f;
        curve.m_ShoulderStrength = 0.5f;
        curve.m_WhitePoint = 1f;
        curve.m_ToeCoef = new Vector4(1f, 2f, 3f, 4f);
        curve.m_ShoulderCoef = new Vector4(5f, 6f, 7f, 8f);
        curve.StoreK();
        Check(curve.m_k == 0.25f, "StoreK uses stored shape");
        Vector(curve.m_ToeCoef, new Vector4(1f, 2f, 3f, 4f), "StoreK leaves toe coefficients");
        Vector(curve.m_ShoulderCoef, new Vector4(5f, 6f, 7f, 8f), "StoreK leaves shoulder coefficients");
        curve.ComputeShaderCoefficients(0.5f, 0.25f, 0.125f, 0.25f, 1f, 0.375f);
        Vector(curve.m_ToeCoef, new Vector4(0.1875f, -0.5f, -0.0234375f, 0.1875f), "exact binary toe coefficients");
        Vector(curve.m_ShoulderCoef, new Vector4(0.625f, 0.25f, -0.15625f, 0.5f), "exact binary shoulder coefficients");
        Check(curve.m_k == 0.25f && curve.m_BlackPoint == 0f, "coefficient calculation does not overwrite stored k or shape");
        curve.ComputeShaderCoefficients(0f, 0f, 0f, 0f, 1f, 0f);
        Check(BitConverter.SingleToInt32Bits(curve.m_ToeCoef.y) == int.MinValue, "unary minus preserves negative zero strength");
        Check(
            BitConverter.SingleToInt32Bits(curve.m_ToeCoef.z) == int.MinValue
                && BitConverter.SingleToInt32Bits(curve.m_ShoulderCoef.z) == int.MinValue,
            "unary minus preserves negative zero points"
        );

        // Independent boundary/continuity/monotonicity properties verify the two
        // rational segments together without duplicating their implementation.
        (float t, float c, float b, float s, float w)[] shapes =
        {
            (0f, 0.3f, 0f, 0f, 1f),
            (0.5f, 0.3f, 0.05f, 0.2f, 1.5f),
            (0.98f, 0.3f, 0f, 0.8f, 2f),
            (-0.2f, 0.6f, -0.5f, -0.1f, 3f),
        };
        foreach (var shape in shapes)
        {
            curve.m_ToeStrength = shape.t;
            curve.m_CrossOverPoint = shape.c;
            curve.m_BlackPoint = shape.b;
            curve.m_ShoulderStrength = shape.s;
            curve.m_WhitePoint = shape.w;
            curve.m_k = -100f;
            curve.UpdateCoefficients();
            Check(curve.m_k >= 0f && curve.m_k <= 1f, "valid shape crossover range");
            Near(curve.Toe(shape.b, 99f, 99f, 99f, 99f, 99f, 99f), 0f, "black point endpoint");
            Near(curve.Toe(shape.c, 99f, 99f, 99f, 99f, 99f, 99f), curve.m_k, "toe crossover continuity");
            Near(curve.Shoulder(shape.c, 99f, 99f, 99f, 99f, 99f, curve.m_k), curve.m_k, "shoulder crossover continuity");
            Near(curve.Shoulder(shape.w, 99f, 99f, 99f, 99f, 99f, curve.m_k), 1f, "white point endpoint");
            float previous = float.NegativeInfinity;
            for (int i = 0; i <= 32; i++)
            {
                float x = shape.b + (shape.w - shape.b) * (i / 32f);
                float value = curve.Graph(x, -123f, -123f, -123f, -123f, -123f, curve.m_k);
                Check(
                    float.IsFinite(value) && value >= -0.000003f && value <= 1.000003f && value + 0.000003f >= previous,
                    "valid curve monotonicity and range"
                );
                previous = value;
            }
        }

        foreach (float highlights in new[] { 0f, 0.5f, 1f, 2f })
        {
            curve.m_Highlights = highlights;
            float exposure = curve.GetExposure();
            double scale =
                highlights == 0f ? 22d
                : highlights == 0.5f ? 12d
                : highlights == 1f ? 2d
                : -18d;
            Near(exposure, (float)(0.1353352832366127d * scale), "fixed exp(-2) highlight exposure");
            Check(curve.m_Highlights == highlights, "GetExposure does not rewrite highlights");
        }
        curve.m_Highlights = float.NaN;
        Check(float.IsNaN(curve.GetExposure()), "NaN highlights stay NaN");
        curve.m_Highlights = float.PositiveInfinity;
        Check(float.IsNegativeInfinity(curve.GetExposure()), "positive infinite highlights are not clamped");
        curve.m_Highlights = float.NegativeInfinity;
        Check(float.IsPositiveInfinity(curve.GetExposure()), "negative infinite highlights are not clamped");
        return checks;
    }
}
