using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Permission_Practice
{
    public class User
    {

        public static string ConnectionString = @"server=DESKTOP-PP12F45\SQLEXPRESS;database=DB_Permissions_Practice;user id=sa;password=116767;";
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }

        public User() { }
        public User(User user) 
        {
            UserID = user.UserID;
            UserName = user.UserName;
            PasswordHash = user.PasswordHash;
            IsActive = user.IsActive;
        }

        private bool InsertUser(User user)
        {

            int UserID = -1;
            SqlConnection Connection = new SqlConnection(ConnectionString);
            string PersonQuery = @"insert into Users (UserName,PasswordHash,IsActive) values (@UserName,@PasswordHash,@IsActive)
                            select Scope_Identity();";
            SqlCommand PersonCommand = new SqlCommand(PersonQuery, Connection);
            PersonCommand.Parameters.AddWithValue("@UserName", user.UserName);
            PersonCommand.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            PersonCommand.Parameters.AddWithValue("@IsActive", user.IsActive);
           
            try
            {
                Connection.Open();
                object Result = PersonCommand.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    UserID = ID;
                }

            }
            catch (Exception ex)
            {
                UserID = -1;
                Console.WriteLine("Error in Adding New User " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }
            user.UserID=UserID;
            return user.UserID > -1;

        }
        public static User GetUserByID(int ID)
        {

            User user = null;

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
                    user = new User();
                    user.UserID = (int)Reader["UserID"];
                    user.UserName = Reader["UserName"].ToString();
                    user.PasswordHash = Reader["BirthDate"].ToString();
                    user.IsActive = (bool)Reader["IsActive"];
                    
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
        public static List<User> GetAllUser()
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
        public bool UpdateUser(User user)
        {

            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(ConnectionString);
            string UserQuery = @"Update Users set UserName=@UserName,PasswordHash=@PasswordHash,IsActive=@IsActive where UserID=@UserID";
            SqlCommand PersonCommand = new SqlCommand(UserQuery, Connection);
            PersonCommand.Parameters.AddWithValue("@UserID", user.UserID);
            PersonCommand.Parameters.AddWithValue("@UserName", user.UserName);
            PersonCommand.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            PersonCommand.Parameters.AddWithValue("@IsActive", user.IsActive);
            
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
        public static bool DeletePerson(int PersonID)
        {

            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(ConnectionString);
            string UserQuery = @"delete Users where UserID=@ID";
            SqlCommand UserCommand = new SqlCommand(UserQuery, Connection);
            UserCommand.Parameters.AddWithValue("@PersonID", PersonID);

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
        private bool Save()
        {
            return UserID == 0 ? InsertUser(this) : UpdateUser(this);
        }




    }
}
