using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QuickNotes.Models;

namespace QuickNotes.Services
{
    /// <summary>
    /// Implementación simple en memoria (no persiste al cerrar la app).
    /// Perfecta para la presentación inicial sin complejidad.
    /// </summary>
    public class InMemoryNoteService : INoteService
    {
        // Lista "estática" compartida por toda la app mientras está en ejecución.
        private static readonly List<Note> _notes = new()
        {
            new Note { Title = "Bienvenido a QuickNotes", Content = "Edita o elimina esta nota de ejemplo.", IsPinned = true },
            new Note { Title = "Ideas", Content = "• Probar tema oscuro\n• Hacer tarjeta con sombra\n• Agregar búsqueda" },
        };

        public Task<IEnumerable<Note>> GetAllAsync(string? query = null)
        {
            IEnumerable<Note> result = _notes
                .OrderByDescending(n => n.IsPinned)     // destacadas arriba
                .ThenByDescending(n => n.UpdatedAt);    // luego las más recientes

            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim().ToLowerInvariant();
                result = result.Where(n =>
                    (n.Title?.ToLowerInvariant().Contains(q) ?? false) ||
                    (n.Content?.ToLowerInvariant().Contains(q) ?? false));
            }

            return Task.FromResult(result);
        }

        public Task<Note> AddAsync(Note note)
        {
            note.Id = Guid.NewGuid();
            note.CreatedAt = DateTime.Now;
            note.UpdatedAt = note.CreatedAt;
            _notes.Insert(0, note); // insertamos arriba
            return Task.FromResult(note);
        }

        public Task UpdateAsync(Note note)
        {
            var idx = _notes.FindIndex(n => n.Id == note.Id);
            if (idx >= 0)
            {
                note.UpdatedAt = DateTime.Now;
                _notes[idx] = note;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id)
        {
            var existing = _notes.FirstOrDefault(n => n.Id == id);
            if (existing is not null)
            {
                _notes.Remove(existing);
            }
            return Task.CompletedTask;
        }
    }
}
