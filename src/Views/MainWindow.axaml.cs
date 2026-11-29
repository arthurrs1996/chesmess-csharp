using Avalonia.Controls;
using ChessMess.ViewModels;

namespace ChessMess.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel model = new();

    public MainWindow()
    {
        InitializeComponent();
        model.Attach(this);
        DataContext = model;
        Opened += async (_, _) =>
        {
            try
            {
                await model.Start();
            }
            catch (Exception ex)
            {
                await MessageWindow.ShowError(this, ex.Message);
            }
        };
    }
}
