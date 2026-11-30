using System.ComponentModel;
using System.Globalization;
using Avalonia.Media;
using FluentAvalonia.Core;

namespace FluentAvalonia.UI.Media;

internal enum ColorType
{
    Undefined,
    RGB,
    HSV,
    HSL,
    CMYK
}

/// <summary>
/// Represents a color in RGB, HSV, HSL, or CMYK colorspace
/// </summary>
[TypeConverter(typeof(Color2ToColorConverter))]
public struct Color2 : IEquatable<Color2>
{
    /// <summary>
    /// Creates a RGB color 2 from the given RGBA values
    /// </summary>
    /// <param name="r">Red, [0,255]</param>
    /// <param name="g">Green, [0,255]</param>
    /// <param name="b">Blue, [0,255]</param>
    /// <param name="a">Alpha, [0,255]</param>
    public Color2(byte r, byte g, byte b, byte a = 255)
    {
        _cType = ColorType.RGB;
        _c1 = r / 255f;
        _c2 = g / 255f;
        _c3 = b / 255f;
        _c4 = 0;
        _alpha = a / 255f;
    }

    /// <summary>
    /// Creates a RGB Color2 from an <see cref="Avalonia.Media.Color"/>
    /// </summary>
    /// <param name="avColor"></param>
    public Color2(Color avColor)
    {
        _cType = ColorType.RGB;
        _c1 = avColor.R / 255f;
        _c2 = avColor.G / 255f;
        _c3 = avColor.B / 255f;
        _c4 = 0;
        _alpha = avColor.A / 255f;
    }

    /// <summary>
    /// Gets the Value of the color. If the color is not an HSV color, it is converted first. [0,100]
    /// </summary>
    public int Value
    {
        get
        {
            if (_cType != ColorType.HSV)
            {
                return ToHSV().Value;
            }

            return (int)Math.Round(_c3 * 100);
        }
    }


    /// <summary>
    /// Gets all RGBA components of the color. If not RGB, color is converted first
    /// </summary>
    /// <param name="r">Red, [0,255]</param>
    /// <param name="g">Green, [0,255]</param>
    /// <param name="b">Blue, [0,255]</param>
    /// <param name="a">Alpha, [0,255]</param>
    public void GetRGB(out byte r, out byte g, out byte b, out byte a)
    {
        if (_cType != ColorType.RGB)
        {
            ToRGB().GetRGB(out r, out g, out b, out a);
            return;
        }

        r = (byte)Math.Round(_c1 * 255);
        g = (byte)Math.Round(_c2 * 255);
        b = (byte)Math.Round(_c3 * 255);
        a = (byte)Math.Round(_alpha * 255);
    }

    /// <summary>
    /// Gets all HSV components of the color as floating point numbers. If not HSV, color is converted first
    /// </summary>
    /// <param name="h">Hue, [0,360)</param>
    /// <param name="s">Saturation, [0,1]</param>
    /// <param name="v">Value, [0,1]</param>
    /// <param name="a">Alpha, [0,1]</param>
    public void GetHSVf(out float h, out float s, out float v, out float a)
    {
        if (_cType != ColorType.HSV)
        {
            ToHSV().GetHSVf(out h, out s, out v, out a);
            return;
        }

        h = _c1;
        s = _c2;
        v = _c3;
        a = _alpha;
    }

    /// <summary>
    /// Gets all HSL components of the color as floating point numbers. If not HSL, color is converted first
    /// </summary>
    /// <param name="h">Hue, [0,360)</param>
    /// <param name="s">Saturation, [0,1]</param>
    /// <param name="l">Lightness, [0,1]</param>
    /// <param name="a">Alpha, [0,1]</param>
    public void GetHSLf(out float h, out float s, out float l, out float a)
    {
        if (_cType != ColorType.HSL)
        {
            ToHSL().GetHSLf(out h, out s, out l, out a);
            return;
        }

        h = _c1;
        s = _c2;
        l = _c3;
        a = _alpha;
    }

    /// <summary>
    /// Converts the current color to RGB color space
    /// </summary>
    /// <returns>RGB <see cref="Color2"/></returns>
    public Color2 ToRGB()
    {
        if (_cType == ColorType.RGB)
            return this;

        float r = 0;
        float g = 0;
        float b = 0;
        switch (_cType)
        {
            case ColorType.HSV:
                HSVToRGB(_c1, _c2, _c3, out r, out g, out b);
                break;

            case ColorType.HSL:
                HSLToRGB(_c1, _c2, _c3, out r, out g, out b);
                break;

            case ColorType.CMYK:
                CMYKToRGB(_c1, _c2, _c3, _c4, out r, out g, out b);
                break;
        }

        Color2 newColor = new Color2();
        newColor._cType = ColorType.RGB;
        newColor._c1 = r;
        newColor._c2 = g;
        newColor._c3 = b;
        newColor._alpha = _alpha;

        return newColor;
    }

