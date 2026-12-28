using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Permission_Practice
{
    public class Permission
    {

        public static string ConnectionString = @"server=DESKTOP-PP12F45\SQLEXPRESS;database=DB_Permissions_Practice;user id=sa;password=116767;";
        public enum _enMode { AddNew = 0, Update = 1 }
        private _enMode Mode;
        public int UserID { get; set; }
        public int ScreenID { get; set; }
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
      //  Permission _Permission { get; set; }
        public Permission()
        {
           // _Permission = new Permission();
            
        }
        public Permission(Permission Source)
        {

            UserID = Source.UserID;
            ScreenID = Source.ScreenID;
            CanView = Source.CanView;
            CanAdd = Source.CanAdd;
            CanEdit = Source.CanEdit;
            CanDelete = Source.CanDelete;

        }


        private bool InsertPermission(Permission permission)
        {

            int permissionID = -1;
            SqlConnection Connection = new SqlConnection(ConnectionString);
            string Query = @"insert into Permissions (UserID,ScreenID,CanView,CanAdd,CanEdit,CanDelete) values (@UserID,@ScreenID,@CanView,@CanAdd,@CanEdit,@CanDelete)
                            select Scope_Identity();";
            SqlCommand PersonCommand = new SqlCommand(Query, Connection);
            PersonCommand.Parameters.AddWithValue("@UserID", permission.UserID);
            PersonCommand.Parameters.AddWithValue("@ScreenID", permission.ScreenID);
            PersonCommand.Parameters.AddWithValue("@CanView", permission.CanView);
            PersonCommand.Parameters.AddWithValue("@CanAdd", permission.CanAdd);
            PersonCommand.Parameters.AddWithValue("@CanEdit", permission.CanEdit);
            PersonCommand.Parameters.AddWithValue("@CanDelete", permission.CanDelete);
            try
            {
                Connection.Open();
                object Result = PersonCommand.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    permissionID = ID;
                }

            }
            catch (Exception ex)
            {
                permissionID = -1;
                Console.WriteLine("Error in Adding New User " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            permission.UserID = permissionID;
            return permission.UserID > -1;

        }
        public static List<Permission> GetPermissionUserID(int ID)
        {
            List<Permission> permissions = new < Permission > ();
            Permission permission = null;

            SqlConnection Connection = new SqlConnection(ConnectionString);
            string Query = @"select UserID,UserName,PasswordHash,IsActive from Users where UserID=@ID and IsActive=1;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ID", ID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    permission = new User();
                    permission. = (int)Reader["UserID"];
                    permission.UserName = Reader["UserName"].ToString();
                    permission.PasswordHash = Reader["BirthDate"].ToString();
                    permission.IsActive = (bool)Reader["IsActive"];

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in Return User " + ex.Message);

            }
            finally
            {
                Connection.Close();
            }
            return user;
        }
        public static List<Permission> GetAllPermissions()
        {
            User user = null;
            List<User> users = null;

            SqlConnection Connection = new SqlConnection(ConnectionString);
            string Query = @"select UserID,UserName,PasswordHash,IsActive from Users;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            //Command.Parameters.AddWithValue("@ID", ID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                while (Reader.Read())
                {

                    user = new User();
                    user.UserID = (int)Reader["UserID"];
                    user.UserName = Reader["UserName"].ToString();
                    user.PasswordHash = Reader["BirthDate"].ToString();
                    user.IsActive = (bool)Reader["IsActive"];
                    users.Add(user);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in Adding New Person " + ex.Message);

            }
            finally
            {
                Connection.Close();
            }
            return users;

        }
        public bool UpdatePermission(Permission permission)
        {

            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(ConnectionString);
            string UserQuery = @"Update Users set UserName=@UserName,PasswordHash=@PasswordHash,IsActive=@IsActive where UserID=@UserID";
            SqlCommand PersonCommand = new SqlCommand(UserQuery, Connection);
            PersonCommand.Parameters.AddWithValue("@UserID", permission.UserID);
            PersonCommand.Parameters.AddWithValue("@UserName", permission.UserName);
            PersonCommand.Parameters.AddWithValue("@PasswordHash", permission.PasswordHash);
            PersonCommand.Parameters.AddWithValue("@IsActive", permission.IsActive);

            try
            {
                Connection.Open();
                int EffectRow = PersonCommand.ExecuteNonQuery();

                IsFound = EffectRow > 0;


            }
            catch (Exception ex)
            {
                IsFound = false;
                Console.WriteLine("Error in Update person " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            return IsFound;
        }
        public static bool DeletePermission(int permissionID)
        {

            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(ConnectionString);
            string UserQuery = @"delete Users where UserID=@ID";
            SqlCommand UserCommand = new SqlCommand(UserQuery, Connection);
            UserCommand.Parameters.AddWithValue("@PersonID", permissionID);

            try
            {
                Connection.Open();
                int EffectedRows = UserCommand.ExecuteNonQuery();

                IsFound = EffectedRows > 0;


            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in deleting user " + ex.Message);
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsFound;
        }
        public bool Save()
        {
            return UserID == 0 ? InsertPermission(this) : UpdatePermission(this);
        }





    }
}
