








namespace LapTrinhWeb_pro.Models
{
    using System;
    using System.Collections.Generic;
    
    public partial class GUEST_PREFERENCE
    {
        public int preference_id { get; set; }
        public int guest_id { get; set; }
        public string preference_category { get; set; }
    
        public virtual GUEST GUEST { get; set; }
    }
}
