document.addEventListener("DOMContentLoaded", () => {
    const modal = document.getElementById("addProjectModal");
    const openBtn = document.getElementById("openAddProjectBtn");

    if (!modal || !openBtn) return;

    const open = () => modal.classList.remove("hidden");
    const close = () => modal.classList.add("hidden");

    // Aç
    openBtn.addEventListener("click", open);

    // Modal içindeki butonlar (close + cancel)
    // Senin HTML'de id yok, o yüzden seçicilerle yakalıyoruz:
    const bindInnerButtons = () => {
        // Üstteki X butonu: içinde material icon "close" olan buton
        const closeBtn = modal.querySelector('button .material-symbols-outlined');
        // Not: sayfanda başka close iconları varsa bu fazla genel olabilir.
        // Daha garanti olsun diye aşağıda alternatif seçiciler de ekledim.

        // Cancel butonu (metni Cancel olan)
        const cancelBtn = Array.from(modal.querySelectorAll("button"))
            .find(b => (b.textContent || "").trim().toLowerCase() === "cancel");

        // Daha garanti: header’daki ilk buton genelde X
        const headerCloseBtn = modal.querySelector("div.flex.items-center.justify-between.mb-5 button");

        (headerCloseBtn || (closeBtn && closeBtn.closest("button")))?.addEventListener("click", close);
        cancelBtn?.addEventListener("click", close);
    };

    bindInnerButtons();

    // Dışarı tıklayınca kapat (overlay'e tıklama)
    modal.addEventListener("click", (e) => {
        if (e.target === modal) close();
    });

    // ESC ile kapat
    document.addEventListener("keydown", (e) => {
        if (e.key === "Escape" && !modal.classList.contains("hidden")) close();
    });

    // ---------------------------
    // Opsiyonel: Tech Stack tag ekleme/silme
    // ---------------------------
    const techInput = modal.querySelector('input[placeholder="Add tech..."]');
    const chipContainer = techInput?.parentElement; // flex-wrap container

    function createChip(label) {
        const span = document.createElement("span");
        span.className =
            "inline-flex items-center gap-1 rounded bg-[#f0f2f4] px-2 py-1 text-xs font-medium text-[#111418] dark:bg-[#2c343c] dark:text-white";
        span.innerHTML = `
      ${label}
      <button type="button" class="text-[#617589] hover:text-red-500 dark:text-gray-400">
        <span class="material-symbols-outlined text-[14px]">close</span>
      </button>
    `;

        span.querySelector("button")?.addEventListener("click", () => span.remove());
        return span;
    }

    function addTechFromInput() {
        if (!techInput || !chipContainer) return;
        const value = techInput.value.trim();
        if (!value) return;

        // aynı etiketi ekleme (opsiyonel)
        const existing = Array.from(chipContainer.querySelectorAll("span"))
            .some(s => (s.textContent || "").trim().toLowerCase().startsWith(value.toLowerCase()));
        if (existing) {
            techInput.value = "";
            return;
        }

        chipContainer.insertBefore(createChip(value), techInput);
        techInput.value = "";
    }

    if (techInput) {
        techInput.addEventListener("keydown", (e) => {
            if (e.key === "Enter" || e.key === ",") {
                e.preventDefault();
                addTechFromInput();
            }
        });

        techInput.addEventListener("blur", addTechFromInput);
    }

    // Mevcut chip'lerdeki (React/Tailwind) close ikonlarını da aktif et
    modal.querySelectorAll("span button").forEach((btn) => {
        // sadece chip içindeki close butonları
        btn.addEventListener("click", () => {
            const chip = btn.closest("span");
            chip?.remove();
        });
    });
});
