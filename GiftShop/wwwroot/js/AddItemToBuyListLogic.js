let addItemBtn;
let addItemAmountBtns;
let acceptingOrderBtn;
let itemStock;
let increaseBtn;
let decreaseBtn;
let itemAmountUserSelected;
let amountInput;

window.addEventListener("DOMContentLoaded", () => {
    addItemBtn = document.getElementById("add-item-btn");
    addItemAmountBtns = document.getElementById("add-item-amount-btns");
    acceptingOrderBtn = document.getElementById("accepting-order-btn");
    itemStock = acceptingOrderBtn.dataset.itemstock;
    increaseBtn = document.getElementById("increase-btn");
    decreaseBtn = document.getElementById("decrease-btn");
    amountInput = document.getElementById("amount-input");
    itemAmountUserSelected = 0;
})
function ChangeAmount(amount) {
    console.log("change amount")
    console.log(itemStock)
    itemAmountUserSelected += amount;
    acceptingOrderBtn.textContent = `افزودن ${itemAmountUserSelected} آیتم به سبد خرید`
    amountInput.value = itemAmountUserSelected;
    console.log(`Amount Input: ${amountInput.value}`);
    DecreaseBtnModifier();
    IncreaceBtnModifier();
    
}
function AddItemBtnClick() {
    addItemBtn.style.display = "none";
    addItemAmountBtns.style.display = "flex"
    ChangeAmount(1)
}
function DecreaseBtnModifier()
{
    
    if (itemAmountUserSelected > 1) {
        decreaseBtn.classList.remove("disabled");
    }
    else if (itemAmountUserSelected <= 0) {

        addItemBtn.style.display = "block"
        addItemAmountBtns.style.display = "none"
        }
}
function IncreaceBtnModifier()
{
    if (itemAmountUserSelected >= itemStock) {
        increaseBtn.classList.add("disabled");
    }
    else if (itemAmountUserSelected < itemStock) {
        increaseBtn.classList.remove("disabled");
    }
}