using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Training3
{
    static public class UsersController
    {
        static private string connectionString = "Data Source=DESKTOP-1A6GQ2D\\SQLEXPRESS;Integrated Security=True;Initial Catalog=trainingV2;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True";

        static private string _userRole;
        static private string _userLogin;

        static private string _userName;
        static private string _userLastname;
        static private string _userSurname;
        static private string _fullUserInfo;


        static public bool LoginUser(string login, string password) 
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                SqlCommand select = new SqlCommand(@"SELECT [Логин], [Пароль], [Роль сотрудника], [Имя], [Фамилия], [Отчество] FROM [User] WHERE ([Логин] = @login AND [Пароль] = @password)", connection);

                select.Parameters.AddWithValue("@login", login);
                select.Parameters.AddWithValue("@password", password);

                using (SqlDataReader reader = select.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        _userLogin = reader["Логин"].ToString();
                        _userRole = reader["Роль сотрудника"].ToString();
                        _userName = reader["Имя"].ToString();
                        _userLastname = reader["Фамилия"].ToString();
                        _userSurname = reader["Отчество"].ToString();

                        _fullUserInfo = $"{_userRole}: {_userName} {_userLastname} {_userSurname}";
                        return true;
                    }
                }
            }
            return false;
        }

        static public string ShowUserRole()
        {
            return _fullUserInfo ?? "Гость";
        }
    }
}
