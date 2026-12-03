








namespace LapTrinhWeb_pro.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class BOOKING
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public BOOKING()
        {
            this.BOOKING_DETAIL = new HashSet<BOOKING_DETAIL>();
            this.PAYMENTs = new HashSet<PAYMENT>();
            this.SERVICE_BOOKING = new HashSet<SERVICE_BOOKING>();
        }
    
        public int book_id { get; set; }
        public int guest_id { get; set; }
        public int property_id { get; set; }
        public System.DateTime check_in_date { get; set; }
        public System.DateTime check_out_date { get; set; }
        public decimal total_amount { get; set; }
    
        public virtual GUEST GUEST { get; set; }
        public virtual PROPERTY PROPERTY { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BOOKING_DETAIL> BOOKING_DETAIL { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PAYMENT> PAYMENTs { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SERVICE_BOOKING> SERVICE_BOOKING { get; set; }
    }
}
