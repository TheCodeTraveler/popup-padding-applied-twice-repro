# The `Padding` and `Margin` of a view shown as a popup are applied twice

When `ShowPopup` gets a view that isn't a `Popup`, CommunityToolkit.Maui copies the view's `Padding` and `Margin` to the `Popup` it creates. The view keeps its own values, so each one counts twice.

Versions: CommunityToolkit.Maui 18.0.0, .NET MAUI 11.0.20, .NET SDK 11.

## Run

```bash
dotnet run -c Release -- bug
```

The program runs without a device or a MAUI workload. It shows the popup with .NET MAUI's layout and a label fixed at 100x20.

Expected (what the same values give on a `Popup`):

```text
ContentView with Padding=10: popup is 120x40
ContentView with Margin=40: popup is 130x50, margin around the popup 40
```

Actual:

```text
ContentView with Padding=10: popup is 140x60, margin around the popup 30
ContentView with Margin=40: popup is 210x130, margin around the popup 40
BUG REPRODUCED: the Padding and the Margin of the view are applied twice.
```

The control sets the same values on a `Popup`:

```bash
dotnet run -c Release -- control
```

```text
Popup with Padding=10: popup is 120x40, margin around the popup 30
Popup with Margin=40: popup is 130x50, margin around the popup 40
CONTROL OK: the Padding and the Margin of the Popup are applied once.
```

`bug` exits with 0 only while the bug is there, and `control` exits with 0 only when the sizes are right.
