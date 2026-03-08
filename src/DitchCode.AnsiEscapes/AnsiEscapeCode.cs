namespace DitchCode.AnsiEscapes;

/// <summary>
/// https://ecma-international.org/wp-content/uploads/ECMA-48_5th_edition_june_1991.pdf
/// 8.3.117 SGR - SELECT GRAPHIC RENDITION
/// </summary>
public enum AnsiEscapeCode
{
    RESET = 0,
    DISPLAY_BOLD = 1,
    DISPLAY_FAINT = 2,
    ITALIC_ON = 3,
    UNDERLINE_ON = 4,
    BLINK_SLOW = 5,
    BLINK_RAPID = 6,
    INVERSE_ON = 7,
    HIDDEN_ON = 8,
    STRIKETHROUGH_ON = 9,
    FONT_PRIMARY = 10,
    FONT_ALT_FIRST = 11,
    FONT_ALT_SECOND = 12,
    FONT_ALT_THRID = 13,
    FONT_ALT_FOURTH = 14,
    FONT_ALT_FIFTH = 15,
    FONT_ALT_SiXTH = 16,
    FONT_ALT_SEVENTH = 17,
    FONT_ALT_EIGHTH = 18,
    FONT_ALT_NINTH = 19,
    UNDERLINE_DOUBLE = 21,
    DISPLAY_NORMAL = 22,
    ITALIC_OFF = 23,
    UNDERLINE_OFF = 24,
    BLINK_OFF = 25,
    INVERSE_OFF = 27,
    HIDDEN_OFF = 28,
    STRIKETHROUGH_OFF = 29,
    BLACK = 30,
    RED = 31,
    GREEN = 32,
    YELLOW = 33,
    BLUE = 34,
    MAGENTA = 35,
    CYAN = 36,
    WHITE = 37,
    DEFAULT = 39,
    BG_BLACK = 40,
    BG_RED = 41,
    BG_GREEN = 42,
    BG_YELLOW = 43,
    BG_BLUE = 44,
    BG_MAGENTA = 45,
    BG_CYAN = 46,
    BG_WHITE = 47,
    BG_DEFAULT = 49,
    FRAMED_ON = 51,
    ENCIRCLED_ON = 52,
    OVERLINED_ON = 53,
    FRAMED_OFF = 54,
    ENCIRCLED_OFF = 54, //same as FRAMED_OFF
    OVERLINED_OFF = 55,
}

public enum AnsiDisplay
{
    NORMAL,
    BOLD,
    FAINT
}

public enum AnsiUnderline
{
    OFF,
    ON
}

public enum AnsiStrikeThrough
{
    OFF,
    ON
}

public enum AnsiColor
{
    DEFAULT,
    BLACK,
    RED,
    GREEN,
    YELLOW,
    BLUE,
    MAGENTA,
    CYAN,
    WHITE
}

public enum AnsiBackgroundColor
{
    DEFAULT,
    BLACK,
    RED,
    GREEN,
    YELLOW,
    BLUE,
    MAGENTA,
    CYAN,
    WHITE
}

public enum AnsiFont
{
    PRIMARY,
    ALT_FIRST,
    ALT_SECOND,
    ALT_THRID,
    ALT_FOURTH,
    ALT_FIFTH,
    ALT_SIXTH,
    ALT_SEVENTH,
    ALT_EIGHTH,
    ALT_NINTH
}

public enum AnsiItalic
{
    OFF,
    ON
}

public enum AnsiHidden
{
    OFF,
    ON
}

public enum AnsiInverse
{
    OFF,
    ON
}

public enum AnsiBlink
{
    OFF,
    SLOW,
    RAPID
}

public enum AnsiFramed
{
    OFF,
    ON
}

public enum AnsiOverlined
{
    OFF,
    ON
}

public enum AnsiEncircled
{
    OFF,
    ON
}
