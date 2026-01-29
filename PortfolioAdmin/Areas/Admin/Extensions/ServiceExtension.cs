using PortfolioAdmin.Data;
using static System.Net.Mime.MediaTypeNames;

namespace PortfolioAdmin.Areas.Admin.Extensions
{
    public static class ServiceExtension
    {
        public static string GetIcon(this ServicesTable service)
        {
            var name = Normalize(service?.Name ?? "");

            if ((name.Contains("ui") && name.Contains("ux")) || name.Contains("tasarim") || name.Contains("design"))
                return "palette";

            if (name.Contains("web") || name.Contains("frontend") || name.Contains("fullstack"))
                return "code";

            if (name.Contains("mobil") || name.Contains("mobile") || name.Contains("android") || name.Contains("ios"))
                return "smartphone";

            if (name.Contains("backend") || name.Contains("api") || name.Contains("sunucu"))
                return "dns";

            if (name.Contains("yapay zeka") || name.Contains("ai") || name.Contains("makine"))
                return "psychology";

            if (name.Contains("veri") || name.Contains("analiz") || name.Contains("data"))
                return "bar_chart";

            if (name.Contains("guvenlik") || name.Contains("yetkilendirme") || name.Contains("kimlik"))
                return "security";

            if (name.Contains("blokzincir") || name.Contains("blockchain"))
                return "hub";

            if (name.Contains("devops") || name.Contains("bulut") || name.Contains("docker"))
                return "cloud";

            if (name.Contains("erisebilir") || name.Contains("engel"))
                return "accessibility";

            if (name.Contains("akademik") || name.Contains("ar-ge") || name.Contains("arastirma"))
                return "science";

            return "build";
        }

        public static string GetIconBgClass(this ServicesTable service)
        {
            var name = Normalize(service?.Name ?? "");

            if ((name.Contains("ui") && name.Contains("ux")) || name.Contains("tasarim") || name.Contains("design"))
                return "bg-blue-50 dark:bg-blue-900/20";

            if (name.Contains("web") || name.Contains("frontend") || name.Contains("fullstack"))
                return "bg-purple-50 dark:bg-purple-900/20";

            if (name.Contains("mobil") || name.Contains("mobile") || name.Contains("android") || name.Contains("ios"))
                return "bg-orange-50 dark:bg-orange-900/20";

            if (name.Contains("backend") || name.Contains("api") || name.Contains("sunucu"))
                return "bg-slate-50 dark:bg-slate-900/20";

            if (name.Contains("yapay zeka") || name.Contains("ai") || name.Contains("makine"))
                return "bg-pink-50 dark:bg-pink-900/20";

            if (name.Contains("veri") || name.Contains("analiz") || name.Contains("data"))
                return "bg-emerald-50 dark:bg-emerald-900/20";

            if (name.Contains("guvenlik") || name.Contains("yetkilendirme") || name.Contains("kimlik"))
                return "bg-red-50 dark:bg-red-900/20";

            if (name.Contains("blokzincir") || name.Contains("blockchain"))
                return "bg-yellow-50 dark:bg-yellow-900/20";

            if (name.Contains("devops") || name.Contains("bulut") || name.Contains("docker"))
                return "bg-cyan-50 dark:bg-cyan-900/20";

            if (name.Contains("erisebilir") || name.Contains("engel"))
                return "bg-lime-50 dark:bg-lime-900/20";

            if (name.Contains("akademik") || name.Contains("ar-ge") || name.Contains("arastirma"))
                return "bg-indigo-50 dark:bg-indigo-900/20";

            return "bg-gray-100 dark:bg-gray-800";
        }

        public static string GetIconTextClass(this ServicesTable service)
        {
            var name = Normalize(service?.Name ?? "");

            if ((name.Contains("ui") && name.Contains("ux")) || name.Contains("tasarim") || name.Contains("design"))
                return "text-blue-600 dark:text-blue-400";

            if (name.Contains("web") || name.Contains("frontend") || name.Contains("fullstack"))
                return "text-purple-600 dark:text-purple-400";

            if (name.Contains("mobil") || name.Contains("mobile") || name.Contains("android") || name.Contains("ios"))
                return "text-orange-600 dark:text-orange-400";

            if (name.Contains("backend") || name.Contains("api") || name.Contains("sunucu"))
                return "text-slate-600 dark:text-slate-400";

            if (name.Contains("yapay zeka") || name.Contains("ai") || name.Contains("makine"))
                return "text-pink-600 dark:text-pink-400";

            if (name.Contains("veri") || name.Contains("analiz") || name.Contains("data"))
                return "text-emerald-600 dark:text-emerald-400";

            if (name.Contains("guvenlik") || name.Contains("yetkilendirme") || name.Contains("kimlik"))
                return "text-red-600 dark:text-red-400";

            if (name.Contains("blokzincir") || name.Contains("blockchain"))
                return "text-yellow-700 dark:text-yellow-400";

            if (name.Contains("devops") || name.Contains("bulut") || name.Contains("docker"))
                return "text-cyan-600 dark:text-cyan-400";

            if (name.Contains("erisebilir") || name.Contains("engel"))
                return "text-lime-700 dark:text-lime-400";

            if (name.Contains("akademik") || name.Contains("ar-ge") || name.Contains("arastirma"))
                return "text-indigo-600 dark:text-indigo-400";

            return "text-gray-500 dark:text-gray-400";
        }

        // ================= NORMALIZE =================
        private static string Normalize(string text)
        {
            return (text ?? "")
                .ToLowerInvariant()
                .Replace("ı", "i")
                .Replace("ğ", "g")
                .Replace("ü", "u")
                .Replace("ş", "s")
                .Replace("ö", "o")
                .Replace("ç", "c");
        }
    }
}
