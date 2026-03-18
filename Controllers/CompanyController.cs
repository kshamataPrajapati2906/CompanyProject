using CompanyProject.Database;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Tokenizer;

namespace CompanyProject.Controllers
{
    public class CompanyController : Controller
    {
        Data db = new Data();


        public ActionResult CompanyMaster()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CompanyMaster(string Name, IEnumerable<HttpPostedFileBase> files)
        {
            int companyId = db.InsertCompany(Name);

            foreach (var file in files)
            {
                if (file != null && file.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(file.FileName);

                    string folder = Server.MapPath("~/Uploads");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string path = Path.Combine(folder, fileName);

                    file.SaveAs(path);
                    db.InsertFile(fileName, companyId);
                }
            }

            return RedirectToAction("CompanyViewPage");
        }

        public ActionResult CompanyViewPage()
        {
            return View(db.GetCompanies());
        }

        public ActionResult GetFiles(int id)
        {
            return PartialView("_FileList", db.GetFiles(id));
        }

        public ActionResult UpdateStatus(int id, bool status)
        {
            db.UpdateStatus(id, status);
            return RedirectToAction("CompanyViewPage");
        }
    }
}