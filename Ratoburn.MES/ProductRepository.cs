using System;
using System.Data;
using System.Configuration;
using System.Threading.Tasks;
using MySqlConnector;
namespace Ratoburn.MES
{
    public class ProductRepository
    {
        public static DataTable Table()
        {
            var t=new DataTable();
            t.Columns.Add("PRODUCT_CD",typeof(string));
            t.Columns.Add("PRODUCT_NM",typeof(string));
            t.Columns.Add("SPEC",typeof(string));
            t.Columns.Add("UNIT_WEIGHT",typeof(decimal));
            t.Columns.Add("USE_YN",typeof(bool));
            return t;
        }
        MySqlConnection Connect()=>new MySqlConnection(ConfigurationManager.ConnectionStrings["MES_DB"].ConnectionString);
        public async Task<DataTable> Load(string search)
        {
            var t=Table();
            using(var c=Connect())
            {
                await c.OpenAsync();
                using(var cmd=new MySqlCommand("SELECT PRODUCT_CD,PRODUCT_NM,SPEC,UNIT_WEIGHT,USE_YN FROM TB_MST_PRODUCT WHERE PRODUCT_CD LIKE @q OR PRODUCT_NM LIKE @q ORDER BY PRODUCT_CD",c))
                {
                    cmd.Parameters.AddWithValue("@q","%"+(search??"")+"%");
                    using(var r=await cmd.ExecuteReaderAsync())
                    {
                        while(await r.ReadAsync())
                        {
                            t.Rows.Add(r.GetValue(0),r.GetValue(1),r.GetValue(2),r.GetValue(3),r.IsDBNull(4)?(object)DBNull.Value:r.GetBoolean(4));
                        }
                    }
                }
            }
            return t;
        }
        public async Task Save(DataTable t)
        {
            using(var c=Connect())
            {
                await c.OpenAsync();
                using(var tx=await c.BeginTransactionAsync())
                {
                    foreach(DataRow r in t.Rows)
                    {
                        using(var cmd=new MySqlCommand("INSERT INTO TB_MST_PRODUCT (PRODUCT_CD,PRODUCT_NM,SPEC,UNIT_WEIGHT,USE_YN) VALUES (@a,@b,@c,@d,@e) ON DUPLICATE KEY UPDATE PRODUCT_NM=@b,SPEC=@c,UNIT_WEIGHT=@d,USE_YN=@e",c,tx))
                        {
                            for(int i=0;i<5;i++)cmd.Parameters.AddWithValue("@"+"abcde"[i],r[i]);
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                    await tx.CommitAsync();
                }
            }
        }
    }
}
