using System;

namespace PortfolioAdmin.Areas.Admin.Extensions
{
    public static class DashboardExtensions
    {
        // Aktivite türüne göre Material Symbol icon adı
        public static string GetIconBy(string? type)
        {
            if (string.IsNullOrWhiteSpace(type)) return "info";

            return type.Trim().ToLowerInvariant() switch
            {
                "project" or "proje" => "folder",
                "skill" or "yetenek" => "psychology",
                "experience" or "deneyim" => "work",
                "message" or "mesaj" => "mail",
                "contact" or "iletişim" => "contact_mail",
                "education" or "eğitim" => "school",
                "certificate" or "sertifika" => "workspace_premium",
                "blog" or "post" => "article",
                "setting" or "ayar" => "settings",
                "login" or "auth" => "login",
                _ => "bolt"
            };
        }

        // Aktivite türüne göre arka plan/ikon rengi (Tailwind class)
        public static string GetIconColorClassBy(string? type)
        {
            if (string.IsNullOrWhiteSpace(type))
                return "bg-gray-50 text-gray-800  ring-gray-700";

            return type.Trim().ToLowerInvariant() switch
            {
                "project" or "proje"
                    => "bg-blue-50 text-blue-800 ring-blue-700",

                "skill" or "yetenek"
                    => "bg-purple-50 text-purple-800 ring-1 ring-purple-700",

                "experience" or "deneyim"
                    => "bg-amber-50 text-amber-800  ring-amber-700",

                "message" or "mesaj"
                    => "bg-emerald-50 text-emerald-800  ring-emerald-700",

                "contact" or "iletişim"
                    => "bg-cyan-50 text-cyan-800  ring-cyan-700",

                "education" or "eğitim"
                    => "bg-indigo-50 text-indigo-800  ring-indigo-700",

                "certificate" or "sertifika"
                    => "bg-fuchsia-50 text-fuchsia-800  ring-fuchsia-700",

                "blog" or "post"
                    => "bg-slate-50 text-slate-800 ring-1 ring-slate-700",

                "setting" or "ayar"
                    => "bg-zinc-50 text-zinc-800  ring-zinc-700",

                "login" or "auth"
                    => "bg-teal-50 text-teal-800 ring-1 ring-teal-700",

                _ => "bg-gray-50 text-gray-800 ring-1 ring-gray-700"
            };
        }

        // GENEL: Dashboard/Aktivite için status badge class'ı
        // (completed/pending/unread/error vb.)
        public static string GetStatusBadgeClassBy(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return "bg-gray-50 text-gray-800 ring-1 ring-gray-700";

            return status.Trim().ToLowerInvariant() switch
            {
                "completed" or "done" or "tamamlandı"
                    => "bg-emerald-50 text-emerald-800  ring-emerald-700",

                "pending" or "beklemede"
                    => "bg-amber-50 text-amber-900  ring-amber-700",

                "in progress" or "ongoing" or "devam ediyor"
                    => "bg-blue-50 text-blue-800  ring-blue-700",

                "failed" or "error" or "hata"
                    => "bg-red-50 text-red-800  ring-red-700",

                "unread" or "okunmadı"
                    => "bg-slate-50 text-slate-900 ring-slate-700",

                "read" or "okundu"
                    => "bg-gray-50 text-gray-800 ring-gray-700",

                _ => "bg-gray-50 text-gray-800  ring-gray-700"
            };
        }

        // PROJE: Projeler tablosundaki eski renklerle birebir status badge class'ı
        // Published -> green-50/green-700, In Progress -> amber-50/amber-700, Maintenance -> sky-50/sky-700
        public static string GetProjectStatusBadgeClassBy(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return "bg-gray-50 text-gray-700";

            return status.Trim().ToLowerInvariant() switch
            {
                "published" or "yayınlandı"
                    => "bg-green-50 text-green-700",

                "in progress" or "devam ediyor"
                    => "bg-amber-50 text-amber-700",

                "maintenance" or "bakımda"
                    => "bg-sky-50 text-sky-700",

                "draft" or "taslak"
                    => "bg-gray-50 text-gray-700",

                _ => "bg-gray-50 text-gray-700"
            };
        }

        // Status'u Türkçe göstermek için (UI text)
        public static string GetStatusTextTr(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return "-";

            var s = status.Trim().ToLowerInvariant();

            return s switch
            {
                // Genel
                "completed" or "done" => "Tamamlandı",
                "pending" => "Beklemede",
                "in progress" or "ongoing" => "Devam Ediyor",
                "failed" or "error" => "Hata",

                // Mesaj
                "unread" => "Okunmadı",
                "read" => "Okundu",

                // Proje
                "published" => "Yayınlandı",
                "draft" => "Taslak",
                "maintenance" => "Bakımda",

                // Zaten Türkçeyse
                "tamamlandı" => "Tamamlandı",
                "beklemede" => "Beklemede",
                "devam ediyor" => "Devam Ediyor",
                "hata" => "Hata",
                "okunmadı" => "Okunmadı",
                "okundu" => "Okundu",
                "yayınlandı" => "Yayınlandı",
                "taslak" => "Taslak",
                "bakımda" => "Bakımda",

                // Bilinmeyen: orijinal metni döndür
                _ => status
            };
        }

        // (Opsiyonel) Type'ı Türkçe göstermek için
        // Dashboard'da @a.Type yazıyorsa bunu kullanabilirsin.
        public static string GetTypeTextTr(string? type)
        {
            if (string.IsNullOrWhiteSpace(type))
                return "-";

            var t = type.Trim().ToLowerInvariant();

            return t switch
            {
                "project" => "Proje",
                "skill" => "Yetenek",
                "experience" => "Deneyim",
                "message" => "Mesaj",
                "contact" => "İletişim",
                "education" => "Eğitim",
                "certificate" => "Sertifika",
                "blog" or "post" => "Blog",
                "setting" => "Ayar",
                "login" or "auth" => "Giriş",
                // Zaten Türkçeyse veya bilinmeyense:
                _ => type
            };
        }
    }
}
