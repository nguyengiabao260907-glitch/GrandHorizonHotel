    using System;
using System.Collections.Generic;
using System.Linq;

namespace LapTrinhWeb_pro.Models
{
    
    
    
    
    public class RoomInfo
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public int MaxGuests { get; set; }
        public int AreaM2 { get; set; }
        public string Bed { get; set; }
        public string View { get; set; }
        public string[] Amenities { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }

    public static class RoomCatalog
    {
        public static readonly Dictionary<string, RoomInfo> ByKey =
            new Dictionary<string, RoomInfo>(StringComparer.OrdinalIgnoreCase)
        {
            {
                "standard", new RoomInfo
                {
                    Key = "standard", Name = "Standard", MaxGuests = 2, AreaM2 = 28,
                    Bed = "1 giường đôi", View = "View thành phố",
                    Amenities = new[] { "Wifi miễn phí", "TV màn hình phẳng", "Minibar", "Điều hòa", "Két an toàn", "Bàn làm việc" },
                    Description = "Phòng ấm cúng, đầy đủ tiện nghi, phù hợp cho cặp đôi hoặc khách đi công tác ngắn ngày.",
                    ImageUrl = "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?q=80&w=1200&auto=format&fit=crop"
                }
            },
            {
                "deluxe", new RoomInfo
                {
                    Key = "deluxe", Name = "Deluxe", MaxGuests = 2, AreaM2 = 38,
                    Bed = "1 giường King", View = "View biển",
                    Amenities = new[] { "Wifi miễn phí", "TV màn hình phẳng", "Minibar", "Bồn tắm riêng", "Ban công hướng biển", "Máy pha cà phê" },
                    Description = "Phòng rộng rãi, ban công hướng biển, bồn tắm riêng — lựa chọn được yêu thích nhất cho kỳ nghỉ biển.",
                    ImageUrl = "https://images.unsplash.com/photo-1611892440504-42a792e24d32?q=80&w=1200&auto=format&fit=crop"
                }
            },
            {
                "suite", new RoomInfo
                {
                    Key = "suite", Name = "Executive Suite", MaxGuests = 4, AreaM2 = 65,
                    Bed = "1 giường King + sofa bed", View = "View toàn cảnh",
                    Amenities = new[] { "Wifi miễn phí", "Phòng khách riêng", "Bồn tắm riêng", "Minibar", "Ban công lớn", "Dịch vụ phòng 24/7" },
                    Description = "Suite cao cấp với phòng khách riêng và view toàn cảnh, phù hợp cho gia đình hoặc khách muốn không gian riêng tư.",
                    ImageUrl = "https://images.unsplash.com/photo-1582719508461-905c673771fd?q=80&w=1200&auto=format&fit=crop"
                }
            },
            {
                "family", new RoomInfo
                {
                    Key = "family", Name = "Family Suite", MaxGuests = 4, AreaM2 = 55,
                    Bed = "2 phòng ngủ: 1 giường đôi + 2 giường đơn", View = "View vườn / biển",
                    Amenities = new[] { "Wifi miễn phí", "2 phòng ngủ", "TV màn hình phẳng", "Minibar", "Bồn tắm riêng", "Khu vui chơi trẻ em" },
                    Description = "Suite gia đình 2 phòng ngủ, thoải mái cho 2 người lớn và 2 trẻ em, gần hồ bơi và khu vui chơi.",
                    ImageUrl = "https://images.unsplash.com/photo-1590490360182-c33d57733427?q=80&w=1200&auto=format&fit=crop"
                }
            },
            {
                "ocean", new RoomInfo
                {
                    Key = "ocean", Name = "Ocean View Deluxe", MaxGuests = 3, AreaM2 = 42,
                    Bed = "1 giường King + 1 giường đơn", View = "View biển trực diện",
                    Amenities = new[] { "Wifi miễn phí", "Ban công view biển", "Bồn tắm riêng", "TV màn hình phẳng", "Minibar", "Máy pha cà phê" },
                    Description = "Phòng Deluxe view biển trực diện, mở cửa ban công là thấy biển — ngắm bình minh ngay từ giường ngủ.",
                    ImageUrl = "https://images.unsplash.com/photo-1578683010236-d716f9a3f461?q=80&w=1200&auto=format&fit=crop"
                }
            },
            {
                "presidential", new RoomInfo
                {
                    Key = "presidential", Name = "Presidential Suite", MaxGuests = 4, AreaM2 = 120,
                    Bed = "1 giường King + phòng ngủ phụ", View = "View biển toàn cảnh 180 độ",
                    Amenities = new[] { "Wifi miễn phí", "Bể bơi riêng", "Phòng khách lớn", "Bếp riêng", "Quản gia riêng", "Đưa đón sân bay miễn phí" },
                    Description = "Suite Tổng thống sang trọng nhất khách sạn: bể bơi riêng, quản gia riêng và view biển 180 độ.",
                    ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?q=80&w=1200&auto=format&fit=crop"
                }
            }
        };

        
        
