using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Model;

namespace DataAccessLayer
{
    public class DapperGameStateRepository : IRepository<GameState>
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        public DapperGameStateRepository(IDbConnection connection, IDbTransaction transaction)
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

        public void Add(GameState entity)
        {
            string script = $"INSERT INTO GameStates (Id, Gold, PrestigeLevel, RandomUnitCost) VALUES ('{entity.Id}', {entity.Gold}, {entity.PrestigeLevel}, {entity.RandomUnitCost})";

            UseScript(script);
        }

        public void Delete(Guid Id)
        {
            string script = $"DELETE FROM GameStates WHERE Id = '{Id}'";

            UseScript(script);
        }

        public IEnumerable<GameState> ReadAll()
        {
            string script = "SELECT * FROM GameStates";

            return _connection.Query<GameState>(script, transaction: _transaction).ToList();
        }

        public GameState ReadById(Guid Id)
        {
            string script = $"SELECT * FROM GameStates WHERE Id = '{Id}'";

            return _connection.Query<GameState>(script, transaction: _transaction).FirstOrDefault();
        }

        public void Update(GameState entity)
        {
            string script = $"UPDATE GameStates SET Gold = {entity.Gold}, PrestigeLevel = {entity.PrestigeLevel}, RandomUnitCost = {entity.RandomUnitCost} WHERE Id = '{entity.Id}'";

            UseScript(script);
        }
    }
}
