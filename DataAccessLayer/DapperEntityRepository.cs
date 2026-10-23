using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Выполняет операции с юнитами в базе данных с помощью Dapper.
    /// </summary>
    public class DapperEntityRepository : IRepository<Entity>
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        /// <summary>
        /// Создаёт репозиторий юнитов с общим соединением и транзакцией.
        /// </summary>
        /// <param name="connection">Открытое соединение типа <see cref="IDbConnection"/>.</param>
        /// <param name="transaction">Текущая транзакция типа <see cref="IDbTransaction"/>.</param>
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

        /// <summary>
        /// Добавляет юнита в базу данных в рамках текущей транзакции.
        /// </summary>
        /// <param name="entity">Добавляемый юнит типа <see cref="Entity"/>.</param>
        public void Add(Entity entity)
        {
            string script = $"INSERT INTO Entities (Id, Name, Race, Rank, Price, Level, BaseYield, IsPlayerUnit) VALUES ('{entity.Id}', N'{entity.Name}', {(int)entity.Race}, {(int)entity.Rank}, {entity.Price}, {entity.Level}, {entity.BaseYield}, {(entity.IsPlayerUnit ?  1 : 0)})";

            UseScript(script);
        }

        /// <summary>
        /// Удаляет юнита по идентификатору в рамках текущей транзакции.
        /// </summary>
        /// <param name="Id">Идентификатор удаляемого юнита типа <see cref="Guid"/>.</param>
        public void Delete(Guid Id) 
        {
            string script = $"DELETE FROM Entities WHERE Id = '{Id}'" ;

            UseScript(script);
        }

        /// <summary>
        /// Получает всех юнитов каталога и игрока из базы данных.
        /// </summary>
        /// <returns>Коллекция юнитов типа <see cref="Entity"/>.</returns>
        public IEnumerable<Entity> ReadAll()
        {
            string script = "SELECT * FROM Entities";

            return _connection.Query<Entity>(script, transaction: _transaction).ToList();
        }

        /// <summary>
        /// Находит юнита в базе данных по идентификатору.
        /// </summary>
        /// <param name="Id">Идентификатор искомого юнита типа <see cref="Guid"/>.</param>
        /// <returns>
        /// Юнит типа <see cref="Entity"/> или <see langword="null"/>, если он отсутствует.
        /// </returns>
        public Entity ReadById(Guid Id)
        {
            string script = $"SELECT * FROM Entities WHERE Id = '{Id}'";

            return _connection.Query<Entity>(script, transaction: _transaction).FirstOrDefault();
        }

        /// <summary>
        /// Обновляет данные юнита в рамках текущей транзакции.
        /// </summary>
        /// <param name="entity">
        /// Юнит типа <see cref="Entity"/> с идентификатором и новыми значениями.
        /// </param>
        public void Update(Entity entity)
        {
            string script = $"UPDATE Entities SET Name = N'{entity.Name}', Race = {(int)entity.Race}, Rank = {(int)entity.Rank}, Price = {entity.Price}, Level = {entity.Level}, BaseYield = {entity.BaseYield}, IsPlayerUnit = {(entity.IsPlayerUnit ? 1 : 0)} WHERE Id = '{entity.Id}'";

            UseScript(script);
        }
    }
}
