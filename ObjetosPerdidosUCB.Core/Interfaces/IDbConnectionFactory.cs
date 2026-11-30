using System.Data;

namespace ObjetosPerdidosUCB.Core.Interfaces
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
