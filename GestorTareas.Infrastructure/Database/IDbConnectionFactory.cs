using System.Data;

namespace GestorTareas.Infrastructure.Database
{
    public interface IDbConnectionFactory
    {
        public IDbConnection CreateConnection();
    }
}
