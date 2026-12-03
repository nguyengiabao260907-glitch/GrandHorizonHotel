








namespace LapTrinhWeb_pro.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class ROOM
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ROOM()
        {
            this.BOOKING_DETAIL = new HashSet<BOOKING_DETAIL>();
        }
    
        public int room_id { get; set; }
        public int room_type_id { get; set; }
        public string room_number { get; set; }
        public int floor { get; set; }
        public string status { get; set; }
    
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BOOKING_DETAIL> BOOKING_DETAIL { get; set; }
        public virtual ROOM_TYPE ROOM_TYPE { get; set; }
    }
}
