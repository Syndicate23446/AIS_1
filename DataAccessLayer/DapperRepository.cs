using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Data.SqlClient;
using Dapper;
using Model;

namespace DataAccessLayer
{
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private readonly string _connectionString;
        private readonly string _table;
        private readonly PropertyInfo[] _properties;

        public DapperRepository(string connectionString)
        {
            _connectionString = connectionString;
            _table = typeof(T).Name == "Entity" ? "Entities" : typeof(T).Name + "s";
            _properties = typeof(T).GetProperties().Where(p =>  p.Name != "Yield").ToArray();
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        public void Add(T entity) 
        {
            var columns = string.Join(", ", _properties.Select(p => p.Name));
            var values = string.Join(", ", _properties.Select(p => "@" +  p.Name));
            var sql = $"INSERT INTO {_table} ({columns}) VALUES ({values})";

            using (var db = CreateConnection()) { db.Execute(sql, entity); }
        }

        public void Delete(Guid id) 
        {
            var sql = $"DELETE FROM {_table} WHERE Id = @Id";
            using (var db = CreateConnection()) { db.Execute(sql, new {Id = id});}
        }

        public IEnumerable<T> ReadAll() 
        {
            var sql = $"SELECT FROM {_table} WHERE Id = @Id";
            using (var db = CreateConnection()) { return db.Query<T>(sql); }
        }

        public T ReadById(Guid id) 
        {
            var sql = $"SELECT * FROM {_table} WHERE id = @id";
            using (var db = CreateConnection()) { return db.QueryFirstOrDefault<T>(sql, new { Id = id }); }
        }

        public void Update(T entity) 
        {
            var setClause = string.Join(", ", _properties.Where(p => p.Name != "Id").Select(p => $"{p.Name} = @{p.Name}"));
            var sql = $"UPDATE {_table} SET {setClause} WHERE Id = @Id";
            using (var db = CreateConnection()) { db.Execute(sql, entity); }
        }
    }
}