        public static string KeyForName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "deluxe";
            string key = name.Trim().ToLowerInvariant();
            if (ByKey.ContainsKey(key)) return key;
            if (key.Contains("presidential")) return "presidential";
            if (key.Contains("ocean")) return "ocean";
            if (key.Contains("family")) return "family";
            if (key.Contains("executive") || key.Contains("suite")) return "suite";
            if (key.Contains("deluxe")) return "deluxe";
            if (key.Contains("standard")) return "standard";
            return "deluxe";
        }

        public static RoomInfo ByName(string name)
        {
            RoomInfo info;
            return ByKey.TryGetValue(KeyForName(name), out info) ? info : ByKey["deluxe"];
        }
        public static RoomInfo ByPropertyAndName(int propertyId, string name)
        {
            var baseInfo = ByName(name);
            string key = KeyForName(name);
            
            List<string> img = new List<string> {
                 "https://i.pinimg.com/736x/d8/39/1b/d8391b70aab682ee894f818acc754776.jpg" ,
                 "https://i.pinimg.com/736x/75/44/73/7544738839232ea8fc884f77d6bd2c9b.jpg",
                 "https://i.pinimg.com/1200x/0e/7b/89/0e7b89241b57c692d2f8c2fdf8cdfa6c.jpg",
                 "https://i.pinimg.com/1200x/0f/b8/9d/0fb89d35669be90cd3b14bf78eee24ac.jpg",
                "https://i.pinimg.com/1200x/b8/66/c3/b866c3e894ab5648a3b779679b8b9069.jpg" ,
                 "https://i.pinimg.com/1200x/7b/0b/db/7b0bdb4850ba4a266807dfc1eb918ce5.jpg",
                 "https://i.pinimg.com/1200x/3b/c0/ea/3bc0eaf938d8dacc5ac7609c859243fa.jpg",
                "https://i.pinimg.com/736x/e6/3c/e0/e63ce006bd6ecd4a08ed6494382666c3.jpg" ,
                "https://i.pinimg.com/736x/1d/8a/85/1d8a85d8a5dc5a6dd270ac7a1efdc4ee.jpg" ,
                "https://i.pinimg.com/736x/bf/a1/21/bfa12125efa67a65141d057f928ff2d8.jpg" ,
                "https://i.pinimg.com/1200x/be/73/5c/be735cbf66d826b6749582e2429196f3.jpg" ,
                "https://i.pinimg.com/1200x/65/19/cc/6519cca83d1c9bf430680f9be143d01c.jpg" ,
                 "https://i.pinimg.com/1200x/ba/c8/b4/bac8b48658e79e360a40478a8c36f920.jpg",
                "https://i.pinimg.com/736x/e7/3e/1b/e73e1bb96c829dea813de476d4d79dea.jpg" ,
                "https://i.pinimg.com/736x/e7/3e/1b/e73e1bb96c829dea813de476d4d79dea.jpg" ,
                "https://i.pinimg.com/736x/e7/3e/1b/e73e1bb96c829dea813de476d4d79dea.jpg" ,
                 "https://i.pinimg.com/736x/e7/3e/1b/e73e1bb96c829dea813de476d4d79dea.jpg",
                 "https://i.pinimg.com/736x/e7/3e/1b/e73e1bb96c829dea813de476d4d79dea.jpg",
                 "https://i.pinimg.com/736x/c6/ae/b4/c6aeb4491ca19dcc2ad6f110be8396de.jpg",
                 "https://i.pinimg.com/736x/fa/7e/98/fa7e9899c0fd57ff8ec502eadbbb0b1e.jpg",
                "https://i.pinimg.com/736x/c5/73/b1/c573b1f36133cca8ca7e2d29d8875cda.jpg" ,
                "https://i.pinimg.com/736x/a6/bc/04/a6bc048713f68b659fe07f46720fa13f.jpg" ,
                "https://i.pinimg.com/736x/35/bc/9b/35bc9bad79866cb7200ee962258c0a4e.jpg" ,
                 "https://i.pinimg.com/736x/37/4e/23/374e237c109138ba52b52edff87ffb5f.jpg",
                 "https://i.pinimg.com/736x/73/8d/ba/738dbaac416b89fa31c65dcb9aaae18a.jpg",
                 "https://i.pinimg.com/236x/ae/eb/1d/aeeb1dacc7d0940f995fc8404e0ebad9.jpg",
                 "https://i.pinimg.com/736x/2c/a7/c2/2ca7c2a0d883a8a607144ad917b9f0a7.jpg",
                 "https://i.pinimg.com/736x/25/ae/a1/25aea19ad8f9d365f2fe5795a3b0d95c.jpg",
                 "https://i.pinimg.com/736x/13/45/74/1345747bdbeb503c544ee8f9bf2974d9.jpg",
                 "https://i.pinimg.com/736x/72/10/b8/7210b8182e0fd407c174945491c2717b.jpg",
                "https://i.pinimg.com/736x/d1/bf/cb/d1bfcb9b9f16cd8eadbb45004fa03e21.jpg" ,
                 "https://i.pinimg.com/736x/41/fb/2d/41fb2dc95d314844dc35127141279a18.jpg",
                 "https://i.pinimg.com/736x/06/88/2f/06882f390f555885781514d67a3c9d39.jpg",
                "https://i.pinimg.com/736x/bc/98/80/bc9880f0d4ca5ec57a65affcfdf86731.jpg" ,
                "https://i.pinimg.com/736x/da/43/b0/da43b0fdf2752cc9791ca126dab99fb3.jpg" ,
                 "https://i.pinimg.com/736x/73/28/ff/7328ff136e9bd67bc7e20bba7e329ce7.jpg"
            };
            var overrides = new Dictionary<string, string>();
            for (int i = 0; i < 36; i++)
            {
                switch (i)
                {
                    case int n when n < 6: overrides.Add((i%6 + 2) + "-standard", img[i]); break;
                    case int n when n >= 6&&n<12: overrides.Add((i%6 + 2) + "-deluxe", img[i]); break; 
                             case int n when n >= 12 && n < 18: overrides.Add((i%6 + 2) + "-suite", img[i]); break;
                    case int n when n >= 18 && n < 24: overrides.Add((i%6 + 2) + "-family", img[i]); break;
                    case int n when n >= 24 && n < 30: overrides.Add((i%6 + 2) + "-ocean", img[i]); break;
                    case int n when n >= 30 && n < 36: overrides.Add((i%6 + 2) + "-presidential", img[i]); break;

                }
            }
            string lookup = propertyId + "-" + key;
            if (!overrides.ContainsKey(lookup)) return baseInfo;
            
            return new RoomInfo
            {
                Key = baseInfo.Key,
                Name = baseInfo.Name,
                MaxGuests = baseInfo.MaxGuests,
                AreaM2 = baseInfo.AreaM2,
                Bed = baseInfo.Bed,
                View = baseInfo.View,
                Amenities = baseInfo.Amenities,
                Description = baseInfo.Description,
                ImageUrl = overrides[lookup]
            };
        }


        public static RoomInfo ByKeyOrDefault(string key)
        {
            RoomInfo info;
            return !string.IsNullOrWhiteSpace(key) && ByKey.TryGetValue(key.Trim(), out info)
                ? info : ByKey["deluxe"];
        }

        public static IEnumerable<RoomInfo> AllInOrder()
        {
            string[] order = { "standard", "deluxe", "ocean", "family", "suite", "presidential" };
            foreach (string key in order)
                yield return ByKey[key];
        }
    }
}
