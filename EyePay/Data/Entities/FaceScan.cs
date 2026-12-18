using Pgvector;

namespace EyePay.Data.Entities
{
    public class FaceScan
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public Vector FaceData { get; set; } = null!;
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public string ModelVersion { get; set; } = "";
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

    }
}
