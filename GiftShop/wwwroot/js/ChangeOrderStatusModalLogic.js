let orderDiliverdModal
let orderDiliverdInput
let orderDiliverdLabel

window.addEventListener('DOMContentLoaded', () => {
    orderDiliverdInput = document.getElementById('order-diliver-input');
    orderDiliverdLabel = document.getElementById('staticBackdropLabel');
    orderDiliverdModal = new bootstrap.Modal(document.getElementById('order-diliverd-modal'));
});

function ShowOrderDiliverdModal(btn) {
    let itemId = btn.dataset.id;
    console.log(`order diliverd`);
    orderDiliverdInput.value = itemId;
    orderDiliverdLabel.textContent = `تغییر وضعیت سفارش به ارسال شده؟`;
    orderDiliverdModal.show();
};