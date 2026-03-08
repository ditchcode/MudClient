namespace DitchCode.AnsiEscapes;

public class AnsiState
{
    public AnsiDisplay Display
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiColor Color
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiBackgroundColor BackgroundColor
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiBlink Blink
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiUnderline Underline
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiStrikeThrough StrikeThrough
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiFont Font
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiItalic Italic
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiHidden Hidden
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiInverse Inverse
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiFramed Framed
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiEncircled Encircled
    {
        get => field;
        set => field = ValidateState(value);
    }

    public AnsiOverlined Overlined
    {
        get => field;
        set => field = ValidateState(value);
    }

    private TEnum ValidateState<TEnum>(TEnum value) where TEnum : struct, Enum
        => Enum.IsDefined(value) ? value : (TEnum)default;

    public void Reset()
    {
        Display = AnsiDisplay.NORMAL;
        Color = AnsiColor.DEFAULT;
        BackgroundColor = AnsiBackgroundColor.DEFAULT;
        Blink = AnsiBlink.OFF;
        Underline = AnsiUnderline.OFF;
        StrikeThrough = AnsiStrikeThrough.OFF;
        Font = AnsiFont.PRIMARY;
        Italic = AnsiItalic.OFF;
        Hidden = AnsiHidden.OFF;
        Inverse = AnsiInverse.OFF;
        Framed = AnsiFramed.OFF;
        Encircled = AnsiEncircled.OFF;
        Overlined = AnsiOverlined.OFF;
    }
}