    /// <summary>
    /// Converts the current color to HSV color space
    /// </summary>
    /// <returns>HSV <see cref="Color2"/></returns>
    public Color2 ToHSV()
    {
        if (_cType == ColorType.HSV)
            return this;

        float h = 0;
        float s = 0;
        float v = 0;
        switch (_cType)
        {
            case ColorType.RGB:
                RGBToHSV(_c1, _c2, _c3, out h, out s, out v);
                break;

            case ColorType.HSL:
                h = _c1;
                HSLToHSV(_c2, _c3, out s, out v);
                break;

            case ColorType.CMYK:
                //Only support RGB <-> CMYK, so convert & return;
                ToRGB().GetHSVf(out h, out s, out v, out _);
                break;
        }

        Color2 newColor = new Color2();
        newColor._cType = ColorType.HSV;
        newColor._c1 = h;
        newColor._c2 = s;
        newColor._c3 = v;
        newColor._alpha = _alpha;

        return newColor;
    }

    /// <summary>
    /// Converts the current color to HSL color space
    /// </summary>
    /// <returns>HSL <see cref="Color2"/></returns>
    public Color2 ToHSL()
    {
        if (_cType == ColorType.HSL)
            return this;

        float h = 0;
        float s = 0;
        float l = 0;
        switch (_cType)
        {
            case ColorType.RGB:
                RGBToHSL(_c1, _c2, _c3, out h, out s, out l);
                break;

            case ColorType.HSV:
                h = _c1;
                HSVToHSL(_c2, _c3, out s, out l);
                break;

            case ColorType.CMYK:
                //Only support RGB <-> CMYK, so convert & return;
                ToRGB().GetHSLf(out h, out s, out l, out _);
                break;
        }

        Color2 newColor = new Color2();
        newColor._cType = ColorType.HSL;
        newColor._c1 = h;
        newColor._c2 = s;
        newColor._c3 = l;
        newColor._alpha = _alpha;

        return newColor;
    }


    public bool Equals(Color2 other)
    {
        if (other._cType != _cType)
            return false;

        if (Math.Abs(other._c1 - _c1) > EPSILON)
            return false;

        if (Math.Abs(other._c2 - _c2) > EPSILON)
            return false;

        if (Math.Abs(other._c3 - _c3) > EPSILON)
            return false;

        if (_cType == ColorType.CMYK)
        {
            if (Math.Abs(other._c4 - _c4) > EPSILON)
                return false;
        }

        if (Math.Abs(other._alpha - _alpha) > EPSILON)
            return false;

        return true;
    }

    public override bool Equals(object obj)
    {
        return obj is Color2 ec && ec.Equals(this);
    }

    public override string ToString()
    {
        return $"{ToHexString()}, {ToHTML()}";
    }

    public override int GetHashCode()
    {
#if NETSTANDARD2_1_OR_GREATER || NET5_0_OR_GREATER
        return HashCode.Combine(_cType, _alpha, _c1, _c2, _c3);
#else
        unchecked
        {
            int hash = 17;

            hash = hash * 23 + _cType.GetHashCode();
            hash = hash * 23 + _alpha.GetHashCode();
            hash = hash * 23 + _c1.GetHashCode();
            hash = hash * 23 + _c2.GetHashCode();
            hash = hash * 23 + _c3.GetHashCode();
            return hash;
        }
#endif
    }

    public static bool operator ==(Color2 ec1, Color2 ec2)
    {
        return ec1.Equals(ec2);
    }

    public static bool operator !=(Color2 ec1, Color2 ec2)
    {
        return !ec1.Equals(ec2);
    }

    /// <summary>
    /// Return the equivalent hex string representing the color.
    /// </summary>
    /// <param name="includeAlpha">Whether to include the alpha channel or not</param>
    /// <returns>Hex string of the color</returns>
    public string ToHexString(bool includeAlpha = true)
    {
        GetRGB(out byte r, out byte g, out byte b, out byte a);
        if (includeAlpha)
            return $"#{a:x2}{r:x2}{g:x2}{b:x2}";
        else
            return $"#{r:x2}{g:x2}{b:x2}";
    }

