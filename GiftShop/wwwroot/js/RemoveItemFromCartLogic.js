let itemDeleteModal
let itemDeleteInput
let itemDeleteLabel

window.addEventListener('DOMContentLoaded', () => {
    itemDeleteInput = document.getElementById('item-delete-input');
    itemDeleteLabel = document.getElementById('staticBackdropLabel');
    itemDeleteModal = new bootstrap.Modal(document.getElementById('item-delete-modal'));
});

function showItemDeleteModal(btn) {
    let itemId = btn.dataset.id;
    let itemName = btn.dataset.name;
    console.log(`Modal get active itemId: "${itemId}" and itemName: "${itemName}"`);
    itemDeleteInput.value = itemId;
    itemDeleteLabel.textContent = `${itemName} از سبد حذف شود؟ `;
    itemDeleteModal.show();
};