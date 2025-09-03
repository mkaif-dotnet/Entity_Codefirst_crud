using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Entity_Codefirst_crud.Models;

namespace Entity_Codefirst_crud.Controllers
{
    public class UserController : Controller
    {
        DatabaseContext _db = new DatabaseContext();

        [HttpGet]
        public ActionResult UserForm(int A = 0)
        {
            ViewBag.BT = "Save";
            tblUser _obj = new tblUser();
            if (A > 0)
            {
                var data = (from U in _db.tblUsers where U.Uid == A select U).ToList();
                _obj.Uid = data[0].Uid;
                _obj.Name = data[0].Name;
                _obj.Age = data[0].Age;
                ViewBag.BT = "Update";
            }
            return View(_obj);
        }

        [HttpPost]
        public ActionResult UserForm(tblUser _usr)
        {
            if (_usr.Uid > 0)
            {
                _db.Entry(_usr).State = System.Data.Entity.EntityState.Modified;
            }
            else
            {
                _db.tblUsers.Add(_usr);
            }
            _db.SaveChanges();
            return RedirectToAction("ShowUser");
        }
        public ActionResult ShowUser()
        {
            ViewBag.data = _db.tblUsers.ToList();
            return View();
        }
        public ActionResult DeleteUsers(int A = 0)
        {
            var data = _db.tblUsers.Find(A);
            _db.tblUsers.Remove(data);
            _db.SaveChanges();
            return RedirectToAction("ShowUser");
        }
    }
}