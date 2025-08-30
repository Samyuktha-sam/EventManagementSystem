using Cin7.Data;
using System.Data.SqlClient;

namespace Cin7.Eventz.Business
{
    public abstract class AbstractService<T>
    {
        public static Database GetDatabase(int CommandTimeout = 60)
        {
            return new Database((DatabaseServers)Config.Read<int>(Config.Keys.DatabaseServer), Config.GetActiveConnectionString(), CommandTimeout);
        }

        /// <summary>
        /// Executes the 'Delete' stored procedure to update that IsDeleted  attribute  as 1 ,from the specified table in the database
        /// based on the provided ID.       
        /// </summary>
        /// <typeparam name="T">The type of the table entity.</typeparam>
        /// <param name="Id">The unique identifier of the record to be deleted.</param>
        /// <returns>An integer representing the number of rows affected by the delete operation.</returns>
        /// <summary>
        public static int Delete(int Id)
        {
            using (Database Database = GetDatabase())
            {
               return Database.ExecuteProcNonQuery("Delete", new SqlParameter("@TableName", typeof(T).Name.Pluralize()), new SqlParameter("@Id", Id));
            }
        }
    }
}