    /// <summary>
    /// Returns the rgb, and a, if specified, of the color in html rgb notation
    /// </summary>
    /// <param name="includeAlpha">Whether to include the alpha channel or not</param>
    /// <returns>HTML formatted rgb(r,g,b) or rgba(r,g,b,a)</returns>
    public string ToHTML(bool includeAlpha = true)
    {
        GetRGB(out byte r, out byte g, out byte b, out byte a);
        if (includeAlpha)
            return $"rgba( {r}, {g}, {b}, {a} )";
        else
            return $"rgb( {r}, {g}, {b} )";
    }

#if NETSTANDARD2_0
    private static bool TryParseNetStandard2(ReadOnlySpan<char> value, out Color2 ec)
    {
        if (value.Contains("#".AsSpan(), StringComparison.Ordinal))
        {
            var v = value.Slice(1);
            if (v.Length == 3 || v.Length == 4)
            {
                Span<char> normal = stackalloc char[v.Length * 2];

                for (int i = 0; i < v.Length; i++)
                {
                    normal[i * 2] = normal[i * 2 + 1] = v[i];
                }

                if (uint.TryParse(normal.ToString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint result))
                {
                    ec = FromUInt(result | (v.Length == 3 ? 0xff000000 : 0u));
                    return true;
                }
            }
            else if (v.Length == 6 || v.Length == 8)
            {
                if (uint.TryParse(v.ToString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint result))
                {
                    ec = FromUInt(result | (v.Length == 6 ? 0xff000000 : 0u));
                    return true;
                }
            }
        }
        else if (value.StartsWith("rgb".AsSpan()))
        {
            var start = value.ToString().IndexOf("(") + 1;
            var result = value.Slice(start, value.Length - start - 1).Trim().ToString().Split(',');

            if (result.Length != 3 && result.Length != 4)
            {
                ec = Empty;
                return false;
            }

            if (byte.TryParse(result[0].Trim(), out byte r) &&
                byte.TryParse(result[1].Trim(), out byte g) &&
                byte.TryParse(result[2].Trim(), out byte b))
            {
                if (result.Length == 4 && byte.TryParse(result[3], out byte a))
                {
                    ec = FromARGB(a, r, g, b);
                    return true;
                }

                ec = FromRGB(r, g, b);
                return true;
            }
        }

        ec = Empty;
        return false;
    }
#endif

    public static implicit operator Color(Color2 ec)
    {
        ec.GetRGB(out byte r, out byte g, out byte b, out byte a);
        return Color.FromArgb(a, r, g, b);
    }

    public static implicit operator Color2(Color c)
    {
        return FromUInt(c.ToUInt32());
    }

    /// <summary>
    /// Creates an RGB <see cref="Color2"/> from an unsigned integer
    /// </summary>
    /// <param name="num"></param>
    /// <returns></returns>
    public static Color2 FromUInt(uint num)
    {
        byte a = (byte)((num >> 24) & 0xFF);
        byte r = (byte)((num >> 16) & 0xFF);
        byte g = (byte)((num >> 8) & 0xFF);
        byte b = (byte)(num & 0xFF);

        return new Color2(r, g, b, a);
    }

    /// <summary>
    /// Creates an HSL <see cref="Color2"/> from the given float values
    /// </summary>
    /// <param name="hue">Hue, [0,360)</param>
    /// <param name="sat">Saturation, [0,1]</param>
    /// <param name="light">Value, [0,1]</param>
    /// <param name="alpha">Alpha, [0,1]</param>
    /// <returns>HSL <see cref="Color2"/></returns>
    public static Color2 FromHSLf(float hue, float sat, float light, float alpha = 1)
    {
        Color2 newColor = new Color2();
        newColor._cType = ColorType.HSL;
        newColor._c1 = hue == -1 ? 0 : float.Clamp(hue % 360, 0, 360);
        newColor._c2 = float.Clamp(sat, 0, 1);
        newColor._c3 = float.Clamp(light, 0, 1);
        newColor._alpha = float.Clamp(alpha, 0, 1);
        return newColor;
    }

    /// <summary>
    /// Lightens or darkens a color by a percentage of the current lightness
    /// </summary>
    /// <param name="percent"></param>
    /// <returns>HSL Color2 with the new lightness (old + (old * percent))</returns>
    public Color2 LightenPercent(float percent)
    {
        if (_cType != ColorType.HSL)
            return ToHSL().LightenPercent(percent);

        var l = _c3 < EPSILON ? percent : _c3 + (_c3 * percent);
        float.Clamp(l, 0, 1);

        return FromHSLf(_c1, _c2, l, _alpha);
    }


    public static void HSVToRGB(float hue, float sat, float val, out float r, out float g, out float b)
    {
        r = g = b = val;

        if (hue >= 0 && sat >= EPSILON)
        {
            hue = (hue / 360f) * 6f;

            var h = (int)hue;
            var v1 = val * (1f - sat);
            var v2 = val * (1f - sat * (hue - h));
            var v3 = val * (1f - sat * (1f - (hue - h)));

            switch (h)
            {
                case 0:
                    r = val;
                    g = v3;
                    b = v1;
                    break;

                case 1:
                    r = v2;
                    g = val;
                    b = v1;
                    break;

                case 2:
                    r = v1;
                    g = val;
                    b = v3;
                    break;

                case 3:
                    r = v1;
                    g = v2;
                    b = val;
                    break;

                case 4:
                    r = v3;
                    g = v1;
                    b = val;
                    break;

                case 5:
                    r = val;
                    g = v1;
                    b = v2;
                    break;
            }
        }
    }

