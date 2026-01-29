/**
 * Unified Modal Manager - Tüm CRUD modal'ları için
 */
class ModalManager {
    constructor(containerId) {
        this.container = document.getElementById(containerId);
        if (!this.container) {
            console.warn(`Modal container "${containerId}" bulunamadı`);
            return;
        }

        // Modal dışına veya [data-modal-close] butonuna tıklama
        this.container.addEventListener("click", (e) => {
            if (e.target === this.container || e.target.closest("[data-modal-close]")) {
                this.close();
            }
        });

        // ✅ EN ÖNEMLİ: Submit'i container üzerinden yakala (event delegation)
        this.container.addEventListener("submit", (e) => {
            const form = e.target.closest("form");
            if (!form) return;

            // modal açıkken submit yakala
            if (this.container.classList.contains("hidden")) return;

            e.preventDefault();
            this.ajaxSubmitForm(form);
        });

        // ESC tuşu ile kapatma
        document.addEventListener("keydown", (e) => {
            if (e.key === "Escape" && !this.container.classList.contains("hidden")) {
                this.close();
            }
        });
    }

    async open(url) {
        if (!this.container) return;

        try {
            const response = await fetch(url, {
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            console.log(
                "[ModalManager] fetch",
                url,
                "status=",
                response.status,
                "content-type=",
                response.headers.get("content-type")
            );

            const text = await response.text();
            if (!response.ok) {
                console.error("[ModalManager] modal yükleme hata body:", text);
                throw new Error(`HTTP ${response.status}`);
            }

            this.container.innerHTML = text;
            this.container.classList.remove("hidden");
            document.documentElement.classList.add("overflow-hidden");

            // Modal içindeki script'leri çalıştır (ihtiyaç olursa)
            this.executeScripts();
        } catch (error) {
            console.error("Modal yüklenemedi:", error);
            this.showError("Modal yüklenirken hata oluştu. Lütfen tekrar deneyin.");
        }
    }

    async ajaxSubmitForm(form) {
        try {
            const formData = new FormData(form);

            // Anti-forgery token header (ASP.NET Core)
            const token = form.querySelector('input[name="__RequestVerificationToken"]')?.value;

            const res = await fetch(form.action, {
                method: (form.method || "POST").toUpperCase(),
                body: formData,
                headers: {
                    "X-Requested-With": "XMLHttpRequest",
                    ...(token ? { "RequestVerificationToken": token } : {})
                }
            });

            const contentType = res.headers.get("content-type") || "";

            // ✅ Validation hatası: controller PartialView (HTML) döner
            if (contentType.includes("text/html")) {
                const html = await res.text();
                this.container.innerHTML = html;
                this.executeScripts();
                return;
            }

            // ✅ Başarı: JSON
            const data = await res.json();

            if (data && data.success) {
                this.close();
                location.reload(); // en sağlam
            } else {
                alert("İşlem başarısız.");
            }
        } catch (err) {
            console.error("[ModalManager] form submit error:", err);
            alert("İşlem sırasında hata oluştu.");
        }
    }

    close() {
        if (!this.container) return;
        this.container.classList.add("hidden");
        this.container.innerHTML = "";
        document.documentElement.classList.remove("overflow-hidden");
    }

    showError(message) {
        this.container.innerHTML = `
      <div class="bg-white rounded-xl p-6 shadow-xl max-w-md mx-auto">
        <p class="text-center text-gray-700 mb-4">${message}</p>
        <button data-modal-close
                class="w-full bg-red-500 text-white px-4 py-2 rounded-lg hover:bg-red-600 transition-colors">
          Kapat
        </button>
      </div>
    `;
        this.container.classList.remove("hidden");
    }

    executeScripts() {
        const scripts = this.container.querySelectorAll("script");
        scripts.forEach((oldScript) => {
            const newScript = document.createElement("script");
            if (oldScript.src) newScript.src = oldScript.src;
            else newScript.textContent = oldScript.textContent;
            oldScript.parentNode?.replaceChild(newScript, oldScript);
        });
    }
}

window.ModalManager = ModalManager;
