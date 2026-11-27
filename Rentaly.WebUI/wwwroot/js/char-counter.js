document.querySelectorAll('textarea[maxlength]').forEach(textarea => {
    const max = textarea.maxLength;
    const counter = document.createElement('div');
    counter.className = 'form-text text-end';
    textarea.after(counter);

    const update = () => {
        const length = textarea.value.length;
        counter.textContent = length >= max
            ? `${length} / ${max} · sınıra ulaşıldı`
            : `${length} / ${max}`;
        counter.classList.toggle('text-warning', length >= max * 0.9 && length < max);
        counter.classList.toggle('text-danger', length >= max);
    };

    textarea.addEventListener('input', update);
    update();
});