using Xunit;

namespace DitchCode.AnsiEscapes.UnitTests;

public class AnsiStateTests
{
    [Fact]
    public void Display_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Display = AnsiDisplay.BOLD;
        Assert.Equal(AnsiDisplay.BOLD, state.Display);

        state.Display = AnsiDisplay.FAINT;
        Assert.Equal(AnsiDisplay.FAINT, state.Display);

        state.Display = AnsiDisplay.NORMAL;
        Assert.Equal(AnsiDisplay.NORMAL, state.Display);
    }

    [Fact]
    public void Display_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Display = (AnsiDisplay)999;
        Assert.Equal(AnsiDisplay.NORMAL, state.Display);
    }

    [Fact]
    public void Color_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Color = AnsiColor.RED;
        Assert.Equal(AnsiColor.RED, state.Color);

        state.Color = AnsiColor.BLUE;
        Assert.Equal(AnsiColor.BLUE, state.Color);

        state.Color = AnsiColor.DEFAULT;
        Assert.Equal(AnsiColor.DEFAULT, state.Color);
    }

    [Fact]
    public void Color_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Color = (AnsiColor)999;
        Assert.Equal(AnsiColor.DEFAULT, state.Color);
    }

    [Fact]
    public void BackgroundColor_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.BackgroundColor = AnsiBackgroundColor.GREEN;
        Assert.Equal(AnsiBackgroundColor.GREEN, state.BackgroundColor);

        state.BackgroundColor = AnsiBackgroundColor.BLACK;
        Assert.Equal(AnsiBackgroundColor.BLACK, state.BackgroundColor);
    }

    [Fact]
    public void BackgroundColor_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.BackgroundColor = (AnsiBackgroundColor)999;
        Assert.Equal(AnsiBackgroundColor.DEFAULT, state.BackgroundColor);
    }

    [Fact]
    public void Blink_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Blink = AnsiBlink.SLOW;
        Assert.Equal(AnsiBlink.SLOW, state.Blink);

        state.Blink = AnsiBlink.RAPID;
        Assert.Equal(AnsiBlink.RAPID, state.Blink);

        state.Blink = AnsiBlink.OFF;
        Assert.Equal(AnsiBlink.OFF, state.Blink);
    }

    [Fact]
    public void Blink_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Blink = (AnsiBlink)999;
        Assert.Equal(AnsiBlink.OFF, state.Blink);
    }

    [Fact]
    public void Underline_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Underline = AnsiUnderline.ON;
        Assert.Equal(AnsiUnderline.ON, state.Underline);

        state.Underline = AnsiUnderline.OFF;
        Assert.Equal(AnsiUnderline.OFF, state.Underline);
    }

    [Fact]
    public void Underline_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Underline = (AnsiUnderline)999;
        Assert.Equal(AnsiUnderline.OFF, state.Underline);
    }

    [Fact]
    public void StrikeThrough_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.StrikeThrough = AnsiStrikeThrough.ON;
        Assert.Equal(AnsiStrikeThrough.ON, state.StrikeThrough);

        state.StrikeThrough = AnsiStrikeThrough.OFF;
        Assert.Equal(AnsiStrikeThrough.OFF, state.StrikeThrough);
    }

    [Fact]
    public void StrikeThrough_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.StrikeThrough = (AnsiStrikeThrough)999;
        Assert.Equal(AnsiStrikeThrough.OFF, state.StrikeThrough);
    }

    [Fact]
    public void Font_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Font = AnsiFont.ALT_FIRST;
        Assert.Equal(AnsiFont.ALT_FIRST, state.Font);

        state.Font = AnsiFont.ALT_NINTH;
        Assert.Equal(AnsiFont.ALT_NINTH, state.Font);

        state.Font = AnsiFont.PRIMARY;
        Assert.Equal(AnsiFont.PRIMARY, state.Font);
    }

    [Fact]
    public void Font_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Font = (AnsiFont)999;
        Assert.Equal(AnsiFont.PRIMARY, state.Font);
    }

    [Fact]
    public void Italic_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Italic = AnsiItalic.ON;
        Assert.Equal(AnsiItalic.ON, state.Italic);

        state.Italic = AnsiItalic.OFF;
        Assert.Equal(AnsiItalic.OFF, state.Italic);
    }

    [Fact]
    public void Italic_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Italic = (AnsiItalic)999;
        Assert.Equal(AnsiItalic.OFF, state.Italic);
    }

    [Fact]
    public void Hidden_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Hidden = AnsiHidden.ON;
        Assert.Equal(AnsiHidden.ON, state.Hidden);

        state.Hidden = AnsiHidden.OFF;
        Assert.Equal(AnsiHidden.OFF, state.Hidden);
    }

    [Fact]
    public void Hidden_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Hidden = (AnsiHidden)999;
        Assert.Equal(AnsiHidden.OFF, state.Hidden);
    }

    [Fact]
    public void Inverse_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Inverse = AnsiInverse.ON;
        Assert.Equal(AnsiInverse.ON, state.Inverse);

        state.Inverse = AnsiInverse.OFF;
        Assert.Equal(AnsiInverse.OFF, state.Inverse);
    }

    [Fact]
    public void Inverse_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Inverse = (AnsiInverse)999;
        Assert.Equal(AnsiInverse.OFF, state.Inverse);
    }

    [Fact]
    public void Framed_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Framed = AnsiFramed.ON;
        Assert.Equal(AnsiFramed.ON, state.Framed);

        state.Framed = AnsiFramed.OFF;
        Assert.Equal(AnsiFramed.OFF, state.Framed);
    }

    [Fact]
    public void Framed_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Framed = (AnsiFramed)999;
        Assert.Equal(AnsiFramed.OFF, state.Framed);
    }

    [Fact]
    public void Encircled_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Encircled = AnsiEncircled.ON;
        Assert.Equal(AnsiEncircled.ON, state.Encircled);

        state.Encircled = AnsiEncircled.OFF;
        Assert.Equal(AnsiEncircled.OFF, state.Encircled);
    }

    [Fact]
    public void Encircled_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Encircled = (AnsiEncircled)999;
        Assert.Equal(AnsiEncircled.OFF, state.Encircled);
    }

    [Fact]
    public void Overlined_SetValidValue_StateAligns()
    {
        var state = new AnsiState();
        state.Overlined = AnsiOverlined.ON;
        Assert.Equal(AnsiOverlined.ON, state.Overlined);

        state.Overlined = AnsiOverlined.OFF;
        Assert.Equal(AnsiOverlined.OFF, state.Overlined);
    }

    [Fact]
    public void Overlined_SetInvalidValue_FallsBackToDefault()
    {
        var state = new AnsiState();
        state.Overlined = (AnsiOverlined)999;
        Assert.Equal(AnsiOverlined.OFF, state.Overlined);
    }
}
