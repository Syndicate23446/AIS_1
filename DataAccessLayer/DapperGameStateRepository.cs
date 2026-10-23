using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Выполняет операции с состояниями игры в базе данных с помощью Dapper.
    /// </summary>
    public class DapperGameStateRepository : IRepository<GameState>
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        /// <summary>
        /// Создаёт репозиторий состояний игры с общим соединением и транзакцией.
        /// </summary>
        /// <param name="connection">Открытое соединение типа <see cref="IDbConnection"/>.</param>
        /// <param name="transaction">Текущая транзакция типа <see cref="IDbTransaction"/>.</param>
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

        /// <summary>
        /// Добавляет состояние игры в базу данных в рамках текущей транзакции.
        /// </summary>
        /// <param name="entity">Добавляемое состояние игры типа <see cref="GameState"/>.</param>
        public void Add(GameState entity)
        {
            string script = $"INSERT INTO GameStates (Id, Gold, PrestigeLevel, RandomUnitCost) VALUES ('{entity.Id}', {entity.Gold}, {entity.PrestigeLevel}, {entity.RandomUnitCost})";

            UseScript(script);
        }

        /// <summary>
        /// Удаляет состояние игры по идентификатору в рамках текущей транзакции.
        /// </summary>
        /// <param name="Id">Идентификатор удаляемого состояния типа <see cref="Guid"/>.</param>
        public void Delete(Guid Id)
        {
            string script = $"DELETE FROM GameStates WHERE Id = '{Id}'";

            UseScript(script);
        }

        /// <summary>
        /// Получает все сохранённые состояния игры.
        /// </summary>
        /// <returns>Коллекция состояний игры типа <see cref="GameState"/>.</returns>
        public IEnumerable<GameState> ReadAll()
        {
            string script = "SELECT * FROM GameStates";

            return _connection.Query<GameState>(script, transaction: _transaction).ToList();
        }

        /// <summary>
        /// Находит состояние игры по идентификатору.
        /// </summary>
        /// <param name="Id">Идентификатор искомого состояния типа <see cref="Guid"/>.</param>
        /// <returns>
        /// Состояние игры типа <see cref="GameState"/> или <see langword="null"/>, если оно отсутствует.
        /// </returns>
        public GameState ReadById(Guid Id)
        {
            string script = $"SELECT * FROM GameStates WHERE Id = '{Id}'";

            return _connection.Query<GameState>(script, transaction: _transaction).FirstOrDefault();
        }

        /// <summary>
        /// Обновляет состояние игры в рамках текущей транзакции.
        /// </summary>
        /// <param name="entity">
        /// Состояние игры типа <see cref="GameState"/> с идентификатором и новыми значениями.
        /// </param>
        public void Update(GameState entity)
        {
            string script = $"UPDATE GameStates SET Gold = {entity.Gold}, PrestigeLevel = {entity.PrestigeLevel}, RandomUnitCost = {entity.RandomUnitCost} WHERE Id = '{entity.Id}'";

            UseScript(script);
        }
    }
}
