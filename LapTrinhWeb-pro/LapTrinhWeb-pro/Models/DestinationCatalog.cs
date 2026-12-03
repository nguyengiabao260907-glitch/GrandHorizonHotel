using System.Collections.Generic;

namespace LapTrinhWeb_pro.Models
{
    
    
    
    public class DestinationInfo
    {
        public int PropertyId { get; set; }
        public string Description { get; set; }
        public string BestSeason { get; set; }
        public string ImageUrl { get; set; }
    }

    public static class DestinationCatalog
    {
        public static readonly Dictionary<int, DestinationInfo> ByPropertyId =
            new Dictionary<int, DestinationInfo>
        {
            {
                1, new DestinationInfo
                {
                    PropertyId = 1,
                    Description = "Khách sạn bên bờ biển Đà Nẵng, gần bãi biển Mỹ Khê và cầu Rồng.",
                    BestSeason = "Tháng 3 - tháng 8",
                    ImageUrl = "https://i.pinimg.com/1200x/04/17/63/04176323a4802c8b8459c58d206fb1ad.jpg"
                }
            },
            {
                2, new DestinationInfo
                {
                    PropertyId = 2,
                    Description = "Giữa trung tâm Sài Gòn sôi động, gần phố đi bộ Nguyễn Huệ và chợ Bến Thành.",
                    BestSeason = "Tháng 12 - tháng 4",
                    ImageUrl = "https://images.unsplash.com/photo-1583417319070-4a69db38a482?q=80&w=1200&auto=format&fit=crop"
                }
            },
            {
                3, new DestinationInfo
                {
                    PropertyId = 3,
                    Description = "Phố cổ đèn lồng, sông Hoài lặng trôi — nghỉ dưỡng chậm rãi giữa di sản.",
                    BestSeason = "Tháng 2 - tháng 8",
                    ImageUrl = "https://i.pinimg.com/736x/c5/4b/1f/c54b1fc54d1dc15433f37028ff17b2fd.jpg"
                }
            },
            {
                4, new DestinationInfo
                {
                    PropertyId = 4,
                    Description = "Sương sớm, đồi thông và cà phê nóng — trốn phố về với núi rừng Đà Lạt.",
                    BestSeason = "Tháng 11 - tháng 3",
                    ImageUrl = "https://i.pinimg.com/736x/a8/15/d3/a815d3d3886aa1231496faadfb03efd8.jpg"
                }
            },
            {
                5, new DestinationInfo
                {
                    PropertyId = 5,
                    Description = "Biển xanh, cát trắng Nha Trang, gần Vinpearl và các đảo đẹp nhất vịnh.",
                    BestSeason = "Tháng 1 - tháng 8",
                    ImageUrl = "https://i.pinimg.com/1200x/86/ad/68/86ad68fe00659b85089e10da6c51dd35.jpg"
                }
            },
            {
                6, new DestinationInfo
                {
                    PropertyId = 6,
                    Description = "Đảo ngọc Phú Quốc với bãi Sao, hoàng hôn đẹp nhất Việt Nam.",
                    BestSeason = "Tháng 11 - tháng 4",
                    ImageUrl = "https://i.pinimg.com/736x/f0/c5/f6/f0c5f659bbea568990c9671225d495f7.jpg"
                }
            },
            {
                7, new DestinationInfo
                {
                    PropertyId = 7,
                    Description = "Giữa lòng Hà Nội cổ kính, gần hồ Hoàn Kiếm và phố cổ 36 phố phường.",
                    BestSeason = "Tháng 9 - tháng 12",
                    ImageUrl = "https://i.pinimg.com/1200x/68/12/17/681217031c70fb544c9dd2144d4f0d40.jpg"
                }
            }
        };

        public static DestinationInfo ByPropertyIdOrDefault(int propertyId)
        {
            DestinationInfo info;
            if (ByPropertyId.TryGetValue(propertyId, out info)) return info;
            return new DestinationInfo
            {
                PropertyId = propertyId,
                Description = "Khách sạn Grand Horizon — nghỉ dưỡng tiện nghi, dịch vụ tận tâm.",
                BestSeason = "Quanh năm",
                ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?q=80&w=1200&auto=format&fit=crop"
            };
        }
    }
}
