namespace LapTrinhWeb_pro.Models
{
    
    
    
    
    public class BuffetItem
    {
        public int item_id { get; set; }
        public string name { get; set; }
        public string category { get; set; }
        public string description { get; set; }
        public decimal price { get; set; }
        public bool is_available { get; set; }
    }
}
