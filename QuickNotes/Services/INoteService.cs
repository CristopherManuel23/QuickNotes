using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using QuickNotes.Models;

namespace QuickNotes.Services
{
    /// <summary>
    /// Contrato de persistencia para notas.
    /// Permite intercambiar fácilmente InMemory por SQLite sin tocar la UI.
    /// </summary>
    public interface INoteService
    {
        /// <summary>Obtiene todas las notas. Si 'query' tiene valor, filtra por título/contenido.</summary>
        Task<IEnumerable<Note>> GetAllAsync(string? query = null);

        /// <summary>Agrega una nueva nota y la devuelve (con Id asignado).</summary>
        Task<Note> AddAsync(Note note);

        /// <summary>Actualiza una nota existente.</summary>
        Task UpdateAsync(Note note);

        /// <summary>Elimina una nota por Id.</summary>
        Task DeleteAsync(Guid id);
    }
}