    public static void RGBToHSV(float r, float g, float b, out float h, out float s, out float v)
    {
        var min = MathF.Min(r, MathF.Min(g, b));
        var max = MathF.Max(r, MathF.Max(g, b));
        var delta = max - min;

        h = 0;
        s = 0;
        v = max;

        if (delta > EPSILON)
        {
            s = delta / max;

            if (MathF.Abs(r - max) < EPSILON)
            {
                h = ((g - b) / delta);
            }
            else if (MathF.Abs(g - max) < EPSILON)
            {
                h = (2f + (b - r) / delta);
            }
            else
            {
                h = (4f + (r - g) / delta);
            }

            h *= 60;
        }

        if (h < 0)
            h += 360;
        else if (h >= 360)
            h -= 360;
    }

    public static void HSLToRGB(float h, float s, float l, out float r, out float g, out float b)
    {
        h /= 360f;

        r = l;
        g = l;
        b = l;

        //Adapted from SkiaSharp
        if (s > EPSILON)
        {
            float v2;
            if (l < 0.5f)
                v2 = l * (1 + s);
            else
                v2 = (l + s) - (s * l);

            var v1 = 2f * l - v2;

            static float HueToRGB(float v1, float v2, float vH)
            {
                if (vH < 0)
                    vH += 1f;
                if (vH > 1)
                    vH -= 1f;

                if ((6f * vH) < 1f)
                    return (v1 + (v2 - v1) * 6f * vH);
                if ((2f * vH) < 1f)
                    return (v2);
                if ((3f * vH) < 2f)
                    return (v1 + (v2 - v1) * ((2f / 3f) - vH) * 6f);
                return (v1);
            }

            r = HueToRGB(v1, v2, h + (1f / 3f));
            g = HueToRGB(v1, v2, h);
            b = HueToRGB(v1, v2, h - (1f / 3f));
        }
    }

    public static void RGBToHSL(float r, float g, float b, out float h, out float s, out float l)
    {
        var min = MathF.Min(r, MathF.Min(g, b));
        var max = MathF.Max(r, MathF.Max(g, b));
        var delta = max - min;

        h = 0;
        s = 0;
        l = (max + min) * 0.5f;

        if (delta > EPSILON)
        {
            if (l < 0.5)
                s = delta / (max + min);
            else
                s = delta / (2f - max - min);

            if (MathF.Abs(r - max) < EPSILON)
                h = ((g - b) / delta);
            else if (MathF.Abs(g - max) < EPSILON)
                h = (2 + (b - r) / delta);
            else if (MathF.Abs(b - max) < EPSILON)
                h = (4 + (r - g) / delta);

            h *= 60;
            if (h < 0)
                h += 360;
            else if (h >= 360)
                h -= 360;
        }
    }

    public static void HSVToHSL(float hsvSat, float val, out float hslSat, out float l)
    {
        l = val * (1 - hsvSat / 2f);
        hslSat = 0;

        if (l > EPSILON && MathF.Abs(1 - l) > EPSILON)
        {
            hslSat = 2 * (1 - (l / val));
        }
    }

    public static void HSLToHSV(float hslSat, float l, out float hsvSat, out float v)
    {
        v = l + hslSat * MathF.Min(l, 1 - l);
        hsvSat = v < EPSILON ? 0 : (2 * (1 - l / v));
    }

    public static void CMYKToRGB(float c, float m, float y, float k, out float r, out float g, out float b)
    {
        r = (1 - c) * (1 - k);
        g = (1 - m) * (1 - k);
        b = (1 - y) * (1 - k);
    }

    private const float EPSILON = 0.001f;
    private ColorType _cType;
    private float _alpha;
    private float _c1;//Red, Hue, or CMYK 'C'
    private float _c2;//Green, Saturation, or CMYK 'M'
    private float _c3;//Blue, Value, Lightness, or CMYK 'Y'
    private float _c4;//CMYK 'k' only, unused otherwise
}

/// <summary>
/// Special converter to auto convert Color2 to Avalonia.Media.Color
/// </summary>
public class Color2ToColorConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
    {
        return sourceType == typeof(Color);
    }

    public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
    {
        return destinationType == typeof(Color);
    }

    public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
    {
        if (value is Color c)
        {
            return Color2.FromUInt(c.ToUInt32());
        }
        return base.ConvertFrom(context, culture, value);
    }

    public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
    {
        if (value is Color2 c)
        {
            c.GetRGB(out byte r, out byte g, out byte b, out byte a);
            return new Color(a, r, g, b);
        }
        return base.ConvertTo(context, culture, value, destinationType);
    }
}
