using AdoNetPracticaMartes.Helpers;
using AdoNetPracticaMartes.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

#region PROCEDIMIENTOS ALMACENADOS

//create procedure SP_ALL_HOSPITALES
//as
//	select * from HOSPITAL
//go

//create procedure SP_GET_DOCTORES_PLANTILLA
//(@nombreHospital NVARCHAR(50), @suma int OUT, @media int OUT, @personas int OUT) 
//as 

//	SELECT @suma = isnull(SUM(SALARIO), 0), @media = isnull(AVG(SALARIO), 0), @personas = isnull(COUNT(APELLIDO), 0) 
//	FROM (SELECT APELLIDO, ESPECIALIDAD, SALARIO 
//	FROM DOCTOR WHERE HOSPITAL_COD = (SELECT HOSPITAL_COD FROM HOSPITAL WHERE NOMBRE = @nombreHospital) 
//	union SELECT APELLIDO, FUNCION, SALARIO 
//	FROM PLANTILLA WHERE HOSPITAL_COD = (SELECT HOSPITAL_COD FROM HOSPITAL WHERE NOMBRE = @nombreHospital))
//	AS DatosEmpleados

//	SELECT APELLIDO, ESPECIALIDAD, SALARIO
//	FROM DOCTOR WHERE HOSPITAL_COD = (SELECT HOSPITAL_COD FROM HOSPITAL WHERE NOMBRE = @nombreHospital) 
//	union 
//	SELECT APELLIDO, FUNCION, SALARIO 
//	FROM PLANTILLA WHERE HOSPITAL_COD = (SELECT HOSPITAL_COD FROM HOSPITAL WHERE NOMBRE = @nombreHospital) 
//go
#endregion

namespace AdoNetPracticaMartes.Repositories
{
    public class RepositoryHospitalesEmpleados
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositoryHospitalesEmpleados()
        {
            IConfigurationRoot configuration = HelperConfig.GetConfiguration();
            this.cn = new SqlConnection(configuration.GetConnectionString("SqlLocalTajamar"));
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<string>> GetHospitales()
        {
            string sql = "SP_ALL_HOSPITALES";
            List<string> hospitales = new List<string>();
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                hospitales.Add(this.reader["NOMBRE"].ToString());
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return hospitales;
        }

        public async Task<DatosEmpleado> GetDoctoresPlantillaAsync(string nombreHospital)
        {
            string sql = "SP_GET_DOCTORES_PLANTILLA";
            DatosEmpleado datos = new DatosEmpleado();
            datos.EmpleadosHospital = new List<Empleado>();
            this.com.Parameters.AddWithValue("@nombreHospital", nombreHospital);
            SqlParameter pamSuma = new SqlParameter();
            pamSuma.ParameterName = "@suma";
            pamSuma.Value = 0;
            pamSuma.Direction = ParameterDirection.Output;
            this.com.Parameters.Add(pamSuma);
            SqlParameter pamMedia = new SqlParameter();
            pamMedia.ParameterName = "@media";
            pamMedia.Value = 0;
            pamMedia.Direction = ParameterDirection.Output;
            this.com.Parameters.Add(pamMedia);
            SqlParameter pamPersonas = new SqlParameter();
            pamPersonas.ParameterName = "@personas";
            pamPersonas.Value = 0;
            pamPersonas.Direction = ParameterDirection.Output;
            this.com.Parameters.Add(pamPersonas);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string especialidad = this.reader["ESPECIALIDAD"].ToString();
                string salario = this.reader["SALARIO"].ToString();
                Empleado emp = new Empleado();
                emp.apellido = apellido;
                emp.especialidad = especialidad;
                emp.salario = int.Parse(salario);
                datos.EmpleadosHospital.Add(emp);
            }
            await this.reader.CloseAsync();
            datos.SumaSalarial = int.Parse(pamSuma.Value.ToString());
            datos.MediaSalarial = int.Parse(pamMedia.Value.ToString());
            datos.Personas = int.Parse(pamPersonas.Value.ToString());
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return datos;
        }
    }
}
