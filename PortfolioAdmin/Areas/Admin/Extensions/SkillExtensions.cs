using PortfolioAdmin.Data;

namespace PortfolioAdmin.Areas.Admin.Extensions
{
    public static class SkillExtensions
    {
        public static string GetCategoryBadgeClass(this SkillsTable skill)
        {
            if (skill.Category == null)
                return "bg-gray-100 text-gray-600";

            return skill.Category.Name switch
            {
                "Frontend" => "bg-blue-50 text-blue-700",
                "Backend" => "bg-purple-50 text-purple-700",
                "UI / UX Tasarım" => "bg-pink-50 text-pink-700",
                "DevOps" => "bg-orange-50 text-orange-700",

                // ✅ Yeni eklenenler
                "Masaüstü Uygulama Geliştirme" => "bg-indigo-50 text-indigo-700",
                "Veritabanı Yönetimi" => "bg-emerald-50 text-emerald-700",

                _ => "bg-gray-100 text-gray-600"
            };
        }

        public static string GetCategoryIcon(this SkillsTable skill)
        {
            if (skill.Category == null)
                return "extension";

            return skill.Category.Name switch
            {
                "Frontend" => "code",
                "Backend" => "dns",
                "UI / UX Tasarım" => "brush",
                "DevOps" => "settings",

                // ✅ Yeni eklenenler
                "Masaüstü Uygulama Geliştirme" => "desktop_windows",
                "Veritabanı Yönetimi" => "database",

                _ => "extension"
            };
        }
    }
}
