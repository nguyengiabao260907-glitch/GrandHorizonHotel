using System;
using System.Collections.Generic;
using System.Linq;

namespace LapTrinhWeb_pro.Models
{
    
    public class RoomTypeStat
    {
        public string PropertyName { get; set; }
        public string TypeName { get; set; }
        public int Total { get; set; }
        public int Available { get; set; }
        public int Booked { get; set; }
        
        public string BookedDetails { get; set; }
    }

    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    public static class RoomAvailability
    {
        
        public static bool IsRoomAvailable(HotelDbEntities db, int roomId,
            DateTime checkin, DateTime checkout)
        {
            return db.ROOMs.Any(r => r.room_id == roomId && r.status == "Available" &&
                !db.BOOKING_DETAIL.Any(d => d.room_id == r.room_id &&
                    d.BOOKING.check_in_date < checkout && checkin < d.BOOKING.check_out_date));
        }

        
        public static bool IsTypeAvailable(HotelDbEntities db, int roomTypeId,
            DateTime checkin, DateTime checkout)
        {
            return CountAvailableRooms(db, roomTypeId, checkin, checkout) > 0;
        }

        
        public static int CountAvailableRooms(HotelDbEntities db, int roomTypeId,
            DateTime checkin, DateTime checkout)
        {
            return db.ROOMs.Count(r => r.room_type_id == roomTypeId && r.status == "Available" &&
                !db.BOOKING_DETAIL.Any(d => d.room_id == r.room_id &&
                    d.BOOKING.check_in_date < checkout && checkin < d.BOOKING.check_out_date));
        }

        
        public static int CountRooms(HotelDbEntities db, int roomTypeId)
        {
            return db.ROOMs.Count(r => r.room_type_id == roomTypeId);
        }

        
        
        
        public static DateTime? GetRoomBookedUntil(HotelDbEntities db, int roomId)
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);
            return db.BOOKING_DETAIL
                .Where(d => d.room_id == roomId &&
                    d.BOOKING.check_in_date < tomorrow && today < d.BOOKING.check_out_date)
                .Select(d => (DateTime?)d.BOOKING.check_out_date)
                .Max();
        }
    }
}
