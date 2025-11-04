using System;
using Avalonia.Controls;
using Learn.ViewModels;

namespace Learn.Views;

public partial class MainWindow : Window
{
    public MainWindowViewModel? ViewModel { get; }
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private void MarkdownEditor_TextChanged(object? sender, EventArgs e)
    {
        if (sender is AvaloniaEdit.TextEditor editor)
        {
            ViewModel!.MarkdownText = editor.Text;
        }
    }
}