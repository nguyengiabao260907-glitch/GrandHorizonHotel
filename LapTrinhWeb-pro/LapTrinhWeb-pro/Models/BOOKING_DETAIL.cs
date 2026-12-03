








namespace LapTrinhWeb_pro.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class BOOKING_DETAIL
    {
        public int booking_detail_id { get; set; }
        public int book_id { get; set; }
        public int room_id { get; set; }
    
        public virtual BOOKING BOOKING { get; set; }
        public virtual ROOM ROOM { get; set; }
    }
}
