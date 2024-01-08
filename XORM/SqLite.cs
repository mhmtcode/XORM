using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using XORM.Interface;
using XORM.Method;
namespace XORM
{
    public class SqLite : IConnect
    {
        private SQLiteConnection _Connection;
        private SQLiteDataAdapter _DataAdapter;
        private SQLiteDataReader _DataReader;
        public SQLiteCommand _SqlCommand;
        private DataTable _DataTable;
        private SQLiteTransaction _SqlTransaction;
        private readonly string _ConnectString;
        public XormCrypt XormCrypt;
        public SqLite(string connectString,string Key=null)
        {
            _ConnectString = connectString;
            _Connection = new SQLiteConnection(_ConnectString);
            if (!string.IsNullOrEmpty(Key)&& Key.Length==32)
            {                
               XormCrypt = new XormCrypt(Key);
            }
        }

        public void Add_Param(string parameterno, object parameter)
        {
            _SqlCommand.Parameters.AddWithValue(parameterno, parameter);
        }

        public void Close_Connection()
        {
            _Connection.Close();
        }

        public void Dispose()
        {
            if (_Connection != null)
            {
                _Connection.Dispose();
                _Connection = null;
            }
            if (_DataAdapter != null)
            {
                _DataAdapter.Dispose();
                _DataAdapter = null;
            }
            if (_DataReader != null)
            {
                _DataReader.Dispose();
                _DataReader = null;
            }
            if (_SqlCommand != null)
            {
                _SqlCommand.Dispose();
                _SqlCommand = null;
            }
            if (_DataTable != null)
            {
                _DataTable.Dispose();
                _DataTable = null;
            }
            GC.SuppressFinalize(this);
        }

        public List<T> Get_List<T>()
        {
            return ConvertDataTable.ConvertToList<T>(Get_Table());
        }

        public T Get_FirstorDefault<T>()
        {
          return (T) ConvertDataTable.ConvertToList<T>(Get_Table()).FirstOrDefault();
        }
        public DataTable Get_Table()
        {
            _DataAdapter = new SQLiteDataAdapter(_SqlCommand);
            _DataTable = new DataTable();
            _DataAdapter.Fill(_DataTable);
            return _DataTable;
        }

        public bool Is_Connect()
        {
            bool success;
            if (_Connection.State == ConnectionState.Open)
            {
                success = true;
            }
            else
            {
                success = false;
            }
            return success;
        }

        public int NonExec_Query()
        {
            return _SqlCommand.ExecuteNonQuery();
        }
        public void Open_Connection()
        {
            _Connection.Open();
        }
        public void Sql_Query(string SQL_Query_Text)
        {
            _SqlCommand = new SQLiteCommand(SQL_Query_Text, _Connection);
        }

        public async Task OpenAsync_Connection()
        {
            await _Connection.OpenAsync();
        }

        public async Task<DataTable> Get_TableAsync()
        {
            var dt = new DataTable();
            var reader = await _SqlCommand.ExecuteReaderAsync();
            dt.Load(reader);
            return dt;
        }

        public async Task<int> NonExec_QueryAsync()
        {
            return await _SqlCommand.ExecuteNonQueryAsync();
        }

        public void ExecuteReader()
        {
            _SqlCommand.ExecuteReader();
        }

        public async Task ExecuteReaderAsync()
        {
            await _SqlCommand.ExecuteReaderAsync();
        }

        public string ExecuteScalar()
        {
            return _SqlCommand.ExecuteScalar().ToString();
        }

        public void BeginTransaction()
        {
            _SqlTransaction = null;
            _SqlTransaction =_Connection.BeginTransaction(); //SQL bağlantımız için Transaction işlemini başlatıyoruz
        }

        public void CommitTransaction()
        {
           _SqlTransaction.Commit();
        }

       public void RollbackTransaction()
        {
           _SqlTransaction.Rollback();
        }
    }
}
