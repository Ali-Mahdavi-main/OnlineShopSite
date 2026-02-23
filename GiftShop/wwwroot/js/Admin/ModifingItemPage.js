
window.addEventListener("DOMContentLoaded", ShowOrHideInput('discount-input', 'discount-checkbox'))


function ShowOrHideInput(inputid, checkboxid) {
    let checkbox = /** @type {HTMLInputElemetn}*/ (document.getElementById(checkboxid));
    let input = /** @type {HTMLInputElemetn}*/ document.getElementById(inputid);

    input.disabled = checkbox.checked == false;
    if (input.disabled) { input.value = 0 };
}