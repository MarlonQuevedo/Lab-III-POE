using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using RepoDb;
using RepoDb.DbSettings;
using RepoDb.DbHelpers;
using RepoDb.StatementBuilders;

namespace InventarioApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Configurar RepoDb para System.Data.SqlClient.SqlConnection
            var dbSetting = new SqlServerDbSetting();

            DbSettingMapper.Add<SqlConnection>(dbSetting, true);
            DbHelperMapper.Add<SqlConnection>(new SqlServerDbHelper(), true);
            StatementBuilderMapper.Add<SqlConnection>(new SqlServerStatementBuilder(dbSetting), true);

            // (Opcional, pero no estorba)
            GlobalConfiguration.Setup().UseSqlServer();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
