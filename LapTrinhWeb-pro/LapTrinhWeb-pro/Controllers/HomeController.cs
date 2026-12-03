using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LapTrinhWeb_pro.Models;

namespace LapTrinhWeb_pro.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            
            
            
            using (var db = new HotelDbEntities())
            {
                DateTime today = DateTime.Today;
                DateTime tomorrow = today.AddDays(1);
                var avail = new Dictionary<int, int>();
                var total = new Dictionary<int, int>();
                var ratings = new Dictionary<int, RatingInfo>();
                foreach (var t in db.ROOM_TYPE.ToList())
                {
                    total[t.room_type_id] = Models.RoomAvailability.CountRooms(db, t.room_type_id);
                    avail[t.room_type_id] = Models.RoomAvailability.CountAvailableRooms(db, t.room_type_id, today, tomorrow);
                    
                    
                    ratings[t.room_type_id] = Models.RatingHelper.GetAverage(db, t.room_type_id);
                }
                ViewBag.RoomAvail = avail;
                ViewBag.RoomTotal = total;
                ViewBag.RoomRatings = ratings;
                
                ViewBag.Provinces = Models.LocationCatalog.Provinces.Select(p => p.Name).ToList();
                
                
                
                ViewBag.RoomTypes = db.ROOM_TYPE.Include(r => r.PROPERTY).OrderBy(r => r.price_per_night).ToList();
                ViewBag.Properties = db.PROPERTies.OrderBy(p => p.property_id).ToList();
            }
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            
            
            
            using (var db = new HotelDbEntities())
            {
                ViewBag.Properties = db.PROPERTies.OrderBy(p => p.property_id).ToList();
            }
            return View();
        }
    }
}