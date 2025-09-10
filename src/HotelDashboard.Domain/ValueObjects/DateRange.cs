using System;
using System.Collections.Generic;

namespace HotelDashboard.Domain.ValueObjects
{
    /// <summary>
    /// Date range value object for bookings
    /// </summary>
    public record DateRange
    {
        public DateTime StartDate { get; }
        public DateTime EndDate { get; }
        
        public DateRange(DateTime startDate, DateTime endDate)
        {
            if (startDate >= endDate)
                throw new ArgumentException("Start date must be before end date");
                
            StartDate = startDate.Date;
            EndDate = endDate.Date;
        }
        
        public int TotalDays => (EndDate - StartDate).Days;
        
        public bool Contains(DateTime date)
        {
            var checkDate = date.Date;
            return checkDate >= StartDate && checkDate < EndDate;
        }
        
        public bool OverlapsWith(DateRange other)
        {
            return StartDate < other.EndDate && EndDate > other.StartDate;
        }
        
        public IEnumerable<DateTime> GetDates()
        {
            var current = StartDate;
            while (current < EndDate)
            {
                yield return current;
                current = current.AddDays(1);
            }
        }
        
        public override string ToString() => $"{StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd} ({TotalDays} days)";
    }
}
