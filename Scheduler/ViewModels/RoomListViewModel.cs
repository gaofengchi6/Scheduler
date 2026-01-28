using System.Collections.ObjectModel;
using ReactiveUI;
using System.Reactive;
using Scheduler.Data;
using Scheduler.Models;
using System;
using System.Threading.Tasks;
using System.Reactive.Linq;
using Avalonia.Threading;
using Scheduler.Services;

namespace Scheduler.ViewModels
{
    public class RoomListViewModel : ViewModelBase
    {
        private readonly SchedulerContext _context;
        private Room? _selectedRoom;
        private string _statusMessage = "";
        private bool _isBusy;
        private bool _isAdding;
        private RoomType _addingRoomType;
        private string _newRoomName = string.Empty;
        private int _newRoomCapacity;
        private bool _newRoomIsLab;
        private bool _isOffice;
        private bool _isClassroomAndLab;
        private Department _newRoomDepartment = Department.General;

        public ObservableCollection<Room> Rooms { get; } = new();
        public Room? SelectedRoom
        {
            get => _selectedRoom;
            set 
            {
                this.RaiseAndSetIfChanged(ref _selectedRoom, value);
                this.RaisePropertyChanged(nameof(IsOffice));
                this.RaisePropertyChanged(nameof(IsClassroomAndLab));
                this.RaisePropertyChanged(nameof(DepartmentInfo));
                this.RaisePropertyChanged(nameof(TypeName));
            } 

        }
        private bool _isEditing;
        public bool IsEditing
        {
            get => _isEditing;
            set => this.RaiseAndSetIfChanged(ref _isEditing, value);
        }

        private string _editRoomName;
        public string EditRoomName
        {
            get => _editRoomName;
            set => this.RaiseAndSetIfChanged(ref _editRoomName, value);
        }

        private int _editRoomCapacity;
        public int EditRoomCapacity
        {
            get => _editRoomCapacity;
            set => this.RaiseAndSetIfChanged(ref _editRoomCapacity, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            private set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set => this.RaiseAndSetIfChanged(ref _isBusy, value);
        }

        public bool IsAdding
        {
            get => _isAdding;
            set => this.RaiseAndSetIfChanged(ref _isAdding, value);
        }

        public RoomType AddingRoomType
        {
            get => _addingRoomType;
            set => this.RaiseAndSetIfChanged(ref _addingRoomType, value);
        }

        public string NewRoomName
        {
            get => _newRoomName;
            set => this.RaiseAndSetIfChanged(ref _newRoomName, value);
        }
        public int NewRoomCapacity
        {
            get => _newRoomCapacity;
            set => this.RaiseAndSetIfChanged(ref _newRoomCapacity, value);
        }

        public bool NewRoomIsLab
        {
            get => _newRoomIsLab;
            set => this.RaiseAndSetIfChanged(ref _newRoomIsLab, value);
        }

        public Department NewRoomDepartment
        {
            get => _newRoomDepartment;
            set => this.RaiseAndSetIfChanged(ref _newRoomDepartment, value);
        }

        public Department[] AllDepartments => Enum.GetValues<Department>();

        public string? DepartmentInfo => 
            SelectedRoom is Office office ? $"Department: {office.Department}" : null;
        public string TypeName => SelectedRoom switch
        {
            Office => "Office",
            Classroom c => c.IsLab ? "Classroom (Lab)" : "Classroom",
            _ => "Unknown"
        };
        public bool IsStaff => CurrentUser is Staff;
        public bool IsOffice 
        {
            get => SelectedRoom is Office;
            set => this.RaiseAndSetIfChanged(ref _isOffice, value);
        } 
        public bool IsClassroomAndLab 
        {
            get => SelectedRoom is Classroom {IsLab: true };
            set => this.RaiseAndSetIfChanged(ref _isClassroomAndLab, value);
        }
        public ReactiveCommand<Unit, Unit> StartAddOfficeCommand { get; }
        public ReactiveCommand<Unit, Unit> StartAddClassroomCommand { get; }
        public ReactiveCommand<Unit, Unit> ConfirmAddCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelAddCommand { get; }
        public ReactiveCommand<Unit, Unit> DeleteRoomCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelEditCommand { get; }
        public ReactiveCommand<Unit, Unit> SaveEditCommand { get; }
        public ReactiveCommand<Unit, Unit> StartEditCommand { get; }
        

        private User? CurrentUser { get; }

        public RoomListViewModel(SchedulerContext context, User user)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            CurrentUser = user?? throw new ArgumentNullException(nameof(user));

            StartAddOfficeCommand = ReactiveCommand.Create(StartAddingOffice);
            StartAddClassroomCommand = ReactiveCommand.Create(StartAddingClassroom);
            ConfirmAddCommand = ReactiveCommand.CreateFromTask(ConfirmAddAsync, 
                this.WhenAnyValue(
                    x => x.NewRoomName,
                    x => x.NewRoomCapacity,
                    (name, capacity) => !string.IsNullOrWhiteSpace(name) && capacity > 0));
            CancelAddCommand = ReactiveCommand.Create(CancelAdding);

            DeleteRoomCommand = ReactiveCommand.CreateFromTask(DeleteRoomAsync,
                this.WhenAnyValue(x => x.SelectedRoom, x => x.IsStaff, x => x.IsBusy,
                    (room, isStaff, busy) => room != null && isStaff && !busy));
            StartEditCommand = ReactiveCommand.Create(StartEditing,
            this.WhenAnyValue(x => x.SelectedRoom, x => x.IsStaff, (room, staff) => room != null && staff));

            SaveEditCommand = ReactiveCommand.CreateFromTask(SaveEditAsync,
                this.WhenAnyValue(x => x.IsEditing, x => x.EditRoomName, x => x.EditRoomCapacity,
                    (editing, name, cap) => editing && !string.IsNullOrWhiteSpace(name) && cap > 0));

            CancelEditCommand = ReactiveCommand.Create(() =>
            {
                IsEditing = false;
                StatusMessage = "Edit canceled.";
            });
            Dispatcher.UIThread.Post(async () => await LoadRoomsAsync());
        }

