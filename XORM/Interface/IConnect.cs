using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace XORM.Interface
{
    public interface IConnect
    {
        void Dispose();
        void Open_Connection();
        void Close_Connection();
        void Sql_Query(string SQL_Query_Text);
        DataTable Get_Table();
        int NonExec_Query();
        void ExecuteReader();
        string ExecuteScalar();
        void Add_Param(string parameterno, object parameter);
        bool Is_Connect();
        List<T> Get_List<T>();
        T Get_FirstorDefault<T>();
        void BeginTransaction();
        void CommitTransaction();
        void RollbackTransaction();
        /// Async Methot
       Task OpenAsync_Connection();
       Task<DataTable> Get_TableAsync();
       Task<int> NonExec_QueryAsync();
       Task ExecuteReaderAsync();
       
    }
}
