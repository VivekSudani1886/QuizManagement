    using System.Data.SqlClient;
    using System.Data;
    using Microsoft.AspNetCore.Mvc;
    using NiceAdminDemo.Models;
using QuizManagementSystem;
using QuizManagementSystem.Models;


namespace QuizManagementSystem.Controllers
    {
    [CheckAccess]
    public class QuestionLevelController : Controller
        {
       

            //public IActionResult QuestionLevelAddEdit()
            //{
            //    return View();
            //}


            private IConfiguration configuration;

            public QuestionLevelController(IConfiguration _configuration)
            {
                configuration = _configuration;
            }

        public void QuestionLevelDropDown()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = CommandType.StoredProcedure;
            command2.CommandText = "PR_QUESTIONLEVEL_DROPDOWN";

            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);
            List<QuestionLevelDropDownModel> QuestionLevelList = new List<QuestionLevelDropDownModel>();
            foreach (DataRow data in dataTable2.Rows)
            {
                QuestionLevelDropDownModel model = new QuestionLevelDropDownModel();
                model.QuestionLevelID = Convert.ToInt32(data["QuestionLevelID"]);
                model.QuestionLevel = data["QuestionLevel"].ToString();

                QuestionLevelList.Add(model);
            }
            ViewBag.QuestionLevelList = QuestionLevelList;
        }


        public IActionResult QuestionLevelList()
            {
                string connectionString = this.configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_QuestionLevel_SelectAll";
                SqlDataReader reader = command.ExecuteReader();
                DataTable table = new DataTable();
                table.Load(reader);
                return View(table);
            }

            public IActionResult QuestionLevelDelete(int QuestionLevelID)
            {
                try
                {
                    string connectionString = configuration.GetConnectionString("ConnectionString");
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        SqlCommand command = connection.CreateCommand();
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "PR_QuestionLevel_DeleteByPK";
                        command.Parameters.Add("@QuestionLevelID", SqlDbType.Int).Value = QuestionLevelID;


                        command.ExecuteNonQuery();
                    }

                    TempData["SuccessMessage"] = "QuestionLevel deleted successfully.";
                    return RedirectToAction("QuestionLevelList");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "An error occurred while deleting the QuestionLevel: " + ex.Message;
                    return RedirectToAction("QuestionLevelList");
                }
            }


       

            public IActionResult QuestionLevelAddEdit(int? QuestionLevelID)
                {

                QuestionLevelDropDown();

            if (QuestionLevelID == null)
                {

                    return View();
                }

                string connectionString = this.configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_QuestionLevel_SelectByPK";
                command.Parameters.AddWithValue("@QuestionLevelID", QuestionLevelID);

                SqlDataReader reader = command.ExecuteReader();
                DataTable table = new DataTable();
                table.Load(reader);
                QuestionLevelModel model = new QuestionLevelModel();

                foreach (DataRow dataRow in table.Rows)
                {
                    model.QuestionLevelID = Convert.ToInt32(dataRow["QuestionLevelID"]);
                    model.QuestionLevel = dataRow["QuestionLevel"].ToString();
                    model.UserID = Convert.ToInt32(dataRow["UserID"]);
                }
                return View(model);


            }

            public IActionResult QuestionLevelAddEditMethod(QuestionLevelModel QL)
            {
                if (ModelState.IsValid)
                {
                    string connectionString = this.configuration.GetConnectionString("ConnectionString");
                    SqlConnection connection = new SqlConnection(connectionString);
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;

                    if (QL.QuestionLevelID == null)
                    {
                        command.CommandText = "PR_QuestionLevel_Insert";
                    }
                    else
                    {
                        command.CommandText = "PR_QuestionLevel_UpdateByPK";
                        command.Parameters.Add("@QuestionLevelID", SqlDbType.Int).Value = QL.QuestionLevelID;
                    }
                    command.Parameters.Add("@QuestionLevel", SqlDbType.NVarChar).Value = QL.QuestionLevel;
                    command.Parameters.Add("@UserID", SqlDbType.NVarChar).Value = QL.UserID;



                    command.ExecuteNonQuery();
                    return RedirectToAction("QuestionLevelList");
                }

                return View("QuestionLevelAddEdit", QL);
            }


        }
    }
