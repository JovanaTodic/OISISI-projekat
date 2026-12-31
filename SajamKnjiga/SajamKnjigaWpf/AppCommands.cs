using System.Windows.Input;

namespace SajamKnjigaWpf;

public static class AppCommands
{
    public static readonly RoutedUICommand Add = new("Dodaj", "Add", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.N, ModifierKeys.Control) });

    public static readonly RoutedUICommand Edit = new("Izmeni", "Edit", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.E, ModifierKeys.Control) });

    public static readonly RoutedUICommand Delete = new("Obriši", "Delete", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.Delete) });

    public static readonly RoutedUICommand Search = new("Pretraži", "Search", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.F, ModifierKeys.Control) });

    public static readonly RoutedUICommand Save = new("Sačuvaj", "Save", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.S, ModifierKeys.Control) });

    public static readonly RoutedUICommand Close = new("Zatvori", "Close", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.C, ModifierKeys.Control) });

    public static readonly RoutedUICommand OpenPosetioci = new("Posetioci", "OpenPosetioci", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.D1, ModifierKeys.Control) });

    public static readonly RoutedUICommand OpenAutori = new("Autori", "OpenAutori", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.D2, ModifierKeys.Control) });

    public static readonly RoutedUICommand OpenKnjige = new("Knjige", "OpenKnjige", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.D3, ModifierKeys.Control) });

    public static readonly RoutedUICommand OpenIzdavaci = new("Izdavači", "OpenIzdavaci", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.D4, ModifierKeys.Control) });

    public static readonly RoutedUICommand About = new("About", "About", typeof(AppCommands),
        new InputGestureCollection { new KeyGesture(Key.F1) });

    public static readonly RoutedUICommand PosetilacAutori = new("Autori posetioca", "PosetilacAutori", typeof(AppCommands),
    new InputGestureCollection { new KeyGesture(Key.W, ModifierKeys.Control) });

    public static readonly RoutedUICommand Srpski = new("Srpski", "Srpski", typeof(AppCommands),
    new InputGestureCollection { new KeyGesture(Key.R, ModifierKeys.Control) });

    public static readonly RoutedUICommand Engleski = new("English", "Engleski", typeof(AppCommands),
    new InputGestureCollection { new KeyGesture(Key.L, ModifierKeys.Control) });
}
