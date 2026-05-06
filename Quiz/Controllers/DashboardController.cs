using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using QuizManagementSystem.Models;


namespace QuizManagementSystem.Controllers
{
    [CheckAccess]

    public class DashboardController : Controller
    {

        private IConfiguration configuration;

        public DashboardController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public IActionResult Dashboard()
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            CountModel model = new CountModel();


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // ✅ 1. Get Dashboard Counts
                using (SqlCommand command = new SqlCommand("Pr_Dashbord", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.QuizCount = reader.GetInt32(reader.GetOrdinal("QuizCount"));
                            model.QuestionCount = reader.GetInt32(reader.GetOrdinal("QuestionCount"));
                            model.QuizWiseQuestionCount = reader.GetInt32(reader.GetOrdinal("QuizWiseQuestionCount"));
                            model.QuestionLevelCount = reader.GetInt32(reader.GetOrdinal("QuestionLevelCount"));


                        }
                    }
                }

                using (SqlCommand command = new SqlCommand("Pr_LevelCount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.EasyCount = reader.GetInt32(reader.GetOrdinal("EasyCount"));
                            model.MediumCount = reader.GetInt32(reader.GetOrdinal("MediumCount"));
                            model.HardCount = reader.GetInt32(reader.GetOrdinal("HardCount"));
                            


                        }
                    }
                }
                SqlCommand questionLevelNameCountObjCmd = connection.CreateCommand();
                questionLevelNameCountObjCmd.CommandType = CommandType.StoredProcedure;
                questionLevelNameCountObjCmd.CommandText = "PR_MST_QuestionLevel_Name_Count";


                SqlDataReader countReader = questionLevelNameCountObjCmd.ExecuteReader();
                List<Question_Level_Name_CountModel> questionLevelList = new List<Question_Level_Name_CountModel>();

                if (countReader.HasRows)
                {
                    DataTable data = new DataTable();
                    data.Load(countReader);
                    foreach (DataRow dr in data.Rows)
                    {
                        Question_Level_Name_CountModel demomodel = new Question_Level_Name_CountModel
                        {
                            QuestionLevel = dr["QuestionLevel"].ToString(),
                            Question_Level_Count = Convert.ToInt32(dr["Question_Level_Count"])
                        };

                        questionLevelList.Add(demomodel);
                    }
                }


                Dictionary<string, object> valuePairs = new Dictionary<string, object>();
                valuePairs.Add("DashboardCount", model);
                valuePairs.Add("QuestionLevelCount", questionLevelList);

                connection.Close();

                return View(valuePairs);


                return View(model);
            }
        }
    }

}

