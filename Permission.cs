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
        //public enum _enMode { AddNew = 0, Update = 1 }
       // private _enMode Mode;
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
            return permission.UserID >-1;

        }
        public static List<Permission> GetPermissionUserID(int ID)
        {
            List<Permission> permissions = new List<Permission>();
            //Permission permission = null;

            SqlConnection Connection = new SqlConnection(ConnectionString);
            string Query = @"select UserID,ScreenID,CanView,CanAdd,CanEdit,CanDelete from Permissions where UserID=@ID and IsActive=1;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ID", ID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                 while(Reader.Read())
                {
                    permissions.Add(MapPermission(Reader));
                }
            }
            catch (Exception ex)
            {
                permissions = null;
                Console.WriteLine("Error in Return User " + ex.Message);

            }
            finally
            {
                Connection.Close();
            }
            return permissions;
        }
        private static Permission MapPermission(SqlDataReader Reader)
        {
            Permission permission = new Permission();
            permission.UserID = (int)Reader["UserID"];
            permission.ScreenID = (int)Reader["ScreenID"];
            permission.CanView = (bool)Reader["CanView"];
            permission.CanAdd = (bool)Reader["CanAdd"];
            permission.CanEdit = (bool)Reader["CanEdit"];
            permission.CanDelete = (bool)Reader["CanDelete"];
            return permission;
        }
        public static List<Permission> GetAllPermissions()
        {
            //Permission permission = null;
            List<Permission> permissions = null;

            SqlConnection Connection = new SqlConnection(ConnectionString);
            string Query = @"select UserID,ScreenID,CanView,CanAdd,CanEdit,CanDelete from Permissions;";

            SqlCommand Command = new SqlCommand(Query, Connection);
            //Command.Parameters.AddWithValue("@ID", ID);

            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                while (Reader.Read())
                {

                   permissions.Add(MapPermission(Reader));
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
            return permissions;

        }
        public bool UpdatePermission(Permission permission)
        {

            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(ConnectionString);
            string UserQuery = @"Update Permissions set ScreenID=@ScreenID,CanView=@CanView,CanAdd=@CanAdd,CanEdit=@CanEdit,CanDelete=@CanDelete where UserID=@UserID";
            SqlCommand Command = new SqlCommand(UserQuery, Connection);
            Command.Parameters.AddWithValue("@UserID", permission.UserID);
            Command.Parameters.AddWithValue("@ScreenID", permission.ScreenID);
            Command.Parameters.AddWithValue("@CanView", permission.CanView);
            Command.Parameters.AddWithValue("@CanAdd", permission.CanAdd);
            Command.Parameters.AddWithValue("@CanEdit", permission.CanEdit);
            Command.Parameters.AddWithValue("@CanDelete", permission.CanDelete);

            try
            {
                Connection.Open();
                int EffectRow = Command.ExecuteNonQuery();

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
        public static bool DeletePermission(int UserID)
        {

            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(ConnectionString);
            string UserQuery = @"delete Permissions where UserID=@UserID";
            SqlCommand UserCommand = new SqlCommand(UserQuery, Connection);
            UserCommand.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                Connection.Open();
                int EffectedRows = UserCommand.ExecuteNonQuery();

                IsFound = EffectedRows > 0;


            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in deleting Permission " + ex.Message);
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
