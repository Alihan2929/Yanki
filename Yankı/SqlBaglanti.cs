using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

namespace Yankı
{
    public class SqlBaglanti
    {
        private const string Anahtar = "YankiDB_Baglanti";

        // Her HTTP isteği kendi bağlantısını kullanır; istek bitince bağlantı otomatik kapatılır.
        // Bağlantı bilgisi Web.config içindeki "YankiDB" kaydından okunur.
        public static SqlConnection baglan
        {
            get
            {
                HttpContext istek = HttpContext.Current;
                SqlConnection baglanti = (SqlConnection)istek.Items[Anahtar];

                if (baglanti == null)
                {
                    baglanti = new SqlConnection(
                        System.Configuration.ConfigurationManager.ConnectionStrings["YankiDB"].ConnectionString);
                    istek.Items[Anahtar] = baglanti;
                    istek.DisposeOnPipelineCompleted(baglanti);
                }

                return baglanti;
            }
        }

        public static void BaglantiKontrol()
        {
            if (baglan.State == System.Data.ConnectionState.Closed ) {
                baglan.Open();
            
            }
            else
            {


            }

        }
    }
}