using ExpenseManagement.Core;
using ExpenseManagement.Data.ProcedureModels;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseManagement.Data.Repositories.ProcedureCalls
{
    public partial class DbAccess
    {
        public BaseResponseWithCount<List<selectProcExpenseResult>> selectProcExpense(ProcExpense Params)
        {
            BaseResponseWithCount<List<selectProcExpenseResult>> response = new BaseResponseWithCount<List<selectProcExpenseResult>>();
            try
            {
                using (SqlConnection con = new SqlConnection(DefaultConfigurations.StaticConfiguration.GetConnectionString("DefaultConnection")))
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = "ProcExpense";
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        foreach (PropertyInfo prop in Params.GetType().GetProperties())
                        {
                            if (prop.GetValue(Params) == null)
                                continue;
                            cmd.Parameters.AddWithValue(prop.Name, prop.GetValue(Params));

                        }
                        con.Open();
                        DataSet ds = new DataSet();
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        sda.Fill(ds);

                        var recordTable = ds.Tables[0].Rows[0];
                        response.TotalRecord = Convert.ToInt32(recordTable["TotalRecord"]);
                        response.FilterRecord = Convert.ToInt32(recordTable["FilterRecord"]);

                        foreach (DataRow row in ds.Tables[1].Rows)
                        {
                            object rt = Activator.CreateInstance(typeof(selectProcExpenseResult));
                            foreach (PropertyInfo prop in rt.GetType().GetProperties())
                            {
                                var obj = row[prop.Name];
                                if (obj != DBNull.Value)
                                {
                                    prop.SetValue(rt, obj);
                                }
                            }
                            if (response.Data == null)
                                response.Data = new List<selectProcExpenseResult>();
                            response.Data.Add(rt as selectProcExpenseResult);

                        }
                        con.Close();
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                return response;
            }
        }
    }
}
