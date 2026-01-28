using System;
using System.Timers;
using Avalonia.Threading;
namespace Scheduler.Models
{
    public class Reminder
    {
        public int ReminderId { get; set; } 
        public DateTime NotifyTime { get; set; }
        public string Message { get; set; }
        private System.Timers.Timer? _timer; // Timer for reminder

        public Event Event {get;set;}
        public int EventId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } 

        public NotificationService NotificationService{ get; set; }

        public Reminder() {}

        public void SendReminder() { 
            Dispatcher.UIThread.Post(() => 
            {
                NotificationService.ShowNotification("Reminder", Message);
                Console.WriteLine($"🔔 Reminder: {Message}");
            });
        } 

        public bool IsReminderDue() { return DateTime.Now >= NotifyTime ;} // Check if it is time to send reminder

        public void StartReminder()
        {
            double timeToReminder = (NotifyTime - DateTime.Now).TotalMilliseconds;
            if (timeToReminder > 0)
            {
                _timer = new System.Timers.Timer(timeToReminder);
                _timer.Elapsed += OnTimedEvent;
                _timer.AutoReset = false;
                _timer.Start();
            }
            else
            {
                SendReminder();
            }
        }

        private void OnTimedEvent(object? sender, ElapsedEventArgs e)
        {
            SendReminder();
            _timer.Stop();
        }

        public void CancelReminder()
        {
            _timer?.Stop();
            _timer?.Dispose();
        }

    }

}