        // Save Edit
        private async Task SaveEditAsync()
        {
            if (SelectedRoom == null) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Saving changes...";

                SelectedRoom.Name = EditRoomName;
                SelectedRoom.Capacity = EditRoomCapacity;

                await Task.Run(() =>
                {
                    _context.Rooms.Update(SelectedRoom);
                    _context.SaveChanges();
                });

                // Refresh rooms
                var index = Rooms.IndexOf(SelectedRoom);
                Rooms[index] = SelectedRoom;
                IsEditing = false;
                Rooms.Clear();
                foreach (var room in RoomService.GetAllRooms(_context))
                {
                    Rooms.Add(room);
                }
                StatusMessage = "Room updated successfully.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error updating room: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
        // set starting status
        public void StartEditing()
        {
            if (SelectedRoom == null) return;
            EditRoomName = SelectedRoom.Name;
            EditRoomCapacity = SelectedRoom.Capacity;
            IsEditing = true;
        }


        

    

        private void StartAddingOffice()
        {
            AddingRoomType = RoomType.Office;
            NewRoomName = "New Office";
            NewRoomCapacity = 5;
            NewRoomDepartment = Department.General;
            IsAdding = true;
        }

        private void StartAddingClassroom()
        {
            AddingRoomType = RoomType.Classroom;
            NewRoomName = "New Classroom";
            NewRoomCapacity = 30;
            NewRoomIsLab = false;
            IsAdding = true;
        }
        private void CancelAdding()
        {
            IsAdding = false;
            StatusMessage = "Add cancelled";
        }

        private async Task ConfirmAddAsync()
        {
            try
            {
                IsBusy = true;
                StatusMessage = $"Adding new {AddingRoomType}...";
                Room newRoom = AddingRoomType switch
                {
                    RoomType.Office => new Office 
                    { 
                        Name = NewRoomName,
                        Capacity = NewRoomCapacity,
                        Department = NewRoomDepartment
                    },
                    _ => new Classroom
                    {
                        Name = NewRoomName,
                        Capacity = NewRoomCapacity,
                        IsLab = NewRoomIsLab
                    }
                };
                await Task.Run(() =>
                {
                    _context.Rooms.Add(newRoom);
                    _context.SaveChanges();
                });

                Rooms.Add(newRoom);
                SelectedRoom = newRoom;
                IsAdding = false;
                StatusMessage = $"{AddingRoomType} added successfully";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error adding {AddingRoomType}: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadRoomsAsync()
        {
            try
            {
                IsBusy = true;
                StatusMessage = "Loading rooms...";
                
                var rooms = await Task.Run(() => RoomService.GetAllRooms(_context));
                
                Rooms.Clear();
                foreach (var room in rooms)
                {
                    Rooms.Add(room);
                }
                
                StatusMessage = $"Loaded {Rooms.Count} rooms";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading rooms: {ex.Message}";
            }
            finally
            {
            IsBusy = false;
            }
        }

        private async Task DeleteRoomAsync()
        {
            if (SelectedRoom == null) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Deleting room...";
                
                var roomToDelete = SelectedRoom;
                var roomName = roomToDelete.Name;

                await Task.Run(() =>
                {
                    _context.Rooms.Remove(roomToDelete);
                    _context.SaveChanges();
                });

                Rooms.Remove(roomToDelete);
                SelectedRoom = null;
                StatusMessage = $"Deleted room: {roomName}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error deleting room: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }


        public string GetRoomType(Room room)
        {
            return room switch
            {
                Office => "Office",
                Classroom c => c.IsLab ? "Classroom (Lab)" : "Classroom",
                _ => "Unknown"
            };
        }
    }
}