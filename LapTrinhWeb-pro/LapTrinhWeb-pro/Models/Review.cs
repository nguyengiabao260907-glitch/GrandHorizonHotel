using System;

namespace LapTrinhWeb_pro.Models
{
    
    
    
    
    public class Review
    {
        public int review_id { get; set; }
        public int room_type_id { get; set; }
        public int guest_id { get; set; }
        public int rating { get; set; }
        public string comment { get; set; }
        public DateTime created_date { get; set; }
        public string GuestFirstName { get; set; }
        public string GuestLastName { get; set; }

        public string GuestName
        {
            get { return ((GuestFirstName ?? "") + " " + (GuestLastName ?? "")).Trim(); }
        }
    }
}
