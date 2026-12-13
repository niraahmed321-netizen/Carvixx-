using System;
using System.Collections.Generic;
using Carvixx.Data;
using Carvixx.DataStructures;
using Carvixx.Enums;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Managers
{
    // What an undo entry describes.
    public enum BookingActionType
    {
        Create,
        Process,
        Cancel
    }

    // One step that can be undone and redone. It keeps the booking itself, so undo restores the real
    // record (status and services), not just the text on the screen.
    public class BookingAction
    {
        public BookingActionType Type { get; set; }

        public Booking Booking { get; set; } = null!;

        public BookingStatus PreviousStatus { get; set; }

        public BookingStatus NewStatus { get; set; }

        // The BookingService rows this booking was created with, so undo can take them out again.
        public List<BookingService> Lines { get; set; } = new List<BookingService>();

        public string Text { get; set; } = "";
    }

    // Bookings and the two queues (Part 4).
    // Normal priority bookings wait in the team's LinkedQueue; High and Emergency bookings wait in
    // the team's PriorityQueue, urgent first and first in, first out inside the same priority.
    // Undo and redo use two CustomStack<BookingAction>. Nothing here re-implements a data structure.
    public class BookingManager
    {
        private readonly ApplicationState state;

        public BookingManager(ApplicationState state)
        {
            this.state = state ?? new ApplicationState();
            RebuildQueues();
        }

        public List<Booking> All
        {
            get { return state.Bookings; }
        }

        public LinkedQueue<Booking> StandardQueue { get; private set; } = new LinkedQueue<Booking>();

        public PriorityQueue<Booking> ExpressQueue { get; private set; } = new PriorityQueue<Booking>();

        public CustomStack<BookingAction> UndoStack { get; } = new CustomStack<BookingAction>();

        public CustomStack<BookingAction> RedoStack { get; } = new CustomStack<BookingAction>();

        public bool CanUndo
        {
            get { return !UndoStack.IsEmpty(); }
        }

        public bool CanRedo
        {
            get { return !RedoStack.IsEmpty(); }
        }

        // Counted from the records, so the numbers always match what the queues hold.
        public int StandardCount
        {
            get { return CountWaiting(ServicePriority.Normal, true); }
        }

        public int ExpressCount
        {
            get { return CountWaiting(ServicePriority.Normal, false); }
        }

        // High adds 10% and Emergency adds 25% to the service price (simulated).
        public static double PriorityFeeRate(ServicePriority priority)
        {
            if (priority == ServicePriority.Emergency) return 0.25;
            if (priority == ServicePriority.High) return 0.10;
            return 0;
        }

        public static string PriorityFeeLabel(ServicePriority priority)
        {
            if (priority == ServicePriority.Emergency) return " (Emergency +25%)";
            if (priority == ServicePriority.High) return " (High +10%)";
            return " (Normal)";
        }

        // ---------- create ----------
        public Booking CreateBooking(User? user, Vehicle? vehicle, ServiceCenter? center, List<Service> services,
                                     ServicePriority priority, DateTime appointmentDate)
        {
            Booking booking = new Booking
            {
                Id = IdGenerator.GenerateId(state.Bookings, b => b.Id),
                UserId = user == null ? 0 : user.Id,
                VehicleId = vehicle == null ? 0 : vehicle.Id,
                ServiceCenterId = center == null ? 0 : center.Id,
                BookingDate = appointmentDate.Date,
                Status = BookingStatus.Pending
            };

            state.Bookings.Add(booking);

            List<BookingService> lines = new List<BookingService>();

            foreach (Service service in services)
            {
                BookingService line = new BookingService
                {
                    Id = IdGenerator.GenerateId(state.BookingServices, l => l.Id),
                    BookingId = booking.Id,
                    ServiceId = service.Id,
                    Priority = priority
                };

                state.BookingServices.Add(line);
                lines.Add(line);
            }

            Record(new BookingAction
            {
                Type = BookingActionType.Create,
                Booking = booking,
                PreviousStatus = BookingStatus.Cancelled,
                NewStatus = BookingStatus.Pending,
                Lines = lines,
                Text = "Booking " + booking.Id + " created"
            });

            RebuildQueues();
            AppState.Save();
            return booking;
        }

        // Used by the Center Details page (Member 3), which has no date picker yet.
        public Booking CreateBooking(User? user, Vehicle? vehicle, ServiceCenter? center, List<Service> services,
                                     ServicePriority priority)
        {
            return CreateBooking(user, vehicle, center, services, priority, DateTime.Today);
        }

        // ---------- process the queues ----------
        public Booking? ProcessNextExpress()
        {
            if (ExpressQueue.IsEmpty()) return null;

            return Process(ExpressQueue.Dequeue(), "express");
        }

        public Booking? ProcessNextStandard()
        {
            if (StandardQueue.IsEmpty()) return null;

            return Process(StandardQueue.Dequeue(), "standard");
        }

        private Booking Process(Booking booking, string queueName)
        {
            BookingAction action = Snapshot(booking, BookingActionType.Process, BookingStatus.Confirmed,
                                            "Processed " + booking.Id + " from the " + queueName + " queue");

            booking.Status = BookingStatus.Confirmed;
            Record(action);
            RebuildQueues();
            AppState.Save();
            return booking;
        }

        // Used by the Tracking page: Confirmed -> InProgress -> Completed (can be undone).
        public bool Advance(Booking booking)
        {
            BookingStatus next;
            if (booking.Status == BookingStatus.Confirmed) next = BookingStatus.InProgress;
            else if (booking.Status == BookingStatus.InProgress) next = BookingStatus.Completed;
            else return false;

            BookingAction action = Snapshot(booking, BookingActionType.Process, next,
                                            "Booking " + booking.Id + " is now " + next);
            booking.Status = next;
            Record(action);
            RebuildQueues();
            AppState.Save();
            return true;
        }

        public void ClearHistory()
        {
            while (UndoStack.TryPop(out _)) { }
            RedoStack.Clear();
        }

        public bool Cancel(int bookingId)
        {
            Booking? booking = Find(bookingId);
            if (booking == null) return false;
            if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.Confirmed) return false;

            BookingAction action = Snapshot(booking, BookingActionType.Cancel, BookingStatus.Cancelled,
                                            "Cancelled " + booking.Id);

            booking.Status = BookingStatus.Cancelled;
            Record(action);
            RebuildQueues();
            AppState.Save();
            return true;
        }

        // ---------- undo / redo ----------
        public string? Undo()
        {
            if (!UndoStack.TryPop(out BookingAction action)) return null;

            if (action.Type == BookingActionType.Create)
            {
                state.Bookings.Remove(action.Booking);

                foreach (BookingService line in action.Lines)
                    state.BookingServices.Remove(line);
            }
            else
            {
                action.Booking.Status = action.PreviousStatus;

                if (!state.Bookings.Contains(action.Booking))
                    state.Bookings.Add(action.Booking);
            }

            RedoStack.Push(action);
            RebuildQueues();
            AppState.Save();
            return action.Text;
        }

        public string? Redo()
        {
            if (!RedoStack.TryPop(out BookingAction action)) return null;

            if (action.Type == BookingActionType.Create)
            {
                if (!state.Bookings.Contains(action.Booking))
                    state.Bookings.Add(action.Booking);

                foreach (BookingService line in action.Lines)
                    if (!state.BookingServices.Contains(line))
                        state.BookingServices.Add(line);
            }
            else
            {
                action.Booking.Status = action.NewStatus;

                if (!state.Bookings.Contains(action.Booking))
                    state.Bookings.Add(action.Booking);
            }

            UndoStack.Push(action);
            RebuildQueues();
            AppState.Save();
            return action.Text;
        }

        private BookingAction Snapshot(Booking booking, BookingActionType type, BookingStatus newStatus, string text)
        {
            return new BookingAction
            {
                Type = type,
                Booking = booking,
                PreviousStatus = booking.Status,
                NewStatus = newStatus,
                Lines = Lines(booking),
                Text = text
            };
        }

        private void Record(BookingAction action)
        {
            UndoStack.Push(action);
            RedoStack.Clear();
        }

        // ---------- lookups ----------
        public Booking? Find(int bookingId)
        {
            foreach (Booking booking in state.Bookings)
                if (booking.Id == bookingId)
                    return booking;

            return null;
        }

        public List<Booking> ForUser(int userId)
        {
            List<Booking> list = new List<Booking>();

            foreach (Booking booking in state.Bookings)
                if (booking.UserId == userId)
                    list.Add(booking);

            return list;
        }

        // Bookings of this customer that are not cancelled (used by tracking and reviews).
        public List<Booking> ActiveFor(int userId)
        {
            List<Booking> list = new List<Booking>();

            foreach (Booking booking in state.Bookings)
            {
                if (booking.UserId != userId) continue;
                if (booking.Status == BookingStatus.Cancelled) continue;

                list.Add(booking);
            }

            return list;
        }

        public List<Booking> Search(int userId, string text)
        {
            List<Booking> found = new List<Booking>();
            text = (text ?? "").Trim();

            foreach (Booking booking in state.Bookings)
            {
                if (userId > 0 && booking.UserId != userId) continue;

                if (text.Length == 0)
                {
                    found.Add(booking);
                    continue;
                }

                bool hit = booking.Id.ToString().Contains(text, StringComparison.OrdinalIgnoreCase)
                           || CustomerName(booking).Contains(text, StringComparison.OrdinalIgnoreCase)
                           || VehicleText(booking).Contains(text, StringComparison.OrdinalIgnoreCase)
                           || CenterName(booking).Contains(text, StringComparison.OrdinalIgnoreCase)
                           || ServiceNames(booking).Contains(text, StringComparison.OrdinalIgnoreCase)
                           || booking.Status.ToString().Contains(text, StringComparison.OrdinalIgnoreCase)
                           || PriorityOf(booking).ToString().Contains(text, StringComparison.OrdinalIgnoreCase);

                if (hit) found.Add(booking);
            }

            return found;
        }

        public int CountByStatus(BookingStatus status)
        {
            int count = 0;

            foreach (Booking booking in state.Bookings)
                if (booking.Status == status)
                    count++;

            return count;
        }

        // ---------- the services of one booking ----------
        public List<BookingService> Lines(Booking? booking)
        {
            List<BookingService> lines = new List<BookingService>();

            if (booking == null) return lines;

            foreach (BookingService line in state.BookingServices)
                if (line.BookingId == booking.Id)
                    lines.Add(line);

            return lines;
        }

        public List<Service> ServicesOf(Booking? booking)
        {
            List<Service> services = new List<Service>();

            foreach (BookingService line in Lines(booking))
            {
                Service? service = AppState.FindService(line.ServiceId);

                if (service != null) services.Add(service);
            }

            return services;
        }

        // The urgent priority of the booking: the highest priority of its services.
        public ServicePriority PriorityOf(Booking? booking)
        {
            ServicePriority best = ServicePriority.Normal;

            if (booking == null) return best;

            foreach (BookingService line in Lines(booking))
                if (line.Priority > best)
                    best = line.Priority;

            return best;
        }

        public double ServicesTotal(Booking? booking)
        {
            double total = 0;

            foreach (Service service in ServicesOf(booking))
                total += service.Price;

            return total;
        }

        public double PriorityFee(Booking? booking)
        {
            return Math.Round(ServicesTotal(booking) * PriorityFeeRate(PriorityOf(booking)), 2);
        }

        public double TotalPrice(Booking? booking)
        {
            return ServicesTotal(booking) + PriorityFee(booking);
        }

        public int TotalMinutes(Booking? booking)
        {
            int minutes = 0;

            foreach (Service service in ServicesOf(booking))
                minutes += service.Duration;

            return minutes;
        }

        public string ServiceNames(Booking? booking)
        {
            List<string> names = new List<string>();

            foreach (Service service in ServicesOf(booking))
                names.Add(service.Name);

            return string.Join(" + ", names);
        }

        // Short text for tables: "Oil Change (+2 more)".
        public string ServiceSummary(Booking? booking)
        {
            List<Service> services = ServicesOf(booking);

            if (services.Count == 0) return "-";
            if (services.Count == 1) return services[0].Name;

            return services[0].Name + " (+" + (services.Count - 1) + " more)";
        }

        // ---------- display names (the models only keep int Ids) ----------
        public string CustomerName(Booking? booking)
        {
            if (booking == null) return "-";

            return AppState.UserName(booking.UserId);
        }

        public string VehicleText(Booking? booking)
        {
            if (booking == null) return "-";

            return VehicleManager.Describe(AppState.FindVehicle(booking.VehicleId));
        }

        public string CenterName(Booking? booking)
        {
            if (booking == null) return "-";

            return AppState.CenterName(booking.ServiceCenterId);
        }

        // ---------- sorting (hand written merge sort) ----------
        public List<Booking> Sort(List<Booking> list, string sortKey)
        {
            Comparison<Booking> compare;

            switch (sortKey)
            {
                case "Oldest first":
                    compare = (a, b) =>
                    {
                        int byDate = a.BookingDate.CompareTo(b.BookingDate);
                        return byDate != 0 ? byDate : a.Id.CompareTo(b.Id);
                    };
                    break;

                case "Status":
                    compare = (a, b) =>
                    {
                        int byStatus = a.Status.CompareTo(b.Status);
                        return byStatus != 0 ? byStatus : b.BookingDate.CompareTo(a.BookingDate);
                    };
                    break;

                case "Priority":
                    compare = (a, b) =>
                    {
                        int byPriority = PriorityOf(b).CompareTo(PriorityOf(a));
                        return byPriority != 0 ? byPriority : a.BookingDate.CompareTo(b.BookingDate);
                    };
                    break;

                case "Center":
                    compare = (a, b) => string.Compare(CenterName(a), CenterName(b), StringComparison.OrdinalIgnoreCase);
                    break;

                default:
                    compare = (a, b) =>
                    {
                        int byDate = b.BookingDate.CompareTo(a.BookingDate);
                        return byDate != 0 ? byDate : b.Id.CompareTo(a.Id);
                    };
                    break;
            }

            return MergeSort(list, compare);
        }

        public static List<Booking> MergeSort(List<Booking> list, Comparison<Booking> compare)
        {
            if (list.Count <= 1) return new List<Booking>(list);

            int mid = list.Count / 2;
            List<Booking> left = MergeSort(list.GetRange(0, mid), compare);
            List<Booking> right = MergeSort(list.GetRange(mid, list.Count - mid), compare);

            List<Booking> result = new List<Booking>(list.Count);
            int i = 0;
            int j = 0;

            while (i < left.Count && j < right.Count)
                result.Add(compare(left[i], right[j]) <= 0 ? left[i++] : right[j++]);

            while (i < left.Count) result.Add(left[i++]);
            while (j < right.Count) result.Add(right[j++]);

            return result;
        }

        // ---------- queues ----------
        // Rebuilds both queues from the records, so the queues always match the saved bookings.
        public void RebuildQueues()
        {
            StandardQueue = new LinkedQueue<Booking>();
            ExpressQueue = new PriorityQueue<Booking>();

            List<Booking> waiting = new List<Booking>();

            foreach (Booking booking in state.Bookings)
                if (booking.Status == BookingStatus.Pending)
                    waiting.Add(booking);

            // Oldest first, so bookings with the same priority stay first in, first out.
            waiting = MergeSort(waiting, (a, b) =>
            {
                int byDate = a.BookingDate.CompareTo(b.BookingDate);
                return byDate != 0 ? byDate : a.Id.CompareTo(b.Id);
            });

            foreach (Booking booking in waiting)
            {
                ServicePriority priority = PriorityOf(booking);

                if (priority == ServicePriority.Normal)
                    StandardQueue.Enqueue(booking);
                else
                    ExpressQueue.Enqueue(booking, priority);
            }
        }

        // Called by tracking, payment and reviews after they change a booking.
        public void Update(Booking? booking)
        {
            RebuildQueues();
            AppState.Save();
        }

        private int CountWaiting(ServicePriority normal, bool standard)
        {
            int count = 0;

            foreach (Booking booking in state.Bookings)
            {
                if (booking.Status != BookingStatus.Pending) continue;

                bool isNormal = PriorityOf(booking) == normal;

                if (standard == isNormal) count++;
            }

            return count;
        }
    }
}
