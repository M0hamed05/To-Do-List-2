using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Threading.Tasks;


namespace ToDoDataAccessLayer
{
    public class ToDoDAL
    {
        public const string shorttview = "Short";
        private const string fullview = "Full";
        public const string Allcategoriesfliter = "All";
        public static string []views = new string[] { shorttview, fullview };

        public static List <string> Categories = new List <string> ();

        public static List <string> update_categories()
        {
            
            Categories = new List<string>();

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = "SELECT CategoryName FROM Categories";

            SqlCommand command = new SqlCommand(query, connection);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Categories.Add(reader["CategoryName"].ToString()); 
                }
                reader.Close();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }
            
            return Categories;

        }

        public static List<string> update_tasks_only()
        {
            List<string> tasks = new List<string>();

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = "SELECT Task FROM Tasks";

            SqlCommand command = new SqlCommand(query, connection);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    tasks.Add(reader["Task"].ToString());
                }
                reader.Close();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return tasks;

        }

        //getting
        public static DataTable get_tasks_table(string view = shorttview,string category = Allcategoriesfliter)
        {
            DataTable dt = new DataTable();
            string query;
            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            if (view == shorttview)
            {
                query = (category == Allcategoriesfliter) ?
                    "SELECT * FROM ShortView" : "SELECT * FROM ShortView WHERE Category = @categoryname";
            }
            else
            {
                query = (category == Allcategoriesfliter) ?
                    "SELECT * FROM FullView" : "SELECT * FROM FullView WHERE Category = @categoryname";
            }

            SqlCommand command = new SqlCommand(query, connection);
            if (category != Allcategoriesfliter)
                command.Parameters.AddWithValue("@categoryname", category);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    dt.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return  dt;
        }
        
        public static int get_category_id(string category)
        {
            int id = 1;

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);
            string query = "SELECT CategoryID FROM Categories WHERE CategoryName = @name";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@name",category);

            try
            {
                connection.Open();
                object categoryid = command.ExecuteScalar();

                id = (categoryid != null) ? Convert.ToInt32(categoryid) : 1; //optimized

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }
            return id;
        }
     
        public static int get_task_id(string task)
        {
            int id = 1;
            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);
            string query = "SELECT TaskID FROM Tasks WHERE Task = @task";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@task", task);

            try
            {
                connection.Open();
                object categoryid = command.ExecuteScalar();
                if (!(categoryid != null && int.TryParse(categoryid.ToString(), out id)))
                {
                    id = 1;
                }

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return id;
        }

        //adding
        public static bool add_task(string task, string category)
        {
            if (string.IsNullOrWhiteSpace(task)) return false;
            bool action_success = false;
            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);
            string query = @"INSERT INTO [dbo].[Tasks] ([Task], [StartDate], [CaseID], [CategoryID])
                        VALUES (@task, @currentdate, @case, @category);";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@task", task);
            command.Parameters.AddWithValue("@currentdate", DateTime.Now);
            command.Parameters.AddWithValue("@case", 1);//default for new task
            command.Parameters.AddWithValue("@category", get_category_id(category));


            try
            {
                connection.Open();
                action_success = (command.ExecuteNonQuery() > 0) ? true : false;
            }
            catch (Exception)
            {
                action_success = false;
                throw;
            }
            finally
            {

                connection.Close();
            }

            return action_success;
        }

        public static bool add_category(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return false;
            bool action_success = false;

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);
            string query = @"INSERT INTO [dbo].[Categories] ([CategoryName])
                       VALUES (@name);";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@name",category);


            try
            {
                connection.Open();
                action_success = (command.ExecuteNonQuery() > 0) ? true : false;
            }
            catch (Exception)
            {
                action_success = false;
                throw;
            }
            finally
            {

                connection.Close();
            }

            return action_success;
        }

        //editing/update
        public static bool edit_category(string old_category, string new_category)
        {
            if (string.IsNullOrWhiteSpace(old_category)) return false;
            if (string.IsNullOrWhiteSpace(new_category)) return false;

            int categoryid = get_category_id(old_category);
            bool action_success = false;

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = @"UPDATE [dbo].[Categories]
                    SET [CategoryName] = @new
                        WHERE CategoryID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@new", new_category);
            command.Parameters.AddWithValue("@id", categoryid);

            try
            {
                connection.Open();
                action_success = (command.ExecuteNonQuery() > 0) ? true : false;
            }
            catch (Exception)
            {
                action_success = false;
                throw;
            }
            finally
            {
                connection.Close();
            }
            return action_success;

        }

        public static bool edit_task(string old_task,string new_task)
        {
            if (string.IsNullOrWhiteSpace(old_task)) return false;
            if (string.IsNullOrWhiteSpace(new_task)) return false;

            int id = get_task_id(old_task);
            bool action_success = false;

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = @"UPDATE [dbo].[Tasks]
                    SET [Task] = @new
                        WHERE TaskID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@new", new_task);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                action_success = (command.ExecuteNonQuery() > 0) ? true : false;
            }
            catch (Exception)
            {
                action_success = false;
                throw;
            }
            finally
            {
                connection.Close();
            }
            return action_success;
        }

        public static bool update_case(string task)
        {
            if (string.IsNullOrWhiteSpace(task)) return false;

            int id = get_task_id(task);
            bool action_success = false;

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = @"UPDATE [dbo].[Tasks]
                    SET [CaseID] = @new
                        WHERE TaskID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@new", 2);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                action_success = (command.ExecuteNonQuery() > 0) ? true : false;
            }
            catch (Exception)
            {
                action_success = false;
                throw;
            }
            finally
            {
                connection.Close();
            }
            return action_success;
        }


        //delete
        private static bool is_category_in_tasks(int category_id)
        {
            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = @"SELECT COUNT(*) FROM Tasks WHERE CategoryID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("id", category_id);

            bool found;

            try
            {
                connection.Open();//dont forget
                found = Convert.ToInt32(command.ExecuteScalar() ?? 0) > 0;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }
            return found;
        }

        private static void remove_category_from_tasks(int category_id)
        {
            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);
            
            string query = @"UPDATE [dbo].[Tasks]
                    SET [CategoryID] = @noneid
                        WHERE CategoryID = @id";

            SqlCommand command = new SqlCommand(query,connection);
            command.Parameters.AddWithValue("noneid", 1);
            command.Parameters.AddWithValue("id", category_id);

            try
            {
                connection.Open();//dont forget
                int rowsaffected = command.ExecuteNonQuery();
            }
            catch(Exception) 
            {
                throw;
            }
            finally
            {
                connection.Close();
            }
        }

        public static bool delete_category(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return false;
            
            int categoryid = get_category_id(category);

            if (categoryid == 1) return false;

            if(is_category_in_tasks(categoryid))
            remove_category_from_tasks (categoryid);

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = @"DELETE FROM [dbo].[Categories]
                        WHERE CategoryID = @id";
            bool action_success = false;

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", categoryid);

            try
            {
                connection.Open();
                action_success = (command.ExecuteNonQuery() > 0) ? true : false;
            }
            catch (Exception)
            {
                action_success = false;
                throw;
            }
            finally
            {
                connection.Close();
            }
            ;
            return action_success;

        }

        public static bool delete_task(string task)
        {
            if (string.IsNullOrWhiteSpace(task)) return false;
            int id = get_task_id(task);
            bool action_success = false;

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = @"DELETE FROM [dbo].[Tasks]
                        WHERE TaskID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                action_success = (command.ExecuteNonQuery() > 0) ? true : false;
            }
            catch (Exception)
            {
                action_success = false;
                throw;
            }
            finally
            {
                connection.Close();
            }
            return action_success;
        }

    }

    public class ToDoDALDone
    {
        private struct donetask
        {
            public int TaskID;
            public string Task;
            public string StartDate;
            public string EndDate;
            public string Case;
            public string Category;
        }

        //getting
        public static DataTable get_done_tasks()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);
            string query = "SELECT * FROM DoneTasks";

            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    dt.Load(reader);

                reader.Close();

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        private static donetask get_task_for_donetable(string task)
        {
            donetask task0 = new donetask();

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = "SELECT * FROM FullView WHERE TaskID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", ToDoDAL.get_task_id(task));

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    task0.TaskID = Convert.ToInt32(reader["TaskID"]);//instead of (int)
                    task0.Task = reader["Task"]?.ToString();
                    task0.StartDate = reader["Start Date"]?.ToString();//gives null instead of crash
                    task0.EndDate = DateTime.Now.ToString();
                    //task0.Case = ((reader["Case"]?.ToString() == "Done") ? (string)reader["Case"] : "Done";
                    task0.Case = "Done";
                    task0.Category = reader["Category"]?.ToString();
                }
                else
                {
                    task0.TaskID = -1;
                }
                    reader.Close();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return task0;
        }

        public static List<string> update_done_tasks_only()
        {
            List<string> tasks = new List<string>();

            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = "SELECT Task FROM DoneTasks";

            SqlCommand command = new SqlCommand(query, connection);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    tasks.Add(reader["Task"].ToString());
                }
                reader.Close();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return tasks;

        }

        //adding
        public static bool add_task_to_donetable(string task)
        {
            donetask task0 = get_task_for_donetable(task);

            if (task0.TaskID == -1) return false;
            bool action_success = false;
            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = @"INSERT INTO [dbo].[DoneTasks]
                           ([TaskID]
                           ,[Task]
                           ,[StartDate]
                           ,[EndDate]
                           ,[Case]
                           ,[Category])
                     VALUES
                           (@taskID
                           ,@task
                           ,@startDate
                           ,@endDate
                           ,@case
                           ,@category)";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@taskID", task0.TaskID);
            command.Parameters.AddWithValue("@task", task0.Task);
            command.Parameters.AddWithValue("@startDate", task0.StartDate);
            command.Parameters.AddWithValue("@endDate", task0.EndDate);
            command.Parameters.AddWithValue("@case", task0.Case);
            command.Parameters.AddWithValue("@category", task0.Category);

            try
            {
                connection.Open();
                action_success = (command.ExecuteNonQuery() > 0) ? true : false;

                if(action_success)
                ToDoDAL.delete_task(task);
            }
            catch(Exception)
            {
                action_success = false;
                throw;
            }
            finally
            {
                connection.Close() ;
            }

            return action_success;
        }
    
        //deleting

        public static int get_done_task_id(string done_task)
        {
            int id = 1;
            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);
            string query = "SELECT DoneTaskID FROM DoneTasks WHERE Task = @task";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@task", done_task);

            try
            {
                connection.Open();
                object categoryid = command.ExecuteScalar();
                if (!(categoryid != null && int.TryParse(categoryid.ToString(), out id)))
                {
                    id = 1;
                }

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return id;
        }

        public static bool delete_done_task(string task)
        {
            int donetaskid = get_done_task_id(task);

            bool action_success = false;
            SqlConnection connection = new SqlConnection(DataAcessSettings.connection_string);

            string query = "DELETE FROM DoneTasks WHERE DoneTaskID = @task";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@task", donetaskid);

            try
            {
                connection.Open();
                action_success = (command.ExecuteNonQuery() > 0);

            }
            catch (Exception)
            {
                action_success = false;
                throw;
            }
            finally
            {
                connection.Close();
            }
            return action_success;
        }
    }

}
