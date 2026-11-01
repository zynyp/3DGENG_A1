using UnityEngine;

public static class ExtensionColor
{
    public static Color WithR(this Color v, float r) =>
        new(
              r,
            v.g,
            v.b,
            v.a
        );

    public static Color WithG(this Color v, float g) =>
        new(
            v.r,
              g,
            v.b,
            v.a
        );

    public static Color WithB(this Color v, float b) =>
        new(
            v.r,
            v.g,
              b,
            v.a
        );

    public static Color WithA(this Color v, float a) =>
        new(
            v.r,
            v.g,
            v.b,
              a
        );
}
