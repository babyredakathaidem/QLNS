using QLNS.DAO;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System;
using DTO;
public class ThongBaoDAO
{
    public List<ThongBaoDTO> GetAll()
    {
        string query = "SELECT * FROM ThongBao";
        DataTable dt = DataProvider.ExecuteQuery(query);
        List<ThongBaoDTO> list = new List<ThongBaoDTO>();

        foreach (DataRow row in dt.Rows)
        {
            list.Add(new ThongBaoDTO()
            {
                Id = Convert.ToInt32(row["Id"]),
                NoiDung = row["NoiDung"].ToString(),
                ThoiGian = Convert.ToDateTime(row["ThoiGian"]),
                Anh = row["Anh"] != DBNull.Value ? (byte[])row["Anh"] : null
            });
        }

        return list;
    }

    public void Insert(ThongBaoDTO tb)
    {
        string query = "INSERT INTO ThongBao (NoiDung, ThoiGian, Anh) VALUES (@NoiDung, @ThoiGian, @Anh)";
        SqlParameter[] parameters = new SqlParameter[]
        {
                new SqlParameter("@NoiDung", tb.NoiDung),
                new SqlParameter("@ThoiGian", tb.ThoiGian),
                new SqlParameter("@Anh", (object)tb.Anh ?? DBNull.Value)
        };
        DataProvider.ExecuteNonQuery(query, parameters);
    }

    public void Update(ThongBaoDTO tb)
    {
        string query = "UPDATE ThongBao SET NoiDung = @NoiDung, ThoiGian = @ThoiGian, Anh = @Anh WHERE Id = @Id";
        SqlParameter[] parameters = new SqlParameter[]
        {
                new SqlParameter("@NoiDung", tb.NoiDung),
                new SqlParameter("@ThoiGian", tb.ThoiGian),
                new SqlParameter("@Anh", (object)tb.Anh ?? DBNull.Value),
                new SqlParameter("@Id", tb.Id)
        };
        DataProvider.ExecuteNonQuery(query, parameters);
    }

    public void Delete(int id)
    {
        string query = "DELETE FROM ThongBao WHERE Id = @Id";
        SqlParameter[] parameters = new SqlParameter[]
        {
                new SqlParameter("@Id", id)
        };
        DataProvider.ExecuteNonQuery(query, parameters);
    }
}