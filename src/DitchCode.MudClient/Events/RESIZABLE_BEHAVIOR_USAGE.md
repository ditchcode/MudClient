# ResizableElementBehavior - Usage Guide

## Overview
The `ResizableElementBehavior` is a reusable WPF attached behavior that enables any UI element to be resizable and/or movable via mouse interactions. Users can drag the borders of elements to resize them and click-drag the center area to move them.

## Features
- ✅ Resize from all 8 directions (edges and corners)
- ✅ Move elements by dragging the center (non-border areas)
- ✅ Configurable border detection threshold
- ✅ Minimum size constraints
- ✅ Visual cursor feedback for resize directions
- ✅ Works with any UIElement that supports Canvas positioning

## Basic Usage

### In XAML

First, add the namespace reference:
```xaml
xmlns:events="clr-namespace:DitchCode.MudClient.Events"
```

Then apply the behavior to any element:
```xaml
<Border events:ResizableElementBehavior.IsResizable="True"
        Canvas.Left="50" Canvas.Top="50"
        Width="300" Height="200" />
```

## Attached Properties

### IsResizable
**Type:** `bool`  
**Default:** `false`  
**Description:** Enables the resizable behavior for the element.

```xaml
events:ResizableElementBehavior.IsResizable="True"
```

### BorderThreshold
**Type:** `double`  
**Default:** `10.0`  
**Description:** Distance in pixels from the edge where resize activation begins. Increase for easier targeting, decrease for more precise border detection.

```xaml
events:ResizableElementBehavior.BorderThreshold="10"
```

### MinWidth
**Type:** `double`  
**Default:** `50.0`  
**Description:** Minimum width the element can be resized to.

```xaml
events:ResizableElementBehavior.MinWidth="100"
```

### MinHeight
**Type:** `double`  
**Default:** `50.0`  
**Description:** Minimum height the element can be resized to.

```xaml
events:ResizableElementBehavior.MinHeight="100"
```

### IsMovable
**Type:** `bool`  
**Default:** `true`  
**Description:** Allows the element to be moved by dragging areas that are not on the border.

```xaml
events:ResizableElementBehavior.IsMovable="True"
```

## Complete Example

```xaml
<Canvas x:Name="MainCanvas" Background="White">
    <!-- Resizable window with both resize and move capabilities -->
    <Border BorderThickness="2" BorderBrush="Black" Background="LightGray"
            Canvas.Left="50" Canvas.Top="50"
            Width="300" Height="200"
            events:ResizableElementBehavior.IsResizable="True"
            events:ResizableElementBehavior.BorderThreshold="8"
            events:ResizableElementBehavior.MinWidth="100"
            events:ResizableElementBehavior.MinHeight="100"
            events:ResizableElementBehavior.IsMovable="True">
        <TextBlock Text="Drag the border to resize. Drag the center to move." 
                   Margin="10" TextWrapping="Wrap" />
    </Border>

    <!-- Resizable-only element (no moving) -->
    <Rectangle Fill="Blue" Opacity="0.5"
               Canvas.Left="400" Canvas.Top="50"
               Width="150" Height="150"
               events:ResizableElementBehavior.IsResizable="True"
               events:ResizableElementBehavior.IsMovable="False" />
</Canvas>
```

## Behavior Details

### Mouse Interactions
- **Hovering over border area:** Cursor changes to indicate resize direction (↔, ↕, ↖, ↗, etc.)
- **Dragging border:** Resizes the element from that edge/corner
- **Dragging center area:** Moves the element to a new position (if `IsMovable="True"`)

### Supported Resize Directions
- Left / Right (horizontal resize)
- Top / Bottom (vertical resize)
- TopLeft, TopRight, BottomLeft, BottomRight (diagonal corner resize)

### Cursor Indicators
- **↔ (SizeWE):** Left or right edge - horizontal resize
- **↕ (SizeNS):** Top or bottom edge - vertical resize
- **↖ (SizeNWSE):** TopLeft or BottomRight corner - diagonal resize
- **↗ (SizeNESW):** TopRight or BottomLeft corner - diagonal resize

## Code-Behind Usage (C#)

You can also set the behavior properties in code:

```csharp
using DitchCode.MudClient.Events;

// Enable resizing and moving on a control
ResizableElementBehavior.SetIsResizable(myControl, true);
ResizableElementBehavior.SetBorderThreshold(myControl, 12);
ResizableElementBehavior.SetMinWidth(myControl, 100);
ResizableElementBehavior.SetMinHeight(myControl, 100);
ResizableElementBehavior.SetIsMovable(myControl, true);
```

## Common Scenarios

### 1. Floating Window Panel
```xaml
<UserControl events:ResizableElementBehavior.IsResizable="True"
             events:ResizableElementBehavior.IsMovable="True"
             Canvas.Left="100" Canvas.Top="100"
             Width="400" Height="300" />
```

### 2. Fixed-Size Resizable Panel (No Moving)
```xaml
<Grid events:ResizableElementBehavior.IsResizable="True"
      events:ResizableElementBehavior.IsMovable="False"
      Canvas.Left="50" Canvas.Top="50"
      Width="500" Height="400" />
```

### 3. Resizable with Large Border Threshold (Easier to Target)
```xaml
<Border events:ResizableElementBehavior.IsResizable="True"
        events:ResizableElementBehavior.BorderThreshold="20"
        Canvas.Left="10" Canvas.Top="10"
        Width="200" Height="150" />
```

### 4. Strictly Sized Resizable Element
```xaml
<Canvas events:ResizableElementBehavior.IsResizable="True"
        events:ResizableElementBehavior.MinWidth="400"
        events:ResizableElementBehavior.MinHeight="300"
        Canvas.Left="0" Canvas.Top="0"
        Width="400" Height="300" />
```

## Technical Notes

- The behavior only works with elements inside a **Canvas panel**, as it relies on Canvas.Left and Canvas.Top for positioning.
- The element must be a `FrameworkElement` (or derived) to support cursor changes.
- The behavior uses `CaptureMouse()` and `ReleaseMouseCapture()` for accurate tracking during drag operations.
- Minimum size constraints are enforced to prevent the element from becoming too small to interact with.

## Integration with Existing Code

The behavior has replaced the hardcoded event handlers in `MainWindow.xaml.cs`. You can now:
1. Remove event handler declarations from XAML
2. Remove event handler methods from code-behind
3. Simply add the attached behavior properties to any element

No additional code-behind is required!
