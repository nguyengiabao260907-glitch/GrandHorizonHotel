








namespace LapTrinhWeb_pro.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class PAYMENT
    {
        public int payment_id { get; set; }
        public int book_id { get; set; }
        public decimal amount { get; set; }
        public System.DateTime payment_date { get; set; }
        public string payment_method { get; set; }
    
        public virtual BOOKING BOOKING { get; set; }
    }
}
