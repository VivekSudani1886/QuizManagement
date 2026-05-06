    using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using NiceAdminDemo.Models;
using QuizManagementSystem.Models;

namespace QuizManagementSystem.Controllers
{
    [CheckAccess]
    public class QuizWiseQuestionsController : Controller
    {

        private IConfiguration configuration;

        public QuizWiseQuestionsController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        //public IActionResult QuizWiseQuestionsAddEdit()
        //{

        //    return View();
        //}

        public IActionResult QuizWiseQuestionsAddEdit(int? QuizWiseQuestionsID)
        {
            if (QuizWiseQuestionsID == null)
            {
                QuizDropDown();
                QuestionDropDown();
                UserDropDown();
                return View();

            }

            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "[dbo].[PR_QuizWiseQuestions_SelectByPK]";
            command.Parameters.AddWithValue("@QuizWiseQuestionsID", QuizWiseQuestionsID);
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            QuizWiseQuestionsModel model = new QuizWiseQuestionsModel();


            foreach (DataRow dataRow in table.Rows)
            {
                model.QuizID = Convert.ToInt32(dataRow["QuizID"]);
                model.QuestionID = Convert.ToInt32(dataRow["QuestionID"]);
                model.UserID = Convert.ToInt32(dataRow["UserID"]);


            }
            QuizDropDown();
            QuestionDropDown();
            UserDropDown();

            return View(model);

        }

        [HttpPost]
        public IActionResult QuizWiseQuestionAddEditMethod(QuizWiseQuestionsModel model)
        {
            if (ModelState.IsValid)
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;

                if (model.QuizWiseQuestionsID == null)
                {
                    command.CommandText = "[dbo].[PR_QuizWiseQuestions_Insert]";
                }
                else
                {
                    command.CommandText = "[dbo].[PR_QuizWiseQuestions_UpdateBYPK]";
                    command.Parameters.Add("@QuizWiseQuestionsID", SqlDbType.Int).Value = model.QuizWiseQuestionsID;
                }


                command.Parameters.Add("@UserID", SqlDbType.Int).Value = model.UserID;
                command.Parameters.Add("@QuestionID", SqlDbType.Int).Value = model.QuestionID;
                command.Parameters.Add("@QuizID", SqlDbType.Int).Value = model.QuizID;





                command.ExecuteNonQuery();
                return RedirectToAction("QuizWiseQuestionsList");
            }

            UserDropDown();
            QuizDropDown();
            QuestionDropDown();
            return View("QuizWiseQuestionsAddEdit", model);
        }



        public IActionResult QuizWiseQuestionsDetails(int QuizID)
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "[dbo].[Quiz_Details]";
            command.Parameters.AddWithValue("@QuizID", QuizID);
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);

            return View();

        }



        public IActionResult QuizWiseQuestionsList()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_QuizWiseQuestions_SelectAll";
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);
        }


        public IActionResult QuizWiseQuestionsDelete(int QuizWiseQuestionsID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_QuizWiseQuestions_DeleteByPK";
                    command.Parameters.Add("@QuizWiseQuestionsID", SqlDbType.Int).Value = QuizWiseQuestionsID;


                    command.ExecuteNonQuery();
                }

                TempData["SuccessMessage"] = "QuizWiseQuestion deleted successfully.";
                return RedirectToAction("QuizWiseQuestionsList");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the QuizWiseQuestion: " + ex.Message;
                return RedirectToAction("QuizWiseQuestionsList");
            }
        }

        public void QuizDropDown()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = CommandType.StoredProcedure;
            command2.CommandText = "[dbo].[PR_QUIZ_DROPDOWN]";
            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);
            List<QuizDropDown> QuizList = new List<QuizDropDown>();
            foreach (DataRow data in dataTable2.Rows)
            {
                QuizDropDown model = new QuizDropDown();
                model.QuizID = Convert.ToInt32(data["QuizID"]);
                model.QuizName = data["QuizName"].ToString();
                QuizList.Add(model);
            }
            ViewBag.QuizList = QuizList;
        }

        public void QuestionDropDown()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = CommandType.StoredProcedure;
            command2.CommandText = "[dbo].[PR_QUESTION_DROPDOWN]";
            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);
            List<QuestionDropDown> QuestionList = new List<QuestionDropDown>();
            foreach (DataRow data in dataTable2.Rows)
            {
                QuestionDropDown model = new QuestionDropDown();
                model.QuestionID = Convert.ToInt32(data["QuestionID"]);
                model.QuestionText = data["QuestionText"].ToString();
                QuestionList.Add(model);
            }
            ViewBag.QuestionList = QuestionList;
        }

        public void UserDropDown()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command2 = connection.CreateCommand();
            command2.CommandType = CommandType.StoredProcedure;
            command2.CommandText = "[dbo].[PR_USER_DROPDOWN]";
            SqlDataReader reader2 = command2.ExecuteReader();
            DataTable dataTable2 = new DataTable();
            dataTable2.Load(reader2);
            List<UserDropDown> userList = new List<UserDropDown>();
            foreach (DataRow data in dataTable2.Rows)
            {
                UserDropDown model = new UserDropDown();
                model.UserID = Convert.ToInt32(data["UserID"]);
                model.UserName = data["UserName"].ToString();
                userList.Add(model);
            }
            ViewBag.userList = userList;
        }



    }
}
