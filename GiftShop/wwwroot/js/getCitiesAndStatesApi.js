
// فانکشن جاوا اسکریپتی که شهر ها و استان هارو از ای پی آی میگیره و لحظه لود شدن صفحه اونارو ذخیره میکنه
class State {
    constructor(id, name) {
        this.id = id;
        this.name = name;
    }
}
class City {
    constructor(id, name, province_id) {
        this.id = id;
        this.name = name;
        this.province_id = province_id;
    }
}
let states = [];
let cities = [];
const stateApi = "https://iranplacesapi.liara.run/api/provinces";
const cityApi = "https://iranplacesapi.liara.run/api/cities"

async function GetStates() {
    try {
        const respone = await fetch(stateApi);
        const data = await respone.json();
        const states = data.map(i => new State(i.id, i.name));
        console.log(states);
        return states;
    }
    catch (error) {
        throw error;
    }
    
    
}

async function GetCities() {
    try {
        const respone = await fetch(cityApi);
        const data = await respone.json();
        const cities = data.map(i => new City(i.id, i.name, i.province_id));
        console.log(cities);
        return cities;
    }
    catch (error) {
        throw error;
    }
    
}
async function StateAndCityLoad() {
    states = await GetStates();
    cities = await GetCities();
    let stateDropdownMenu = document.getElementById("state-dropdown-menu");
    for (let state of states) {
        let dropdownList = document.createElement("li");
        stateDropdownMenu.appendChild(dropdownList);
        let dropdownlink = document.createElement("a");
        dropdownlink.classList.add("dropdown-item")
        dropdownlink.id = "dropdown-item"
        dropdownlink.href = "#"
        dropdownlink.textContent = state.name;
        dropdownlink.addEventListener("click", ()=> OnStateLinkClicked(state, cities));
        dropdownList.appendChild(dropdownlink);
    }
}
function OnStateLinkClicked(state, cities) {
    console.log("state clicked");
    document.getElementById("state-dropdown-button").textContent = state.name;
    const result = cities.filter(c => c.province_id == state.id);
    let cityDropdownMenu = document.getElementById("city-dropdown-menu");
    document.getElementById("city-dropdown-button").textContent = "شهر";
    document.getElementById("city-input").value = "";
    cityDropdownMenu.innerHTML = "";
    
    for (let city of result) {
        let dropdownList = document.createElement("li");
        cityDropdownMenu.appendChild(dropdownList);
        let dropdownlink = document.createElement("a");
        dropdownlink.classList.add("dropdown-item")
        dropdownlink.id = "dropdown-item"
        dropdownlink.href = "#"
        dropdownlink.textContent = city.name;
        dropdownlink.addEventListener("click", () => {
            document.getElementById("city-dropdown-button").textContent = city.name;
        });
        dropdownList.appendChild(dropdownlink);
    }
}
window.addEventListener("DOMContentLoaded", StateAndCityLoad)
    
    


