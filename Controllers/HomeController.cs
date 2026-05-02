using Infinity_Edu.Models;
using infinity_Edu_Framework_.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace infinity_Edu_Framework_.Controllers
{
    public class HomeController : Controller
    {

        public ActionResult Index()
        {
            ViewBag.ArabicUrl = Url.Action("HomeAr", "Home");
            return View();
        }

        public ActionResult About()
        {
            ViewBag.ArabicUrl = Url.Action("AboutAr", "Home");
            return View();
        }

        public ActionResult Services()
        {
            ViewBag.ArabicUrl = Url.Action("ServicesAr", "Home");
            return View();
        }

        public ActionResult Education()
        {
            ViewBag.ArabicUrl = Url.Action("EducationAr", "Home");
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.ArabicUrl = Url.Action("ContactAr", "Home");
            return View();
        }

        public ActionResult Careers()
        {
            ViewBag.ArabicUrl = Url.Action("CareersAr", "Home");
            return View();
        }

        public ActionResult CompanyProfile()
        {
            ViewBag.ArabicUrl = Url.Action("CompanyProfileAr", "Home");
            return View();
        }

        public ActionResult footer() { return View(); }

        public ActionResult MedicalCourse()
        {
            ViewBag.ArabicUrl = Url.Action("MedicalCourseAr", "Home");
            return View();
        }

        public ActionResult CMECPDAccreditation()
        {
            ViewBag.ArabicUrl = Url.Action("CMECPDAccreditationAr", "Home");
            return View();
        }

        public ActionResult MedicalContent()
        {
            ViewBag.ArabicUrl = Url.Action("MedicalContentAr", "Home");
            return View();
        }

        public ActionResult MedicalWriting()
        {
            ViewBag.ArabicUrl = Url.Action("MedicalWritingAr", "Home");
            return View();
        }

        public ActionResult JournalSubscriptions()
        {
            ViewBag.ArabicUrl = Url.Action("JournalSubscriptionsAr", "Home");
            return View();
        }

        public ActionResult DubaiHealthAuthority()
        {
            ViewBag.ArabicUrl = Url.Action("DubaiHealthAuthorityAr", "Home");
            return View();
        }

        public ActionResult Ministryofhealthuae()
        {
            ViewBag.ArabicUrl = Url.Action("MinistryofhealthuaeAr", "Home");
            return View();
        }

        public ActionResult scfhs()
        {
            ViewBag.ArabicUrl = Url.Action("scfhsAr", "Home");
            return View();
        }

        public ActionResult cpduk()
        {
            ViewBag.ArabicUrl = Url.Action("cpdukAr", "Home");
            return View();
        }

        public ActionResult Royalcollege()
        {
            ViewBag.ArabicUrl = Url.Action("RoyalcollegeAr", "Home");
            return View();
        }

        public ActionResult Termsandconditions()
        {
            ViewBag.ArabicUrl = Url.Action("TermsandconditionsAr", "Home");
            return View();
        }

        public ActionResult PrivacyPolicy()
        {
            ViewBag.ArabicUrl = Url.Action("PrivacyPolicyAr", "Home");
            return View();
        }

        public ActionResult Cookiespolicy()
        {
            ViewBag.ArabicUrl = Url.Action("CookiespolicyAr", "Home");
            return View();
        }

        public ActionResult contact_success_msg() { return View(); }
        public ActionResult Career_success_msg() { return View(); }


        public ActionResult HomeAr()
        {
            ViewBag.EnglishUrl = Url.Action("Index", "Home");
            return View();
        }

        public ActionResult footerAr() { return View(); }

        public ActionResult AboutAr()
        {
            ViewBag.EnglishUrl = Url.Action("About", "Home");
            return View();
        }

        public ActionResult ServicesAr()
        {
            ViewBag.EnglishUrl = Url.Action("Services", "Home");
            return View();
        }

        public ActionResult EducationAr()
        {
            ViewBag.EnglishUrl = Url.Action("Education", "Home");
            return View();
        }

        public ActionResult ContactAr()
        {
            ViewBag.EnglishUrl = Url.Action("Contact", "Home");
            return View();
        }

        public ActionResult CareersAr()
        {
            ViewBag.EnglishUrl = Url.Action("Careers", "Home");
            return View();
        }

        public ActionResult CompanyProfileAr()
        {
            ViewBag.EnglishUrl = Url.Action("CompanyProfile", "Home");
            return View();
        }

        public ActionResult MedicalCourseAr()
        {
            ViewBag.EnglishUrl = Url.Action("MedicalCourse", "Home");
            return View();
        }

        public ActionResult CMECPDAccreditationAr()
        {
            ViewBag.EnglishUrl = Url.Action("CMECPDAccreditation", "Home");
            return View();
        }

        public ActionResult MedicalContentAr()
        {
            ViewBag.EnglishUrl = Url.Action("MedicalContent", "Home");
            return View();
        }

        public ActionResult MedicalWritingAr()
        {
            ViewBag.EnglishUrl = Url.Action("MedicalWriting", "Home");
            return View();
        }

        public ActionResult JournalSubscriptionsAr()
        {
            ViewBag.EnglishUrl = Url.Action("JournalSubscriptions", "Home");
            return View();
        }

        public ActionResult DubaiHealthAuthorityAr()
        {
            ViewBag.EnglishUrl = Url.Action("DubaiHealthAuthority", "Home");
            return View();
        }

        public ActionResult MinistryofhealthuaeAr()
        {
            ViewBag.EnglishUrl = Url.Action("Ministryofhealthuae", "Home");
            return View();
        }

        public ActionResult scfhsAr()
        {
            ViewBag.EnglishUrl = Url.Action("scfhs", "Home");
            return View();
        }

        public ActionResult cpdukAr()
        {
            ViewBag.EnglishUrl = Url.Action("cpduk", "Home");
            return View();
        }

        public ActionResult RoyalcollegeAr()
        {
            ViewBag.EnglishUrl = Url.Action("Royalcollege", "Home");
            return View();
        }

        public ActionResult TermsandconditionsAr()
        {
            ViewBag.EnglishUrl = Url.Action("Termsandconditions", "Home");
            return View();
        }

        public ActionResult PrivacyPolicyAr()
        {
            ViewBag.EnglishUrl = Url.Action("PrivacyPolicy", "Home");
            return View();
        }

        public ActionResult CookiespolicyAr()
        {
            ViewBag.EnglishUrl = Url.Action("Cookiespolicy", "Home");
            return View();
        }


        [HttpPost]
        public async Task<ActionResult> SubmitForm(ContactFormDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Phone) ||
                string.IsNullOrWhiteSpace(dto.Subject) ||
                string.IsNullOrWhiteSpace(dto.Message))
            {
                return Json(new { success = false, message = "All fields are required." });
            }

            var entity = new ContactMessage
            {
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim(),
                Phone = dto.Phone.Trim(),
                Subject = dto.Subject.Trim(),
                Message = dto.Message.Trim(),
                SubmittedAt = DateTime.UtcNow,
                Status = "New"
            };

            try
            {
                using (var db = new ApplicationDbContext())
                {
                    db.ContactMessages.Add(entity);
                    await db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Database error: " + ex.Message });
            }

            _ = Task.Run(async () =>
            {
                try
                {
                    var svc = new EmailService();
                    await Task.WhenAll(
                        svc.SendContactNotificationAsync(entity),
                        svc.SendAutoReplyAsync(entity)
                    );
                }
                catch { }
            });

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<ActionResult> CareerSubmitForm(CareerFormDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName) ||
                string.IsNullOrWhiteSpace(dto.LastName) ||
                string.IsNullOrWhiteSpace(dto.Gender) ||
                string.IsNullOrWhiteSpace(dto.MaritalStatus) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Phone))
            {
                return Json(new { success = false, message = "All required fields must be filled." });
            }

            if (string.IsNullOrWhiteSpace(dto.CVPath))
            {
                return Json(new { success = false, message = "CV file is required." });
            }

            var entity = new CareerApplication
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Gender = dto.Gender.Trim(),
                MaritalStatus = dto.MaritalStatus.Trim(),
                Email = dto.Email.Trim(),
                Phone = dto.Phone.Trim(),
                CVPath = dto.CVPath,
                CoverLetterPath = dto.CoverletterPath,
                SubmittedAt = DateTime.UtcNow,
                Status = "New"
            };

            try
            {
                using (var db = new ApplicationDbContext())
                {
                    db.CareerApplications.Add(entity);
                    await db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Database error: " + ex.Message });
            }

            _ = Task.Run(async () =>
            {
                try
                {
                    var svc = new EmailService();
                    await svc.SendCareerNotificationAsync(entity);
                    await svc.SendCareerAutoReplyAsync(entity);
                }
                catch { }
            });

            return Json(new { success = true });
        }

        [HttpPost]
        public ActionResult UploadFile(HttpPostedFileBase f)
        {
            if (f == null || f.ContentLength == 0)
                return Json(new { Response = "E", Mess = "No file received." });

            try
            {
                var allowed = new[] { ".pdf", ".doc", ".docx" };
                var ext = System.IO.Path.GetExtension(f.FileName).ToLower();
                if (!allowed.Contains(ext))
                    return Json(new { Response = "E", Mess = "Invalid file type. Only PDF, DOC, DOCX are allowed." });

                var folder = Server.MapPath("~/App_Data/Uploads/");
                System.IO.Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid().ToString() + ext;
                var fullPath = System.IO.Path.Combine(folder, fileName);
                f.SaveAs(fullPath);

                return Json(new { Response = "S", Mess = fullPath });
            }
            catch (Exception ex)
            {
                return Json(new { Response = "E", Mess = ex.Message });
            }
        }
    }
}