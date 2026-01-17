using System;
using System.Collections.Generic;
using System.Data;
using ToDoDataAccessLayer;

namespace ToDoBussinessLayer
{
    public class ToDoBLL
    {
        //getting
        public static List<string> get_categories()
        {
            return ToDoDAL.update_categories();
        }

        public static List<string> get_tasks_only()
        {
            return ToDoDAL.update_tasks_only();
        }

        public static string[] get_views()
        {
            return ToDoDAL.views;
        }

        public static DataTable get_tasks(string view = ToDoDAL.shorttview, string category = ToDoDAL.Allcategoriesfliter)
        {
            return ToDoDAL.get_tasks_table(view, category);
        }


        //adding
        public static bool add_task(string task, string category)
        {
            return ToDoDAL.add_task(task, category);
        }

        public static bool add_category(string category)
        {
            return ToDoDAL.add_category(category);
        }


        //editing
        public static bool edit_category(string old_category, string new_category)
        {
            return ToDoDAL.edit_category(old_category, new_category);
        }

        public static bool edit_task(string old_task, string new_task)
        {
            return ToDoDAL.edit_task(old_task, new_task);
        }

        public static bool update_case(string task)
        {
            return ToDoDAL.update_case(task);
        }

        //delteing
        public static bool delete_category(string category)
        {
            return ToDoDAL.delete_category(category);
        }

        public static bool delete_task(string task)
        {
            return ToDoDAL.delete_task(task);
        }

    }

    public class ToDoBLLDone
    {
        //getting
        public static DataTable get_done_tasks_table()
        {
            return ToDoDALDone.get_done_tasks();
        }

        public static List<string> get_done_tasks_only()
        {
            return ToDoDALDone.update_done_tasks_only();
        }


        //adding
        public static bool move_task_to_done_table(string task)
        {
            return ToDoDALDone.add_task_to_donetable(task);
        }
        
        //deleteing
        public static bool delete_done_task(string task)
        {
            return ToDoDALDone.delete_done_task(task);
        }
    }
}
