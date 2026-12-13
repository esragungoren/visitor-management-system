using System.ComponentModel.DataAnnotations;

namespace internshiproject.Models
{
    public class ActionLog
    {
        public int Id { get; set; }

        // İşlemi yapan kişi (şimdilik "admin" diyebiliriz)
        [StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        // Yapılan işlemin türü (Ekleme, Silme, Güncelleme)
        [StringLength(50)]
        public string ActionType { get; set; } = string.Empty;

        // İşlemin detayı (Kimi sildi, kimi güncelledi?)
        public string Details { get; set; } = string.Empty;

        // İşlemin yapıldığı tam tarih ve saat
        public DateTime ActionDate { get; set; } = DateTime.Now;
    }
}