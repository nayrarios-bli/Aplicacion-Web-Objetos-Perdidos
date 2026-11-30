using ObjetosPerdidosUCB.Core.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ObjetosPerdidosUCB.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUsuarioRepository UsuarioRepository { get; }
        IReclamoRepository ReclamoRepository { get; }
        IObjetoRepository ObjetoRepository { get; }
        ICategoriaRepository CategoriaRepository { get; }
        ILugarAlmacenamientoRepository LugarAlmacenamientoRepository { get; }
        ISecurityRepository SecurityRepository { get; }
        void SaveChanges();
        Task SaveChangesAsync();

        ///Dapper
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();

        IDbConnection? GetDbConnection();
        IDbTransaction? GetDbTransaction();

    }
}
