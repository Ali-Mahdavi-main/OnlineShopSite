
//sales calculation
let sales; // لیست فروش 
let items; // لیست آیتم ها
var saleChart = document.getElementById('SaleChart'); // چارت قیمت
var itemChart = document.getElementById('ItemChart'); // چارت آیتم
let saleChartInstance = null;
let itemChartInstance = null;
// ساخت سه حالت موجود غیر قابل تغییر: کل و این سال و این ماه
const TimePeriod = Object.freeze({
    AllTime: 0,
    ThisYear: 1,
    ThisMonth: 2,
})

// ساخت تاریخ امروز و تبدیل به فرمت شمسی
const dateFormatter = new Intl.DateTimeFormat('fa-IR-u-ca-persian', {
    year: 'numeric',
    month: 'numeric',
    day: 'numeric',
    numberingSystem: 'latn'

});
const date = dateFormatter.format(new Date());
// کلاس فروش
class Sale {
    constructor(date, price) {
        this.date = date;
        this.price = price || [];
    }
}
class Item {
    constructor(date, items) {
        this.date = date;
        this.items = items
    }
}
class ItemSold {
    constructor(itemid, unitsold, itemname) {
        this.itemid = itemid,
        this.itemname = itemname || " ",
        this.unitsold = unitsold
    };
}

// تبدیل json 
async function GetSales(salejsonrecived) {
    sales = salejsonrecived.map(i => new Sale(i.date, i.price))
}
async function GetItems(itemjsonrecived) {
    items = itemjsonrecived.map(i => new Item(i.date, i.itemsid))
    console.table(items);
}

let priceDisplay = document.getElementById('PriceDisplay')
let priceTitle = document.getElementById('PriceTitle')
let tooman = document.getElementById('Tooman')




const allTimeSale = document.getElementById('AllTimeSale');
const thisYearSale = document.getElementById('ThisYearSale');
const thisMonthSale = document.getElementById('ThisMonthSale');
allTimeSale.addEventListener('click', () => (SumOfSale(allTimeSale, TimePeriod.AllTime, sales), ListTheItems(TimePeriod.AllTime, items)));
thisYearSale.addEventListener('click', () => (SumOfSale(thisYearSale, TimePeriod.ThisYear, sales), ListTheItems(TimePeriod.ThisYear, items)));
thisMonthSale.addEventListener('click', () => (SumOfSale(thisMonthSale, TimePeriod.ThisMonth, sales), ListTheItems(TimePeriod.ThisMonth, items)));
window.addEventListener('DOMContentLoaded',()=> (SumOfSale(thisMonthSale, TimePeriod.ThisMonth, sales), ListTheItems(TimePeriod.ThisMonth, items)))
// فرمت کردن تاریخ به سال و ماه
let thisYear = dateFormatter.format(new Date()).replaceAll('/', ',').substring(0, 4)
let thisMonth = dateFormatter.format(new Date()).replaceAll('/', ',').substring(0, 7)
function SumOfSale(button, timeperiod, salesdata) {
    if (!salesdata) {
        console.error("Sales data is missing!");
        return;
    }
    let dataToPassChart = salesdata;
    if (timeperiod === TimePeriod.ThisYear) {
        salesdata = salesdata.filter(s => s.date.substring(0, 4) == thisYear)
    };
    if (timeperiod === TimePeriod.ThisMonth)
    { 
        salesdata = salesdata.filter(s => s.date.substring(0, 7) == thisMonth);
    }
        allTimePrice = salesdata.reduce((acc, sale) => { acc = (acc || 0) + Number(sale.price); return acc }, 0);
        priceTitle.textContent = button.textContent;
        priceDisplay.textContent = (allTimePrice.toLocaleString())
        tooman.textContent = ' تومان'
        SaleChartDisplayer(dataToPassChart, timeperiod)
        
    
}
// بخش آیتم ها
const itemList = document.getElementById('ItemList');
function ListTheItems(timeperiod, itemdata) {
    let itemsArray;
    if (!itemdata) {
        console.error("Sales data is missing!");
        return;
    }
    if (timeperiod == TimePeriod.ThisMonth) {
        let itemsRaw = itemdata.filter(i => i.date.substring(0, 7) == thisMonth);
        itemsArray = itemsRaw.flatMap(i => i.items) || [];
        
        
    }
    if (timeperiod == TimePeriod.ThisYear) {
        let itemsRaw = itemdata.filter(i => i.date.substring(0, 4) == thisYear);
        itemsArray = itemsRaw.flatMap(i => i.items) || [];
        

    }
    if (timeperiod == TimePeriod.AllTime) {
        let itemsRaw = itemdata;
        itemsArray = itemsRaw.flatMap(i => i.items) || [];
        

    }
    GetMostSoldItem(itemsArray)
}

