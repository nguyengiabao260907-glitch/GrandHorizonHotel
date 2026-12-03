using System;
using System.Data.SqlClient;
using System.Linq;

namespace LapTrinhWeb_pro.Models
{
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    public static class BookingStatusHelper
    {
        public const string Unpaid = "Unpaid";
        public const string Paid = "Paid";
        public const string CheckedIn = "CheckedIn";
        public const string Completed = "Completed";

        
        
        
        
        public static string GetStatus(HotelDbEntities db, int bookId)
        {
            try
            {
                string value = db.Database.SqlQuery<string>(
                    "SELECT booking_status FROM dbo.BOOKING WHERE book_id = @id",
                    new SqlParameter("@id", bookId)).FirstOrDefault();
                if (string.IsNullOrWhiteSpace(value)) return Unpaid;
                string v = value.Trim();
                if (v == Unpaid || v == Paid || v == CheckedIn || v == Completed)
                    return v;
                return Unpaid;
            }
            catch (Exception)
            {
                return Unpaid;
            }
        }

        
        
        
        
        public static bool SetStatus(HotelDbEntities db, int bookId, string newStatus)
        {
            if (newStatus != Paid && newStatus != Unpaid) return false;
            try
            {
                string current = GetStatus(db, bookId);
                if (newStatus == Paid)
                {
                    if (current != Unpaid) return false;
                }
                else 
                {
                    if (current != Paid) return false;
                    DateTime? checkin = db.Database.SqlQuery<DateTime?>(
                        "SELECT check_in_date FROM dbo.BOOKING WHERE book_id = @id",
                        new SqlParameter("@id", bookId)).FirstOrDefault();
                    if (!checkin.HasValue || DateTime.Today >= checkin.Value.Date)
                        return false;
                }
                int rows = db.Database.ExecuteSqlCommand(
                    "UPDATE dbo.BOOKING SET booking_status = @st WHERE book_id = @id",
                    new SqlParameter("@st", newStatus),
                    new SqlParameter("@id", bookId));
                return rows > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        
        
        
        
        
        
        
        
        
        public static void RefreshStatus(HotelDbEntities db, BOOKING booking)
        {
            if (booking == null) return;
            try
            {
                string current = GetStatus(db, booking.book_id);
                DateTime today = DateTime.Today;
                string next = null;
                if (current == Unpaid && today >= booking.check_out_date.Date)
                    next = Completed;
                else if (current == Paid && today >= booking.check_out_date.Date)
                    next = Completed;
                else if (current == Paid && today >= booking.check_in_date.Date
                    && today < booking.check_out_date.Date)
                    next = CheckedIn;
                else if (current == CheckedIn && today >= booking.check_out_date.Date)
                    next = Completed;
                if (next != null)
                {
                    
                    
                    db.Database.ExecuteSqlCommand(
                        "UPDATE dbo.BOOKING SET booking_status = @st WHERE book_id = @id",
                        new SqlParameter("@st", next),
                        new SqlParameter("@id", booking.book_id));
                }
            }
            catch (Exception)
            {
                
                
            }
        }
    }
}
