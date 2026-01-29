using MvcCoreCrudDepartamentosAdo.Models;

namespace MvcCoreCrudDepartamentosAdo.Repositories
{
    public class RepositoryDepartamentos
    {
        private SqlConnection cn;
        private SqlCommand com;
        private SqlDataReader reader;

        public RepositoryDepartamentos(string connectionString)
        {
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        // GET ALL
        public List<Departamento> GetDepartamentos()
        {
            string sql = "SELECT DEPT_NO, DNOMBRE, LOC FROM DEPT";
            this.com.CommandText = sql;

            this.cn.Open();
            this.reader = this.com.ExecuteReader();

            List<Departamento> departamentos = new();

            while (this.reader.Read())
            {
                departamentos.Add(new Departamento
                {
                    IdDepartamento = this.reader.GetInt32(0),
                    Nombre = this.reader.GetString(1),
                    Localidad = this.reader.GetString(2)
                });
            }

            this.reader.Close();
            this.cn.Close();

            return departamentos;
        }

        // FIND
        public Departamento FindDepartamento(int id)
        {
            string sql = "SELECT DEPT_NO, DNOMBRE, LOC FROM DEPT WHERE DEPT_NO=@ID";
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@ID", id);

            this.cn.Open();
            this.reader = this.com.ExecuteReader();

            Departamento dept = null;

            if (this.reader.Read())
            {
                dept = new Departamento
                {
                    IdDepartamento = this.reader.GetInt32(0),
                    Nombre = this.reader.GetString(1),
                    Localidad = this.reader.GetString(2)
                };
            }

            this.reader.Close();
            this.cn.Close();
            this.com.Parameters.Clear();

            return dept;
        }

        // INSERT
        public void InsertDepartamento(Departamento dept)
        {
            string sql = "INSERT INTO DEPT VALUES (@ID, @NOMBRE, @LOC)";
            this.com.CommandText = sql;

            this.com.Parameters.AddWithValue("@ID", dept.IdDepartamento);
            this.com.Parameters.AddWithValue("@NOMBRE", dept.Nombre);
            this.com.Parameters.AddWithValue("@LOC", dept.Localidad);

            this.cn.Open();
            this.com.ExecuteNonQuery();
            this.cn.Close();

            this.com.Parameters.Clear();
        }

        // UPDATE
        public void UpdateDepartamento(Departamento dept)
        {
            string sql = "UPDATE DEPT SET DNOMBRE=@NOMBRE, LOC=@LOC WHERE DEPT_NO=@ID";
            this.com.CommandText = sql;

            this.com.Parameters.AddWithValue("@ID", dept.IdDepartamento);
            this.com.Parameters.AddWithValue("@NOMBRE", dept.Nombre);
            this.com.Parameters.AddWithValue("@LOC", dept.Localidad);

            this.cn.Open();
            this.com.ExecuteNonQuery();
            this.cn.Close();

            this.com.Parameters.Clear();
        }

        // DELETE
        public void DeleteDepartamento(int id)
        {
            string sql = "DELETE FROM DEPT WHERE DEPT_NO=@ID";
            this.com.CommandText = sql;
            this.com.Parameters.AddWithValue("@ID", id);

            this.cn.Open();
            this.com.ExecuteNonQuery();
            this.cn.Close();

            this.com.Parameters.Clear();
        }
    }
}
