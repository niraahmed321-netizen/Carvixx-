using System;
using System.Collections.Generic;
using Carvixx.Data;
using Carvixx.DataStructures;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Managers
{
    // Member 5: 1 point for every 10 EGP paid (minimum 10), once per booking.
    public class RewardManager
    {
        public int Award(Booking booking, double amount)
        {
            foreach (RewardEntry entry in AppState.Rewards)
                if (entry.BookingId == booking.Id && entry.UserId == booking.UserId) return 0;

            int points = Math.Max(10, (int)(amount / 10));

            AppState.Rewards.Add(new RewardEntry
            {
                Id = IdGenerator.GenerateId(AppState.Rewards, r => r.Id),
                UserId = booking.UserId,
                BookingId = booking.Id,
                Points = points,
                CreatedAt = DateTime.Now
            });

            AppState.Save();
            return points;
        }

        public int TotalPoints(int userId)
        {
            int total = 0;
            foreach (RewardEntry entry in AppState.Rewards)
                if (entry.UserId == userId) total += entry.Points;
            return total;
        }

        // Linked list with insert at the head, so the newest activity comes first.
        public CustomLinkedList<RewardEntry> Recent(int userId)
        {
            CustomLinkedList<RewardEntry> list = new CustomLinkedList<RewardEntry>();

            foreach (RewardEntry entry in AppState.Rewards)
            {
                if (entry.UserId != userId) continue;
                Node<RewardEntry> node = new Node<RewardEntry>(entry);
                node.Next = list.Head;
                list.Head = node;
            }

            return list;
        }
    }
}
