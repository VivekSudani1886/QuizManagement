using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using NiceAdminDemo.Models;
using QuizManagementSystem.Models;
using OfficeOpenXml;

namespace QuizManagementSystem.Controllers
{
    [CheckAccess]
    public class QuizController : Controller
    {
        private readonly IConfiguration configuration;

        public QuizController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        // Add/Edit Quiz
        public IActionResult QuizAddEdit(int? QuizID)
        {
            QuizLevelDropDown();

            if (QuizID == null)
            {
                return View();
            }

            string connectionString = configuration.GetConnectionString("ConnectionString");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("PR_Quiz_SelectByPK", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@QuizID", QuizID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            DataTable table = new DataTable();
                            table.Load(reader);
                            QuizModel model = new QuizModel();

                            foreach (DataRow row in table.Rows)
                            {
                                model.QuizName = row["QuizName"].ToString();
                                model.QuizDate = row["QuizDate"] != DBNull.Value ? Convert.ToDateTime(row["QuizDate"]) : DateTime.MinValue;
                                model.QuizID = Convert.ToInt32(row["QuizID"]);
                                model.TotalQuestions = Convert.ToInt32(row["TotalQuestions"]);
                                model.UserID = Convert.ToInt32(row["UserID"]);
                            }

                            return View(model);
                        }
                    }
                }
            }

            return View();
        }

        // Dropdown list for User Selection
        public void QuizLevelDropDown()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("PR_User_DROPDOWN", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable dataTable = new DataTable();
                        dataTable.Load(reader);
                        List<UserModel> userList = new List<UserModel>();

                        foreach (DataRow row in dataTable.Rows)
                        {
                            userList.Add(new UserModel
                            {
                                UserID = row["UserID"] != DBNull.Value ? Convert.ToInt32(row["UserID"]) : null,
                                UserName = row["UserName"].ToString()
                            });
                        }

                        ViewBag.UserList = userList;
                    }
                }
            }
        }

        // Add/Edit Quiz Method
        public IActionResult QuizAddEditMethod(QuizModel quiz)
        {
            if (ModelState.IsValid)
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(quiz.QuizID == null ? "PR_Quiz_Insert" : "PR_Quiz_UpdateByPK", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        if (quiz.QuizID != null)
                        {
                            command.Parameters.Add("@QuizID", SqlDbType.Int).Value = quiz.QuizID;
                        }

                        command.Parameters.Add("@QuizName", SqlDbType.NVarChar).Value = quiz.QuizName;
                        command.Parameters.Add("@TotalQuestions", SqlDbType.Int).Value = quiz.TotalQuestions;
                        command.Parameters.Add("@QuizDate", SqlDbType.Date).Value = quiz.QuizDate;
                        command.Parameters.Add("@UserID", SqlDbType.Int).Value = quiz.UserID;

                        command.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("QuizList");
            }

            QuizLevelDropDown();
            return View("QuizAddEdit", quiz);
        }

        // List Quizzes
        public IActionResult QuizList()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("PR_Quiz_SelectAll", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable table = new DataTable();
                        table.Load(reader);
                        return View(table);
                    }
                }
            }
        }

        // Delete Quiz
        public IActionResult QuizDelete(int QuizID)
        {
            try
            {
                string connectionString = configuration.GetConnectionString("ConnectionString");

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("PR_Quiz_DeleteByPK", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@QuizID", SqlDbType.Int).Value = QuizID;
                        command.ExecuteNonQuery();
                    }
                }

                TempData["SuccessMessage"] = "Quiz deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the Quiz: " + ex.Message;
            }

            return RedirectToAction("QuizList");
        }


        //ExportToExcel
        public IActionResult ExportToExcel()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;
            sqlCommand.CommandText = "PR_Quiz_SelectAll";
            

            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            DataTable data = new DataTable();
            data.Load(sqlDataReader);

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("DataSheet");

                // Add headers
                worksheet.Cells[1, 1].Value = "QuizID";
                worksheet.Cells[1, 2].Value = "QuizName";
                worksheet.Cells[1, 3].Value = "TotalQuestions";
                worksheet.Cells[1, 4].Value = "UserID";
                worksheet.Cells[1, 5].Value = "QuizDate";




                // Add data
                int row = 2;
                foreach (DataRow item in data.Rows)
                {
                    worksheet.Cells[row, 1].Value = item["QuizID"];
                    worksheet.Cells[row, 2].Value = item["QuizName"];
                    worksheet.Cells[row, 4].Value = item["TotalQuestions"];
                    worksheet.Cells[row, 5].Value = item["UserID"];               
                    worksheet.Cells[row, 5].Value = item["QuizDate"];
                    row++;
                }

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"Data-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }
    }
}
