using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace GradeApp.DAL
{
    /// <summary>Модуль доступа к данным (DAL): подключение к БД и параметризованные запросы CRUD.</summary>
    public class Database
    {
        private readonly string _connectionString;

        public Database()
        {
            _connectionString = ConfigurationManager
                .ConnectionStrings["StudentsDb"].ConnectionString;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>Аутентификация пользователя по логину и паролю.</summary>
        public Tuple<string, string> Authenticate(string login, string password)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT FullName, Role FROM dbo.Users WHERE Login = @login AND Password = @pass", conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", password);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read())
                            return Tuple.Create(r.GetString(0), r.GetString(1));
                }
            }
            return null;
        }

        public DataTable GetGroups()
        {
            return ExecuteTable("SELECT Id, Name FROM dbo.Groups ORDER BY Name");
        }

        public DataTable GetStudents(int? groupId = null)
        {
            string sql = @"SELECT s.Id, s.LastName, s.FirstName, s.BirthDate,
                                  s.GroupId, gr.Name AS GroupName
                           FROM dbo.Students s JOIN dbo.Groups gr ON gr.Id = s.GroupId";
            if (groupId.HasValue) sql += " WHERE s.GroupId = @gid";
            sql += " ORDER BY s.LastName";
            if (groupId.HasValue)
                return ExecuteTable(sql, c => c.Parameters.AddWithValue("@gid", groupId.Value));
            return ExecuteTable(sql);
        }

        /// <summary>Добавляет студента и возвращает его идентификатор (INSERT).</summary>
        public int AddStudent(int groupId, string lastName, string firstName, DateTime birthDate)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    @"INSERT INTO dbo.Students (GroupId, LastName, FirstName, BirthDate)
                      VALUES (@g, @ln, @fn, @bd); SELECT SCOPE_IDENTITY();", conn))
                {
                    cmd.Parameters.AddWithValue("@g", groupId);
                    cmd.Parameters.AddWithValue("@ln", lastName);
                    cmd.Parameters.AddWithValue("@fn", firstName);
                    cmd.Parameters.AddWithValue("@bd", birthDate);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>Обновляет данные студента (UPDATE).</summary>
        public void UpdateStudent(int id, int groupId, string lastName, string firstName, DateTime birthDate)
        {
            ExecuteNonQuery(@"UPDATE dbo.Students
                              SET GroupId = @g, LastName = @ln, FirstName = @fn, BirthDate = @bd
                              WHERE Id = @id",
                c =>
                {
                    c.Parameters.AddWithValue("@g", groupId);
                    c.Parameters.AddWithValue("@ln", lastName);
                    c.Parameters.AddWithValue("@fn", firstName);
                    c.Parameters.AddWithValue("@bd", birthDate);
                    c.Parameters.AddWithValue("@id", id);
                });
        }

        /// <summary>Удаляет студента (DELETE); оценки удаляются каскадно.</summary>
        public void DeleteStudent(int id)
        {
            ExecuteNonQuery("DELETE FROM dbo.Students WHERE Id = @id",
                c => c.Parameters.AddWithValue("@id", id));
        }

        public DataTable GetGradesFull()
        {
            return ExecuteTable("SELECT Id, Student, GroupName, Subject, GradeValue, GradeDate FROM dbo.vwGradesFull ORDER BY Student");
        }

        /// <summary>Ставит оценку (вставка или замена существующей).</summary>
        public void SetGrade(int studentId, int subjectId, int grade)
        {
            ExecuteNonQuery(@"IF EXISTS (SELECT 1 FROM dbo.Grades WHERE StudentId = @s AND SubjectId = @sub)
                                 UPDATE dbo.Grades SET GradeValue = @v, GradeDate = GETDATE()
                                 WHERE StudentId = @s AND SubjectId = @sub
                             ELSE
                                 INSERT INTO dbo.Grades (StudentId, SubjectId, GradeValue) VALUES (@s, @sub, @v)",
                c =>
                {
                    c.Parameters.AddWithValue("@s", studentId);
                    c.Parameters.AddWithValue("@sub", subjectId);
                    c.Parameters.AddWithValue("@v", grade);
                });
        }

        public DataTable GetSubjects()
        {
            return ExecuteTable("SELECT Id, Name FROM dbo.Subjects ORDER BY Name");
        }

        public DataTable GetAverageGrades()
        {
            return ExecuteTable(@"SELECT s.LastName + ' ' + s.FirstName AS Student,
                                         AVG(CAST(g.GradeValue AS FLOAT)) AS AverageGrade
                                  FROM dbo.Students s JOIN dbo.Grades g ON g.StudentId = s.Id
                                  GROUP BY s.LastName, s.FirstName ORDER BY 1");
        }

        private DataTable ExecuteTable(string sql, Action<SqlCommand> setup = null)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                setup?.Invoke(cmd);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        private void ExecuteNonQuery(string sql, Action<SqlCommand> setup = null)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    setup?.Invoke(cmd);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
