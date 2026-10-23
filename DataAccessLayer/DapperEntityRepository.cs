using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Model;

namespace DataAccessLayer
{
    public class DapperEntityRepository : IRepository<Entity>
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        public DapperEntityRepository(IDbConnection connection, IDbTransaction transaction) 
        {
            this._connection = connection;
            this._transaction = transaction;
        }

        private void UseScript(string script)
        {
            if (!string.IsNullOrEmpty(script))
            {
                _connection.Execute(script, transaction: _transaction);
            }
        }

        public void Add(Entity entity)
        {
            string script = $"INSERT INTO Entities (Id, Name, Race, Rank, Price, Level, BaseYield, IsPlayerUnit) VALUES ('{entity.Id}', N'{entity.Name}', {(int)entity.Race}, {(int)entity.Rank}, {entity.Price}, {entity.Level}, {entity.BaseYield}, {(entity.IsPlayerUnit ?  1 : 0)})";

            UseScript(script);
        }

        public void Delete(Guid Id) 
        {
            string script = $"DELETE FROM Entities WHERE Id = '{Id}'" ;

            UseScript(script);
        }

        public IEnumerable<Entity> ReadAll()
        {
            string script = "SELECT * FROM Entities";

            return _connection.Query<Entity>(script, transaction: _transaction).ToList();
        }

        public Entity ReadById(Guid Id)
        {
            string script = $"SELECT * FROM Entities WHERE Id = '{Id}'";

            return _connection.Query<Entity>(script, transaction: _transaction).FirstOrDefault();
        }

        public void Update(Entity entity)
        {
            string script = $"UPDATE Entities SET Name = N'{entity.Name}', Race = {(int)entity.Race}, Rank = {(int)entity.Rank}, Price = {entity.Price}, Level = {entity.Level}, BaseYield = {entity.BaseYield}, IsPlayerUnit = {(entity.IsPlayerUnit ? 1 : 0)} WHERE Id = '{entity.Id}'";

            UseScript(script);
        }
    }
}
