








namespace LapTrinhWeb_pro.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class SERVICE_BOOKING
    {
        public int service_booking_id { get; set; }
        public int book_id { get; set; }
        public int service_id { get; set; }
    
        public virtual BOOKING BOOKING { get; set; }
        public virtual SERVICE SERVICE { get; set; }
    }
}