async function GetMostSoldItem(itemsarray) {
    if (!itemsarray) {
        console.error("Sales data is missing!");
        return;
    }
    const counts = itemsarray.reduce((acc, id) => { acc[id] = (acc[id] || 0) + 1; return acc }, {});
    let mostSold = Object.keys(counts).map(id =>
        new ItemSold(id, counts[id]));
    let topFive = mostSold.sort((a, b) => b.unitsold - a.unitsold).slice(0, 5);
    let itemsName = await GetItemsFromBackend(topFive);
    itemsName.forEach(item => topFive.find(i => i.itemid == item.id).itemname = item.name);
    CreateList(topFive);
    ItemChartDisplayer(topFive);
}
function MakeArrayOfId(items) {
    if (!items) {
        console.error("Sales data is missing!");
        return;
    }
    let arrayOfId = Array(items.map(i => i.itemid))
    return arrayOfId;
}
async function GetItemsFromBackend(items) {
    let ids = MakeArrayOfId(items)
    const param = new URLSearchParams();
    param.append('handler', 'ItemsDetail')
    ids.forEach(i => param.append("ids", i))
    const respone = await fetch(`?${param.toString()}`)
    const data = await respone.json();
    return data
}
function CreateList(items) {
    if (itemList.hasChildNodes) {
        itemList.innerHTML = '';
    }
    let titelBody = document.createElement("div")
    let titleName = document.createElement('p')
    let titleUnitSold = document.createElement('p');

    titelBody.className = "item-body";
    titleName.className = "item-name";
    titleUnitSold.className = "unit-sold"

    titleName.textContent = "نام"
    titleUnitSold.textContent = "تعداد فروش"

    titelBody.appendChild(titleName);
    titelBody.appendChild(titleUnitSold);
    itemList.appendChild(titelBody)
    for (item of items) {
        let itemBody = document.createElement("a")
        let name = document.createElement('p')
        let unitSold = document.createElement('p');

        itemBody.className = "item-body";
        name.className = "item-name";
        unitSold.className = "unit-sold"
        itemBody.setAttribute("href", `/items/ItemDetail?id=${item.itemid}`);
        name.textContent = item.itemname
        unitSold.textContent = item.unitsold
        itemBody.appendChild(name);
        itemBody.appendChild(unitSold);
        itemList.appendChild(itemBody)
    };
}
//Chart
function SaleChartDisplayer(salesdata, timeperiod) {
    let saleChartData;
    let chartType = '';
    if (timeperiod == TimePeriod.ThisMonth) {
        saleChartData = salesdata.reduce((acc, sale) =>
        { const d = sale.date.substring(0, 7); acc[d] = (acc[d] || 0) + sale.price; return acc }, {})
        chartType = 'bar'
    }
    if (timeperiod == TimePeriod.ThisYear) {
        saleChartData = salesdata.reduce((acc, sale) =>
        { const d = sale.date.substring(0, 4); acc[d] = (acc[d] || 0) + sale.price; return acc }, {})
        chartType = 'pie'
    }
    if (timeperiod == TimePeriod.AllTime) {
        saleChartData = salesdata.reduce((acc, sale) =>
        { const d = sale.date; acc[d] = (acc[d] || 0) + sale.price; return acc }, {})
        chartType = 'line'
    }
    const chartLabel = Object.keys(saleChartData).sort((a, b) => new Date(a) - new Date(b));
    const chartData = chartLabel.map(data => saleChartData[data]);
    console.table(saleChartData);
    saleChartInstance = CreateChart(saleChart, saleChartInstance, chartLabel, chartData, chartType)
}
function ItemChartDisplayer(itemdata) {
    const chartLabel = itemdata.map(i => i.itemname);
    const chartData = itemdata.map(i => i.unitsold);
    const chartType = 'doughnut'
    itemChartInstance = CreateChart(itemChart,itemChartInstance,chartLabel, chartData, chartType);
}

function CreateChart(chart, chartinstance, chartlabel, chartdata, charttype) {
    console.log(charttype + " Chart Type")
    let data = {
        labels: chartlabel,
        datasets: [{
            label: 'فروش',
            data: chartdata,
            borderWidth: 1,
        }]
    };
    if (chartinstance !== null) {
        chartinstance.destroy();
    }

    return new Chart(chart, {
        type: charttype,
        data: data,

        options: {
            responsive: true,
            scales: {
                y: {
                    beginAtZero: false
                }
            },
            backgroundColor: ['rgb(100, 149, 237, 0.5)', 'rgb(138, 43, 226, 0.5)', 'rgb(220, 20, 60, 0.5)', 'rgb(153, 50, 204, 0.5)'],
            tension: 0.3,
            fill: true,

        },
       
    })
}
