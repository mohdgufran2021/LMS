using ApplicationLMS;
using ApplicationLMS.DTOs;
using ApplicationLMS.Interfaces.User;
using InfrastructureLMS.Data;
using System.Data;
using Microsoft.Data.SqlClient;
using DomainLMS.Models;

namespace InfrastructureLMS.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public UserRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Response> CreateUserAsync(Users user)
        {
            try
            {
                using var connection = _connectionFactory.CreateConnection(string.Empty);

                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                const string query = @"
                INSERT INTO tbl_Users
                (
                    Name,
                    Surname,
                    Login,
                    Email,
                    PasswordHash,
                    Timezone,
                    Locale,
                    EmailNotifications,
                    UserTypeId,
                    Status,
                    Description,
                    CreatedDate
                )
                VALUES
                (
                    @Name,
                    @Surname,
                    @Login,
                    @Email,
                    @PasswordHash,
                    @Timezone,
                    @Locale,
                    @EmailNotifications,
                    @UserTypeId,
                    @Status,
                    @Description,
                    GETDATE()
                );

                SELECT SCOPE_IDENTITY();";

                using var command = connection.CreateCommand();
                command.CommandText = query;

                command.Parameters.Add(new SqlParameter("@Name", user.Name ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Surname", user.Surname ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Login", user.Login ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter("@Email", user.Email ?? (object)DBNull.Value));

                // Later replace this with BCrypt password hashing
                command.Parameters.Add(new SqlParameter("@PasswordHash", user.PasswordHash ?? (object)DBNull.Value));

                command.Parameters.Add(new SqlParameter("@Timezone",
                    (object?)user.Timezone ?? DBNull.Value));

                command.Parameters.Add(new SqlParameter("@Locale",
                    (object?)user.Locale ?? DBNull.Value));

                command.Parameters.Add(new SqlParameter("@EmailNotifications", true));
                command.Parameters.Add(new SqlParameter("@UserTypeId", user.UserTypeId));
                command.Parameters.Add(new SqlParameter("@Status", true));

                command.Parameters.Add(new SqlParameter("@Description",
                    (object?)user.Description ?? DBNull.Value));

                var result = await command.ExecuteScalarAsync();
                var userId = Convert.ToInt32(result);

                return new Response
                {
                    Success = true,
                    Message = "User created successfully.",
                    Data = userId
                };
            }
            catch (Exception ex)
            {
                return new Response
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }


        public async Task<Response> LoginUser(string userName, string password)
        {
            try
            {
                using var connection = _connectionFactory.CreateConnection(string.Empty);

                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                const string query = @"
                                    SELECT
                                        UserId,
                                        Name,
                                        Login,
                                        Email,
                                        PasswordHash,
                                        UserTypeId,
                                        Status
                                    FROM tbl_Users
                                    WHERE Login = @Login;";

                using var command = connection.CreateCommand();
                command.CommandText = query;

                command.Parameters.Add(new SqlParameter("@Login", userName));

                using var reader = await command.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    return new Response
                    {
                        Success = false,
                        Message = "Invalid username or password."
                    };
                }

                var storedHash = reader["PasswordHash"].ToString();
                //string inputPassHash = BCrypt.Net.BCrypt.HashPassword(password);
                bool isValidPassword = BCrypt.Net.BCrypt.Verify(password, storedHash);

                if (!isValidPassword)
                {
                    return new Response
                    {
                        Success = false,
                        Message = "Invalid username or password."
                    };
                }

                if (!(bool)reader["Status"])
                {
                    return new Response
                    {
                        Success = false,
                        Message = "User account is inactive."
                    };
                }

                return new Response
                {
                    Success = true,
                    Message = "Login successful.",
                    Data = new Users
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        Name = reader["Name"].ToString(),
                        Login = reader["Login"].ToString(),
                        Email = reader["Email"].ToString(),
                        UserTypeId = Convert.ToInt32(reader["UserTypeId"])
                    }
                };
            }
            catch (Exception ex)
            {
                return new Response
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }
    }
}
