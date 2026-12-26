using System;
using SeijiMan.Input;
using SeijiMan.Rendering;
using Microsoft.Xna.Framework;
using Xunit;

namespace SeijiMan.Tests;

public class TouchStickTests
{
    private static readonly Vector2 Start = new(300f, 400f);

    private readonly TouchStick _stick = new(TouchLayout.IsOnStick);

    private Vector2 Read(Vector2 position, bool started = false, int id = 1) =>
        _stick.Read(new[] { new TouchPoint(id, started, position) });

    [Fact]
    public void It_is_born_under_the_finger_and_a_trembling_finger_does_not_turn()
    {
        Assert.Equal(Vector2.Zero, Read(Start, started: true));
        Assert.Equal(Start, _stick.Center);
        Assert.Equal(Vector2.Zero, Read(Start + new Vector2(10f, -8f)));
        Assert.Equal(new Vector2(0.5f, 0f), Read(Start + new Vector2(TouchStick.Radius / 2f, 0f)));
    }

    [Fact]
    public void Turning_back_answers_at_once_however_far_the_finger_went()
    {
        Read(Start, started: true);
        Assert.Equal(1f, Read(Start + new Vector2(250f, 0f)).X, 3);

        Assert.True(Read(Start + new Vector2(250f - TouchStick.Radius - TouchStick.DeadZone - 1f, 0f)).X < 0f);
    }

    [Fact]
    public void The_pause_button_does_not_steer_and_a_new_swipe_starts_a_new_stick()
    {
        Read(TouchLayout.Pause, started: true);
        Assert.False(_stick.IsHeld);

        Read(Start, started: true);
        Assert.True(Read(Start + new Vector2(0f, -40f)).Y < 0f);
        Assert.Equal(Vector2.Zero, _stick.Read(Array.Empty<TouchPoint>()));

        Read(new Vector2(-60f, 200f), started: true, id: 2);
        Assert.True(Read(new Vector2(-20f, 200f), id: 2).X > 0f);
    }
}

public class TouchMenuButtonTests
{
    [Theory]
    [InlineData(0f, -60f, MenuButton.Up)]
    [InlineData(20f, 60f, MenuButton.Down)]
    [InlineData(-90f, 10f, MenuButton.Left)]
    [InlineData(40f, -30f, MenuButton.Right)]
    public void The_side_of_the_pad_gives_the_direction(float x, float y, MenuButton expected) =>
        Assert.Equal(expected, TouchLayout.MenuButtonAt(TouchLayout.MenuPad + new Vector2(x, y)));

    [Fact]
    public void The_middle_of_the_pad_and_the_rows_are_not_buttons()
    {
        Assert.Null(TouchLayout.MenuButtonAt(TouchLayout.MenuPad));
        for (var y = 0f; y < 720f; y += 4f)
        {
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(TouchLayout.RowsStart, y)));
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(TouchLayout.RowsStart + TouchLayout.MenuRoom, y)));
        }
    }

    [Fact]
    public void A_button_counts_once_per_press()
    {
        Assert.Equal(MenuButton.Confirm, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuConfirm) }));
        Assert.Equal(MenuButton.Back, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuBack) }));
        Assert.Null(TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, false, TouchLayout.MenuConfirm) }));
    }

    [Fact]
    public void Lowered_buttons_are_pressed_where_they_are_drawn()
    {
        var lowered = new[] { new TouchPoint(1, true, TouchLayout.MenuPad + new Vector2(0f, 60f + TouchLayout.LowMenuShift)) };

        Assert.Equal(MenuButton.Down, TouchLayout.PressedMenuButton(lowered, TouchLayout.LowMenuShift));
        Assert.True(TouchLayout.MenuPad.Y + TouchLayout.LowMenuShift + TouchLayout.MenuPadRadius <= 720f);
        Assert.True(TouchLayout.MenuConfirm.Y + TouchLayout.LowMenuShift + TouchLayout.MenuConfirmRadius <= 720f);
    }
}
