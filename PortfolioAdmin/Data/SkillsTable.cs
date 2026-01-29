using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioAdmin.Data
{
    public class SkillsTable
    {
        public int Id { get; set; }

        public required string Name { get; set; }        // React Native


        public int CategoryId { get; set; }
        public SkillCategoriesTable? Category { get; set; } // Navigation property 

        // ✅ Sistem hesaplar – DB’ye yazılmaz
        [NotMapped]
        public string ProficiencyLevel =>
            ProficiencyPercent < 40 ? "Başlangıç" :
            ProficiencyPercent < 70 ? "Orta Seviye" :
            ProficiencyPercent < 90 ? "İleri Seviye" :
                                      "Uzman";
        public int ProficiencyPercent { get; set; }  // 0–100

        public string? Icon { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
