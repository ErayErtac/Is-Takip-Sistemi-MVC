using IsTakipSistemiMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace IsTakipSistemiMVC.Controllers
{
    public class YoneticiController : Controller
    {
        IsTakipDBEntities entity = new IsTakipDBEntities();

        // GET: Yonetici
        public ActionResult Index()
        {
            int yetkiTurId = Convert.ToInt32(Session["PersonelYetkiTurId"]);

            if (yetkiTurId == 1)
            {
                int birimId = Convert.ToInt32(Session["PersonelBirimId"]);

                var birim = (from b in entity.Birimler where b.birimId == birimId select b).FirstOrDefault();

                ViewBag.BirimAd = birim.birimAd;

                return View();
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }

        }

        public ActionResult Ata()
        {
            int yetkiTurId = Convert.ToInt32(Session["PersonelYetkiTurId"]);

            if (yetkiTurId == 1)
            {
                int birimId = Convert.ToInt32(Session["PersonelBirimId"]);

                var calisanlar = (from p in entity.Personeller
                                  where p.personelBirimId == birimId && p.personelYetkiTurId == 2
                                  select p).ToList();

                ViewBag.Personeller = calisanlar;

                var birim = (from b in entity.Birimler where b.birimId == birimId select b).FirstOrDefault();

                ViewBag.BirimAd = birim.birimAd;

                return View();
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }
        }

        [HttpPost]
        public ActionResult Ata(FormCollection formCollection)
        {
            string isBaslik = formCollection["isBaslik"];
            string isAciklama = formCollection["isAciklama"];
            int secilenPersonelId = Convert.ToInt32(formCollection["selectPer"]);

            Isler yeniIs = new Isler();

            yeniIs.isBaslik = isBaslik;
            yeniIs.isAciklama = isAciklama;
            yeniIs.isPersonelId = secilenPersonelId;
            yeniIs.iletilenTarih = DateTime.Now;
            yeniIs.isDurumId = 1;
            yeniIs.isOkunma= false;

            entity.Isler.Add(yeniIs);
            entity.SaveChanges();

            return RedirectToAction("Takip", "Yonetici");
        }

        public ActionResult Takip()
        {
            int yetkiTurId = Convert.ToInt32(Session["PersonelYetkiTurId"]);

            if (yetkiTurId == 1)
            {
                int birimId = Convert.ToInt32(Session["PersonelBirimId"]);

                var calisanlar = (from p in entity.Personeller
                                  where p.personelBirimId == birimId && p.personelYetkiTurId == 2
                                  select p).ToList();

                ViewBag.Personeller = calisanlar;

                var birim = (from b in entity.Birimler where b.birimId == birimId select b).FirstOrDefault();

                ViewBag.BirimAd = birim.birimAd;

                return View();
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }
        }

        [HttpPost]

        public ActionResult Takip(int selectPer)
        {
            Session["secilenPersonelId"] = selectPer;  // Session'da sakla

            return RedirectToAction("Listele", "Yonetici");
        }

        [HttpGet]

        public ActionResult Listele()
        {
            int yetkiTurId = Convert.ToInt32(Session["PersonelYetkiTurId"]);

            if (yetkiTurId == 1)
            {
                // Session'dan seçilen personel ID'sini al
                if (Session["secilenPersonelId"] == null)
                {
                    return RedirectToAction("Takip", "Yonetici");
                }

                int personelId = (int)Session["secilenPersonelId"];

                // Personeli DB'den getir
                var secilenPersonel = entity.Personeller.Find(personelId);

                if (secilenPersonel == null)
                {
                    return RedirectToAction("Takip", "Yonetici");
                }

                // İlgili işleri getir
                var isler = entity.Isler
                                  .Where(i => i.isPersonelId == personelId)
                                  .OrderByDescending(i => i.iletilenTarih)
                                  .ToList();

                ViewBag.isler = isler;
                ViewBag.personel = secilenPersonel;
                ViewBag.isSayisi = isler.Count();

                return View();
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }
        }        

        [HttpPost]
        public ActionResult IsSil(int isId)
        {
            var silinecekIs = entity.Isler.Find(isId);

            if (silinecekIs != null)
            {
                entity.Isler.Remove(silinecekIs);
                entity.SaveChanges();
            }

            return RedirectToAction("Listele", "Yonetici");
        }

    }
}