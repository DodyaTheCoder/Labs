using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AISLaba2._01
{
    public interface IRepository<T> where T : Idomain
    {
        /// <summary>
        /// Возвращает строку таблицы по айди
        /// </summary>
        /// <param name="id">Айди строки таблицы</param>
        /// <returns>Сущность строки таблицы</returns>
        T Get(int id);

        /// <summary>
        /// Изменяет строку таблицы
        /// </summary>
        /// <param name="entity">Новая строка таблицы</param>
        void Insert(T entity);

        /// <summary>
        /// Очищает строку таблицы с переданным айди
        /// </summary>
        /// <param name="id">Айди очищаемой строки</param>
        void Clear(int id);

        /// <summary>
        /// Обновляет строчку таблицы
        /// </summary>
        /// <param name="Entity">Данные для обновления</param>
        void Update(T Entity);
    }
}
