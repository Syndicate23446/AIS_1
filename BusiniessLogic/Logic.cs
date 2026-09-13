using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Model;

namespace BusinessLogic
{
    public class ParameterDescriptor
    {
        public string Name { get; set; }
        public string TypeName { get; set; }
        public string DisplayName { get; set; }
    }

    public class PropertyDescriptor
    {
        public string Name { get; set; }
        public string TypeName { get; set; }
        public string CurrentValue { get; set; }
        public string DisplayName { get; set; }
    }

    public class EntityTypeDescriptor
    {
        public string TypeName { get; set; }
        public List<ParameterDescriptor> ConstructorParameters { get; set; }
        public List<PropertyDescriptor> Properties { get; set; }
    }
    public class Logic
    {
        private object ConvertStringToType(string input, Type targetType)

        {
            try
            {
                if (targetType.IsEnum)
                    return Enum.Parse(targetType, input, ignoreCase: true);
                if (targetType == typeof(int))
                    return int.Parse(input);
                if (targetType == typeof(double))
                    return double.Parse(input);
                if (targetType == typeof(decimal))
                    return decimal.Parse(input);
                if (targetType == typeof(string))
                    return input;
                return Convert.ChangeType(input, targetType);
            }
            catch
            {
                return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
            }
        }
        private readonly List<Entity> _entities = new List<Entity>();

        public bool CreateEntityFromStrings(string typeName, string[] stringArgs, out string info)
        {
            info = string.Empty;
            var type = GetAllEntityTypes().FirstOrDefault(t => t.Name == typeName);
            if (type == null)
                throw new ArgumentException($"Тип {typeName} не найден");

            var ctor = type.GetConstructors()
                .OrderByDescending(c => c.GetParameters().Length)
                .FirstOrDefault();
            if (ctor == null)
                throw new InvalidOperationException($"У типа {typeName} нет публичного конструктора");

            var parameters = ctor.GetParameters();
            if (parameters.Length != stringArgs.Length)
                throw new ArgumentException($"Неверное количество аргументов: ожидается {parameters.Length}, получено {stringArgs.Length}");

            var args = new object[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                args[i] = ConvertStringToType(stringArgs[i], parameters[i].ParameterType);
            }

            var entity = (Entity)ctor.Invoke(args);
            _entities.Add(entity);
            info = entity.Info();
            return true;
        }

        private void AddEntity(Entity entity) 
        {
            if (!_entities.Contains(entity)) 
            {
                _entities.Add(entity);
            }
        }

        public Entity GetEntity(int index) 
        {
            if (index < 0 || index >= _entities.Count) 
            {
                return null;
            }
            return _entities[index];
        }

        public bool RemoveEntity(int index) 
        {
            if (index < 0 || index >= _entities.Count) 
            {
                return false;
            }
            _entities.RemoveAt(index);
            return true;
        }

        public bool UpdateEntityFromStrings(int index, Dictionary<string, string> stringValues)
        {
            var entity = GetEntity(index);
            if (entity == null) return false;

            var type = entity.GetType();
            foreach (var kvp in stringValues)
            {
                var prop = type.GetProperty(kvp.Key, BindingFlags.Public | BindingFlags.Instance);
                if (prop != null && prop.CanWrite)
                {
                    var value = ConvertStringToType(kvp.Value, prop.PropertyType);
                    prop.SetValue(entity, value);
                }
            }
            return true;
        }

        public List<string> GetAvailableEntityTypeNames()
        {
            return GetAllEntityTypes().Select(t => t.Name).ToList();
        }

        public string GetEntityInfo(int index)
        {
            var entity = GetEntity(index);
            return entity?.Info() ?? "Сущность не найдена";
        }

        public List<string> GetAllEntityInfos()
        {
            return _entities.Select(e => e.Info()).ToList();
        }

        public List<Type> GetAllEntityTypes()
        {
            return typeof(Entity).Assembly
                .GetTypes()
                .Where(t => t.IsSubclassOf(typeof(Entity)) && !t.IsAbstract)
                .ToList();
        }

        private List<Entity> GetAllEntities() 
        {
            return _entities;
        }

        public List<Entity> GetEntitiesByType(Type type) 
        {
            return _entities.Where(e => e.GetType() == type).ToList();
        }

        public List<Entity> SortByName(List<Entity> entityList = null)
        {
            List<Entity> list;
            if (entityList != null)
            {
                list = entityList;
            }
            else
            {
                list = _entities;
            }
            return list.OrderBy(e => e.Name).ToList();
        }

        public EntityTypeDescriptor GetEntityTypeDescriptor(string typeName)
        {
            var type = GetAllEntityTypes().FirstOrDefault(t => t.Name == typeName);
            if (type == null) return null;

            var ctor = type.GetConstructors()
                .OrderByDescending(c => c.GetParameters().Length)
                .FirstOrDefault();

            return new EntityTypeDescriptor
            {
                TypeName = type.Name,
                ConstructorParameters = ctor?.GetParameters().Select(p => 
                    {
                        var attr = p.GetCustomAttribute<DisplayNameAttribute>();
                        return new ParameterDescriptor
                            {
                                Name = p.Name,
                                TypeName = p.ParameterType.FullName,
                                DisplayName = attr?.Name ?? p.Name
                            };
                    }).ToList() ?? new List<ParameterDescriptor>(),
                Properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanWrite)
                    .Select(p => new PropertyDescriptor { Name = p.Name, TypeName = p.PropertyType.FullName })
                    .ToList()
            };
        }

        public List<PropertyDescriptor> GetEntityProperties(int index)
        {
            var entity = GetEntity(index);
            if (entity == null) return null;

            return entity.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .Select(p =>
            {
                var attr = p.GetCustomAttribute<DisplayNameAttribute>();
                return new PropertyDescriptor
                {
                    Name = p.Name,
                    TypeName = p.PropertyType.FullName,
                    CurrentValue = p.GetValue(entity)?.ToString() ?? "null",
                    DisplayName = attr?.Name ?? p.Name
                };
            }).ToList();
        }

        public List<string> GetEntityMethodNames(int index)
        {
            var entity = GetEntity(index);
            if (entity == null) return new List<string>();

            var type = entity.GetType();
            return type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                       .Where(m => !m.IsSpecialName)
                       .Select(m => m.Name)
                       .Distinct()
                       .ToList();
        }

        public string ExecuteFunction(int index, string methodName)
        {
            var entity = GetEntity(index);
            if (entity == null) return "Сущность не найдена";

            var method = entity.GetType().GetMethod(methodName);
            if (method == null) return $"Метод '{methodName}' не найден у типа {entity.GetType().Name}";

            return method.Invoke(entity, null)?.ToString();
        }
    }
}