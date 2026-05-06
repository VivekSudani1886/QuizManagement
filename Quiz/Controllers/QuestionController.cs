using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using NiceAdminDemo.Models;
using QuizManagementSystem;
using QuizManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QuizManagementSystem.Controllers
{
    [CheckAccess]
    public class QuestionController : Controller
    {


        private IConfiguration configuration;

        public QuestionController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }



        public IActionResult QuestionAddEdit(int? QuestionID)
        {
            QuestionLevelDropDown();

            if (QuestionID == null)
            {

                return View();
            }

            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_Question_SelectByPK";
            command.Parameters.AddWithValue("@QuestionID", QuestionID);

            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            QuestionModel model = new QuestionModel();

            foreach (DataRow dataRow in table.Rows)
            {
                model.QuestionID = Convert.ToInt32(dataRow["QuestionID"]);
                model.QuestionText = dataRow["QuestionText"].ToString();
               
                model.QuestionLevelID = Convert.ToInt32(dataRow["QuestionLevelID"]);
                model.OptionA = dataRow["OptionA"].ToString();
                model.OptionB = dataRow["OptionB"].ToString();
                model.OptionC = dataRow["OptionC"].ToString();
                model.OptionD = dataRow["OptionD"].ToString();
                model.CorrectOption = dataRow["CorrectOption"].ToString();
                model.QuestionMarks = Convert.ToInt32(dataRow["QuestionMarks"]);
                model.IsActive = Convert.ToBoolean(dataRow["IsActive"]);
                model.UserID = Convert.ToInt32(dataRow["UserID"]);
                model.QuestionType = Convert.ToBoolean(dataRow["QuestionID"]);
               





            }
            return View(model);


        }

        //public IActionResult QuestionAdd(QuestionModel question)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string connectionString = this.configuration.GetConnectionString("ConnectionString");
        //        SqlConnection connection = new SqlConnection(connectionString);
        //        connection.Open();
        //        SqlCommand command = connection.CreateCommand();
        //        command.CommandType = CommandType.StoredProcedure;


        //        command.CommandText = "PR_Question_Insert";
        //        command.Parameters.Add("@QuestionText", SqlDbType.VarChar).Value = question.QuestionText;
        //        //command.Parameters.Add("@QuestionLevel", SqlDbType.VarChar).Value = question.QuestionLevel;
        //        command.Parameters.Add("@OptionA", SqlDbType.VarChar).Value = question.OptionA;
        //        command.Parameters.Add("@OptionB", SqlDbType.VarChar).Value = question.OptionB;
        //        command.Parameters.Add("@OptionC", SqlDbType.VarChar).Value = question.OptionC;
        //        command.Parameters.Add("@OptionD", SqlDbType.VarChar).Value = question.OptionD;
        //        command.Parameters.Add("@CorrectOption", SqlDbType.VarChar).Value = question.CorrectOption;
        //        command.Parameters.Add("@QuestionMarks", SqlDbType.VarChar).Value = question.QuestionMarks;
        //        command.Parameters.Add("@IsActive", SqlDbType.VarChar).Value = question.IsActive;
        //        command.Parameters.Add("@QuestionlevelID", SqlDbType.VarChar).Value = question.QuestionLevel;
        //        command.Parameters.Add("@UserID", SqlDbType.VarChar).Value = question.UserID;


        //        command.ExecuteNonQuery();
        //        return RedirectToAction("QuestionList");
        //    }

        //    return View("QuestionAddEdit", question);
        //}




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


        public IActionResult QuestionAddEditMethod(QuestionModel question)
        {
            QuestionLevelDropDown();
            if (ModelState.IsValid)
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;

                if (question.QuestionID == null)
                {
                    command.CommandText = "PR_Question_Insert";
                }
                else
                {
                    command.CommandText = "PR_Question_UpdateByPK";
                    command.Parameters.Add("@QuestionID", SqlDbType.Int).Value = question.QuestionID;
                }
                command.Parameters.Add("@IsActive", SqlDbType.NVarChar).Value = question.IsActive;
                command.Parameters.Add("@QuestionText", SqlDbType.NVarChar).Value = question.QuestionText;
                command.Parameters.Add("@OptionA", SqlDbType.NVarChar).Value = question.OptionA;
                command.Parameters.Add("@OptionB", SqlDbType.NVarChar).Value = question.OptionB;
                command.Parameters.Add("@OptionC", SqlDbType.NVarChar).Value = question.OptionC;
                command.Parameters.Add("@OptionD", SqlDbType.NVarChar).Value = question.OptionD;
                command.Parameters.Add("@CorrectOption", SqlDbType.NVarChar).Value = question.CorrectOption; // or quiz.UserID if 
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = question.UserID; // or quiz.UserID if available
                command.Parameters.Add("@QuestionLevelID", SqlDbType.Int).Value = question.QuestionLevelID; // or quiz.UserID if available
                command.Parameters.Add("@QuestionMarks", SqlDbType.Int).Value = question.QuestionMarks;

                command.ExecuteNonQuery();
                return RedirectToAction("QuestionList");
            }




            return View("QuestionAddEdit", question);
        }


        public IActionResult QuestionList(string? QuestionLevel, string? question, int? minMarks, int? maxMarks)
        {
            QuestionLevelDropDown();
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_Question_SelectAll";    
            command.Parameters.AddWithValue("@QuestionLevel", (object)QuestionLevel ?? DBNull.Value);
            command.Parameters.AddWithValue("@QuestionText", (object)question ?? DBNull.Value);
            command.Parameters.AddWithValue("@MinMarks", (object)minMarks ?? DBNull.Value);
            command.Parameters.AddWithValue("@MaxMarks", (object)maxMarks ?? DBNull.Value);

            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);

        }


       
        public IActionResult QuestionDelete(int QuestionID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_Question_DeleteByPK";
                    command.Parameters.Add("@QuestionID", SqlDbType.Int).Value = QuestionID;


                    command.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "Question deleted successfully.";
                return RedirectToAction("QuestionList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the Question: " + ex.Message;
                return RedirectToAction("QuestionList");
            }
        }




    }
}
