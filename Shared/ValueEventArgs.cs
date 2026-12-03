using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Передаёт одно значение обработчикам события.
    /// </summary>
    /// <typeparam name="T">Тип данных события.</typeparam>
    public class ValueEventArgs<T> : EventArgs
    {
        /// <summary>
        /// Данные, переданные источником события.
        /// </summary>
        public T Value { get; }
        /// <summary>
        /// Создаёт аргументы с указанным значением.
        /// </summary>
        /// <param name="value">Данные для обработчиков события.</param>
        public ValueEventArgs(T value) 
        {
            Value = value;
        }
    }
}
