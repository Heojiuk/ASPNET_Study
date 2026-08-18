using DataAccessLayer.Models;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer.Mappers
{
    public class SQLHelper_LoginMapper : ISQLHelper_LoginMapper
    {


        private string connectionString = "";
        public SQLHelper_LoginMapper(string conn)
        {
            connectionString = conn;
        }

        /// <summary>
        /// 전달된 Entity에서 정보를 DB에 삽입 후 Entity에 ID값을 대입하여 반환한다.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<USER> Create(USER user)
        {
            try
            {
                // 1. SqlConnection 객체를 생성한다.
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    // 2. 생성한 sqlConnection 객체를 연다.
                    await sqlConnection.OpenAsync(); //비동기식 (추천)
                                                     //sqlConnection.Open(); //동기식

                    // 3. 연결 객체로부터 sql커맨드 객체를 생성해준다.
                    SqlCommand sqlCommand = sqlConnection.CreateCommand();

                    //4. sqlCommand 객체에 SQL 쿼리를 작성한다. 
                    //DB에서 1번째 컬럼 id는 자동 증가 컬럼이므로, 추가하지 않는다.
                    //sqlCommand.CommandText = "INSERT INTO USER (UserID, UserName, Point) VALUES (@UserID, @UserName, @Point)";
                    sqlCommand.CommandText = "INSERT INTO TBL_USER (UserID, UserName, Point) OUTPUT INSERTED.ID VALUES (@UserID, @UserName, @Point)";
                    sqlCommand.Parameters.AddWithValue("@UserID", user.UserID);
                    sqlCommand.Parameters.AddWithValue("@UserName", user.UserName);
                    sqlCommand.Parameters.AddWithValue("@Point", user.Point);

                    // 5. sqlCommand 객체를 실행한다.
                    user.ID = Convert.ToInt32(await sqlCommand.ExecuteScalarAsync());//1행 1열의 컬럼값을 반환한다. 

                    return user;
                }
            }
            catch (Exception e)
            {
                return null; //예외 발생 시 null 반환
            }

        }


        /// <summary>
        /// 전달된 Entity에서 정보를 DB에 삽입 후 Entity에 ID값을 대입하여 반환한다.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<List<USER>> GetAll()
        {
            try
            {
                List<USER> users = new List<USER>();
                // 1. SqlConnection 객체를 생성한다.
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    // 2. 생성한 sqlConnection 객체를 연다.
                    await sqlConnection.OpenAsync(); //비동기식 (추천)
                                                     //sqlConnection.Open(); //동기식

                    // 3. 연결 객체로부터 sql커맨드 객체를 생성해준다.
                    SqlCommand sqlCommand = sqlConnection.CreateCommand();

                    //4. sqlCommand 객체에 SQL 쿼리를 작성한다. 
                    //DB에서 1번째 컬럼 id는 자동 증가 컬럼이므로, 추가하지 않는다.
                    //sqlCommand.CommandText = "INSERT INTO USER (UserID, UserName, Point) VALUES (@UserID, @UserName, @Point)";
                    sqlCommand.CommandText = "SELECT * FROM TBL_USER";
                    SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            //username으로 정렬한 후, string타입으로 반환
                            USER newUser = new USER
                            {
                                ID = reader.GetInt32(reader.GetOrdinal("ID")),
                                UserID = reader.GetString(reader.GetOrdinal("UserID")),
                                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                                Point = reader.GetInt32(reader.GetOrdinal("Point"))
                            };
                            users.Add(newUser);


                        }

                        reader.Close(); //리더를 닫는다.
                    }

                    return users;
                }
            }
            catch (Exception e)
            {
                return null; //예외 발생 시 null 반환
            }

        }
    }
}
