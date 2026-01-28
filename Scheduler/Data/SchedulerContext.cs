using Microsoft.EntityFrameworkCore;
using Scheduler.Models;
using Scheduler.Services;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Scheduler.Data
{
    public class SchedulerContextFactory : IDesignTimeDbContextFactory<SchedulerContext>
    {
        public SchedulerContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SchedulerContext>();
            optionsBuilder.UseSqlite("Data Source=scheduler.db");

            return new SchedulerContext(optionsBuilder.Options);
        }
    }
    public class SchedulerContext : DbContext
    {
        public SchedulerContext(DbContextOptions<SchedulerContext> options) : base(options)
        {
        }
        public SchedulerContext() : base()
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Staff> Staffs { get; set; }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<CheckIn> CheckIns { get; set; }
        public virtual DbSet<Reminder> Reminders { get; set; }
        public virtual DbSet<Room> Rooms { get; set; }
        public virtual DbSet<Office> Offices { get; set; }
        public virtual DbSet<Classroom> Classrooms { get; set; }

        public virtual DbSet<TimeSlot> TimeSlots { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=scheduler.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("Role")
                .HasValue<Client>("Client")
                .HasValue<Staff>("Staff");

            modelBuilder.Entity<Staff>()
                .HasMany(s => s.ManagedEvents)
                .WithOne(e => e.Organizer)
                .HasForeignKey(e => e.OrganizerId)
                .OnDelete(DeleteBehavior.SetNull);


            modelBuilder.Entity<Room>()
                .HasDiscriminator<string>("RoomType")
                .HasValue<Classroom>("Classroom")
                .HasValue<Office>("Office");
            modelBuilder.Entity<Room>()
                .HasIndex(r => r.Name)
                .IsUnique();


            modelBuilder.Entity<Event>()
                .HasOne(e => e.Room)
                .WithMany(r => r.Events)
                .HasForeignKey(e => e.RoomId);

            modelBuilder.Entity<CheckIn>()
                .HasOne(ci => ci.Event)
                .WithMany(e => e.CheckIns)
                .HasForeignKey(ci => ci.EventId);

            modelBuilder.Entity<CheckIn>()
                .HasOne(ci => ci.User)
                .WithMany(u => u.CheckIns)
                .HasForeignKey(ci => ci.UserId);


            modelBuilder.Entity<Reminder>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reminders)
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Reminder>()
                .HasOne(r => r.Event)
                .WithMany(e => e.Reminders)
                .HasForeignKey(r => r.EventId);

            modelBuilder.Entity<TimeSlot>(entity =>
            {
                entity.HasOne(ts => ts.Room)
                    .WithMany(r => r.ReservedTimeSlots)
                    .HasForeignKey(ts => ts.RoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ts => ts.User)
                    .WithMany(u => u.ReservedTimeSlots)
                    .HasForeignKey(ts => ts.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Ignore<EventService>();
            modelBuilder.Ignore<UserService>();
            modelBuilder.Ignore<RoomService>();
            modelBuilder.Ignore<CheckInService>();
            modelBuilder.Ignore<ReminderService>();
            modelBuilder.Ignore<NotificationService>();

            base.OnModelCreating(modelBuilder);
        }
        public void RemoveTimeSlot(DateTime start, DateTime end, int? userId = null, int? roomId = null)
        {
            var slot = TimeSlots
                .FirstOrDefault(t => t.Start == start && 
                                t.End == end &&
                                t.UserId == userId && 
                                t.RoomId == roomId);
            
            if (slot != null)
            {
                TimeSlots.Remove(slot);
                
            }
        }
    }
}
