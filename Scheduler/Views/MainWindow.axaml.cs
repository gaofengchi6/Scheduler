using Avalonia.Controls;

namespace Scheduler.Views;

public partial class MainWindow : Window
{
    public static NotificationService NotificationService { get; private set; }
    public MainWindow()
    {
        
        InitializeComponent();
        NotificationService = new NotificationService(this);
    }
}