document.addEventListener('DOMContentLoaded', () => {
    const openBtn = document.getElementById('openAddServiceBtn');
    const modal = document.getElementById('addServiceModal');
    if (!openBtn || !modal) return;

    const openModal = () => {
        modal.classList.remove('hidden');
        document.documentElement.classList.add('overflow-hidden');
    };
    const closeModal = () => {
        modal.classList.add('hidden');
        document.documentElement.classList.remove('overflow-hidden');
    };

    openBtn.addEventListener('click', openModal);

    // Kapatma butonları (data-modal-close olanlar)
    modal.querySelectorAll('[data-modal-close]').forEach(btn => btn.addEventListener('click', closeModal));

    // Overlay dışına tıklayınca kapat
    modal.addEventListener('click', (e) => {
        if (e.target === modal) closeModal();
    });

    // ESC ile kapatma
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && !modal.classList.contains('hidden')) closeModal();
    });
});