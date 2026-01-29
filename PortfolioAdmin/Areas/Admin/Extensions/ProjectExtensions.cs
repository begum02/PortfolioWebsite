using PortfolioAdmin.Data;

namespace PortfolioAdmin.Areas.Admin.Extensions
{
    public static class ProjectExtensions
    {
        // 🔹 ICON (DB → CATEGORY → DEFAULT)
        public static string GetIconByCategory(this ProjectsTable project)
        {
            // 1️⃣ Öncelik: DB'de kayıtlı icon varsa
            if (!string.IsNullOrWhiteSpace(project.ProjectIcon))
                return project.ProjectIcon;

            // 2️⃣ Fallback: Category bazlı icon
            if (project.Category == null)
                return "grid_view";

            return project.Category.Name switch
            {
                "Web Geliştirme" => "public",
                "Frontend" => "web",
                "Backend / API" => "dns",
                "Full Stack" => "layers",
                "Mobil Uygulama" => "smartphone",
                "Masaüstü Uygulama" => "desktop_windows",
                "Veri Tabanı" => "storage",
                "DevOps" => "settings",
                "UI / UX Tasarım" => "brush",
                "E-Ticaret" => "shopping_cart",
                "Yapay Zeka / Veri" => "smart_toy",
                _ => "grid_view"
            };
        }

        // 🔹 ICON COLOR (DB ICON → CATEGORY → DEFAULT)
        public static string GetIconColorClassByCategory(this ProjectsTable project)
        {


            // 2️⃣ Category bazlı renk
            if (project.Category == null)
                return "bg-gray-100 text-gray-600";

            return project.Category.Name switch
            {
                "Web Geliştirme" => "bg-sky-50 text-sky-600",
                "Frontend" => "bg-blue-50 text-blue-600",
                "Backend / API" => "bg-purple-50 text-purple-600",
                "Full Stack" => "bg-indigo-50 text-indigo-600",
                "Mobil Uygulama" => "bg-emerald-50 text-emerald-600",
                "Masaüstü Uygulama" => "bg-teal-50 text-teal-600",
                "Veri Tabanı" => "bg-amber-50 text-amber-600",
                "DevOps" => "bg-orange-50 text-orange-600",
                "UI / UX Tasarım" => "bg-pink-50 text-pink-600",
                "E-Ticaret" => "bg-green-50 text-green-600",
                "Yapay Zeka / Veri" => "bg-fuchsia-50 text-fuchsia-600",
                _ => "bg-gray-100 text-gray-600"
            };
        }
        public static string GetStatusTextTr(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return "-";

            return status.Trim().ToLowerInvariant() switch
            {
                "published" or "yayında"
                    => "Yayında",

                "in progress" or "devam ediyor"
                    => "Devam Ediyor",

                "completed" or "archived" or "arşivlendi"
                    => "Arşivlendi",

                "maintenance" or "bakımda"
                    => "Bakımda",

                _ => status // bilinmeyenleri olduğu gibi göster
            };

        }
    }
}
