using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Permission_Practice
{
    public class Screen
    {
        public static string ConnectionString = @"server=DESKTOP-PP12F45\SQLEXPRESS;database=DB_Permissions_Practice;user id=sa;password=116767;";

        public int ScreenID { get; set; }
        public string ScreenName { get; set; }
        public Screen _Screen { get; set; }
        public Screen()
        {
            _Screen = new Screen();
        }
        public Screen(Screen screen=null)
        {
            _Screen = screen;
        }


        //private bool InsertScreen(Permission permission)
        //{

        //    int permissionID = -1;
        //    SqlConnection Connection = new SqlConnection(ConnectionString);
        //    string Query = @"insert into Permissions (UserID,ScreenID,CanView,CanAdd,CanEdit,CanDelete) values (@UserID,@ScreenID,@CanView,@CanAdd,@CanEdit,@CanDelete)
        //                    select Scope_Identity();";
        //    SqlCommand PersonCommand = new SqlCommand(Query, Connection);
        //    PersonCommand.Parameters.AddWithValue("@UserID", permission.UserID);
        //    PersonCommand.Parameters.AddWithValue("@ScreenID", permission.ScreenID);
        //    PersonCommand.Parameters.AddWithValue("@CanView", permission.CanView);
        //    PersonCommand.Parameters.AddWithValue("@CanAdd", permission.CanAdd);
        //    PersonCommand.Parameters.AddWithValue("@CanEdit", permission.CanEdit);
        //    PersonCommand.Parameters.AddWithValue("@CanDelete", permission.CanDelete);
        //    try
        //    {
        //        Connection.Open();
        //        object Result = PersonCommand.ExecuteScalar();
        //        if (Result != null && int.TryParse(Result.ToString(), out int ID))
        //        {
        //            permissionID = ID;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        permissionID = -1;
        //        Console.WriteLine("Error in Adding New User " + ex.Message);
        //    }
        //    finally
        //    {
        //        Connection.Close();
        //    }
        //    permission.UserID = permissionID;
        //    return permission.UserID > -1;

        //}
        //public static List<Screen> GetScreenID(int ID)
        //{
        //    List<Permission> permissions = new List<Permission>();
        //    //Permission permission = null;

        //    SqlConnection Connection = new SqlConnection(ConnectionString);
        //    string Query = @"select UserID,ScreenID,CanView,CanAdd,CanEdit,CanDelete from Permissions where UserID=@ID and IsActive=1;";

        //    SqlCommand Command = new SqlCommand(Query, Connection);
        //    Command.Parameters.AddWithValue("@ID", ID);

        //    try
        //    {
        //        Connection.Open();
        //        SqlDataReader Reader = Command.ExecuteReader();
        //        while (Reader.Read())
        //        {
        //            permissions.Add(MapPermission(Reader));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        permissions = null;
        //        Console.WriteLine("Error in Return User " + ex.Message);

        //    }
        //    finally
        //    {
        //        Connection.Close();
        //    }
        //    return permissions;
        //}
        //private static Screen MapScreen(SqlDataReader Reader)
        //{
        //    Permission permission = new Permission();
        //    permission.UserID = (int)Reader["UserID"];
        //    permission.ScreenID = (int)Reader["ScreenID"];
        //    permission.CanView = (bool)Reader["CanView"];
        //    permission.CanAdd = (bool)Reader["CanAdd"];
        //    permission.CanEdit = (bool)Reader["CanEdit"];
        //    permission.CanDelete = (bool)Reader["CanDelete"];
        //    return permission;
        //}
        //public static List<Screen> GetAllScreens()
        //{
        //    //Permission permission = null;
        //    List<Permission> permissions = null;

        //    SqlConnection Connection = new SqlConnection(ConnectionString);
        //    string Query = @"select UserID,ScreenID,CanView,CanAdd,CanEdit,CanDelete from Permissions;";

        //    SqlCommand Command = new SqlCommand(Query, Connection);
        //    //Command.Parameters.AddWithValue("@ID", ID);

        //    try
        //    {
        //        Connection.Open();
        //        SqlDataReader Reader = Command.ExecuteReader();
        //        while (Reader.Read())
        //        {

        //            permissions.Add(MapPermission(Reader));
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error in Adding New Person " + ex.Message);

        //    }
        //    finally
        //    {
        //        Connection.Close();
        //    }
        //    return permissions;

        //}
        //public bool UpdateScreen(Screen Screen)
        //{

        //    bool IsFound = false;
        //    SqlConnection Connection = new SqlConnection(ConnectionString);
        //    string UserQuery = @"Update Permissions set ScreenID=@ScreenID,CanView=@CanView,CanAdd=@CanAdd,CanEdit=@CanEdit,CanDelete=@CanDelete where UserID=@UserID";
        //    SqlCommand Command = new SqlCommand(UserQuery, Connection);
        //    Command.Parameters.AddWithValue("@UserID", Screen.UserID);
        //    Command.Parameters.AddWithValue("@ScreenID", Screen.ScreenID);
        //    Command.Parameters.AddWithValue("@CanView", Screen.CanView);
        //    Command.Parameters.AddWithValue("@CanAdd", Screen.CanAdd);
        //    Command.Parameters.AddWithValue("@CanEdit", Screen.CanEdit);
        //    Command.Parameters.AddWithValue("@CanDelete", Screen.CanDelete);

        //    try
        //    {
        //        Connection.Open();
        //        int EffectRow = Command.ExecuteNonQuery();

        //        IsFound = EffectRow > 0;


        //    }
        //    catch (Exception ex)
        //    {
        //        IsFound = false;
        //        Console.WriteLine("Error in Update person " + ex.Message);
        //    }
        //    finally
        //    {
        //        Connection.Close();
        //    }
        //    return IsFound;
        //}
        //public static bool DeleteScreen(int UserID)
        //{

        //    bool IsFound = false;
        //    SqlConnection Connection = new SqlConnection(ConnectionString);
        //    string UserQuery = @"delete Permissions where UserID=@UserID";
        //    SqlCommand UserCommand = new SqlCommand(UserQuery, Connection);
        //    UserCommand.Parameters.AddWithValue("@UserID", UserID);

        //    try
        //    {
        //        Connection.Open();
        //        int EffectedRows = UserCommand.ExecuteNonQuery();

        //        IsFound = EffectedRows > 0;


        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error in deleting Permission " + ex.Message);
        //        IsFound = false;
        //    }
        //    finally
        //    {
        //        Connection.Close();
        //    }
        //    return IsFound;
        //}
        //public bool Save()
        //{

        //    return UserID == 0 ? InsertScreen(this) : UpdateScreen(this);
        //}



    }

}
