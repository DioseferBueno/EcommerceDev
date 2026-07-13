namespace EcommerceDev.Core.Entities
{
    // classe abstrata que irá conter os dados reutilizaveis pelas nossas entidades
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        public DateTime? UpdatedAt { get; set; }
    }
}
