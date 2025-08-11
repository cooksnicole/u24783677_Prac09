using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Tutorial14.Controllers
{
    public class HomeController : Controller
    {
        private SqlConnection myConnection = new SqlConnection(Globals.ConnectionString);
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Insert()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DoInsert(string name, string clubname, int age, int fee)
        {
            try
            {
                SqlCommand myCommand = new SqlCommand("INSERT INTO ClubMembership (FullName, ClubName, Age, Fee) VALUES (@Name, @Club, @Age, @Fee)",
                    myConnection);

                myCommand.Parameters.AddWithValue("@Name", name);
                myCommand.Parameters.AddWithValue("@Club", clubname);
                myCommand.Parameters.AddWithValue("@Age", age);
                myCommand.Parameters.AddWithValue("@Fee", fee);

                myConnection.Open();
                myCommand.ExecuteNonQuery();
                ViewBag.Message = "Inserted successfully";
            }
            catch (Exception err)
            {
                ViewBag.Message = err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }



        public ActionResult Update()
        {
            return View();
        }

        public ActionResult DoUpdate(int id, string name)
        {
            try
            {
                SqlCommand myCommand = new SqlCommand("UPDATE ClubMembership SET FullName = @Name WHERE Id = @Id", myConnection);
                myCommand.Parameters.AddWithValue("@Name", name);
                myCommand.Parameters.AddWithValue("@Id", id);
                myConnection.Open();
                myCommand.ExecuteNonQuery();
            }
            catch (Exception err)
            {
                ViewBag.Message = err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult Delete()
        {
            return View();
        }

        public ActionResult DoDelete(int id)
        {
            try
            {
                SqlCommand myCommand = new SqlCommand("DELETE FROM ClubMembership WHERE Id = @Id", myConnection);
                myCommand.Parameters.AddWithValue("@Id", id);
                myConnection.Open();
                myCommand.ExecuteNonQuery();
            }
            catch (Exception err)
            {
                ViewBag.Message = err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}