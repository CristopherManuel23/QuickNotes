using System;

namespace QuickNotes.Models
{
    /// <summary>
    /// Representa una nota simple dentro de la app.
    /// Solo contiene datos (POCO), sin lógica de UI.
    /// </summary>
    public class Note
    {
        /// <summary>Identificador único de la nota.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Título de la nota (recomendado requerido).</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Contenido libre (opcional, puede estar vacío).</summary>
        public string? Content { get; set; }

        /// <summary>Indica si la nota está destacada (anclada/pinned).</summary>
        public bool IsPinned { get; set; }

        /// <summary>Fecha de creación (para ordenar o mostrar).</summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>Fecha de última actualización.</summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
