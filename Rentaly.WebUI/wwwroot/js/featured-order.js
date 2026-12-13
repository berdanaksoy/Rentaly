const featured = document.getElementById('IsFeatured');
const order = document.getElementById('DisplayOrder');

if (featured && order) {
    const syncOrder = () => {
        order.disabled = !featured.checked;
    };

    syncOrder();
    featured.addEventListener('change', syncOrder);
}