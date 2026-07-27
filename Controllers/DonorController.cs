using LabTask02.EF;
using LabTask02.EF.Tables;
using Microsoft.AspNetCore.Mvc;

namespace LabTask02.Controllers
{
    public class DonorController : Controller
    {
        BdmsContext db;
        public DonorController(BdmsContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            var donors = db.Donors.ToList();
            return View(donors);
            
        }
        public IActionResult Details(int id)
        {
            var donor = db.Donors.Find(id);
            return View(donor);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Donor donor)
        {
            if (ModelState.IsValid)
            {
                db.Donors.Add(donor);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(donor);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var donor = db.Donors.Find(id);
            return View(donor);
        }

        [HttpPost]
        public IActionResult Edit(Donor donor)
        {
            if (ModelState.IsValid)
            {
                db.Donors.Update(donor);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(donor);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var donor = db.Donors.Find(id);
            return View(donor);
        }

        [HttpPost]
        public IActionResult Delete(string dcsn, int id)
        {
            if (dcsn == "Yes")
            {
                var donor = db.Donors.Find(id);

                db.Donors.Remove(donor);
                db.SaveChanges();

            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Filter()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Filter(string bloodGroup)
        {
            var donors = (from d in db.Donors
                          where d.BloodGroup == bloodGroup
                          select d).ToList();

            return View(donors);
        }
        public IActionResult Recent()
        {
            var donors = (from d in db.Donors
                          orderby d.LastDonationDate descending
                          select d).ToList();

            return View(donors);
        }
        public IActionResult DonationCount()
        {
            var data = (from d in db.Donors
                        join dn in db.Donations on d.DonorId equals dn.DonorId
                        group dn by new { d.DonorId, d.FullName } into g
                        select new
                        {
                            DonorId = g.Key.DonorId,
                            FullName = g.Key.FullName,
                            DonationCount = g.Count()
                        }).ToList();

            return View(data);
        }

        public IActionResult TotalBlood()
        {
            ViewBag.TotalBlood = (from d in db.Donors
                                  join dn in db.Donations on d.DonorId equals dn.DonorId
                                  select dn.VolumeM1).Sum();

            return View();
        }

    }
}
