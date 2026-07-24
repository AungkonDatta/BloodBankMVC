using BloodBankMVC.EF;
using BloodBankMVC.EF.Tables;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankMVC.Controllers
{
    public class DonorController : Controller
    {
        BloodBankDbContext db;
        public DonorController(BloodBankDbContext db) { this.db = db; }

        // ---------- CRUD ----------
        public IActionResult Index()
        {
            var data = db.Donors.ToList();
            return View(data);
        }

        public IActionResult Details(int id)
        {
            var data = db.Donors.Find(id);
            return View(data);
        }

        [HttpGet]
        public IActionResult Create() => View(new Donor());

        [HttpPost]
        public IActionResult Create(Donor d)
        {
            if (ModelState.IsValid)
            {
                db.Donors.Add(d);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(d);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data = db.Donors.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(Donor formObj)
        {
            if (ModelState.IsValid)
            {
                var exObj = db.Donors.Find(formObj.DonorId);
                exObj.FullName = formObj.FullName;
                exObj.BloodGroup = formObj.BloodGroup;
                exObj.ContactNo = formObj.ContactNo;
                exObj.City = formObj.City;
                exObj.LastDonationDate = formObj.LastDonationDate;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(formObj);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var data = db.Donors.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Delete(string Dcsn, int Id)
        {
            if (Dcsn == "Yes")
            {
                var data = db.Donors.Find(Id);
                db.Donors.Remove(data);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ---------- LINQ query features ----------
        [HttpGet]
        public IActionResult FilterByBloodGroup(string bloodGroup)
        {
            ViewBag.Groups = db.Donors.Select(d => d.BloodGroup).Distinct().ToList();
            ViewBag.Selected = bloodGroup;
            var data = string.IsNullOrEmpty(bloodGroup)
                ? new List<Donor>()
                : db.Donors.Where(d => d.BloodGroup == bloodGroup).ToList();
            return View(data);
        }

        public IActionResult SortedByLastDonation()
        {
            var data = db.Donors.OrderByDescending(d => d.LastDonationDate).ToList();
            return View(data);
        }

        public IActionResult DonationCounts()
        {
            var data = db.Donors.Select(d => new
            {
                d.DonorId,
                d.FullName,
                TotalDonations = d.Donations.Count()
            }).ToList();
            return View(data);
        }

        public IActionResult TotalVolume()
        {
            ViewBag.TotalVolume = db.Donations.Sum(x => (int?)x.VolumeMl) ?? 0;
            return View();
        }
    }
}
