// script.js
let currentColorIndex = 0; // Define outside to persist across calls
let currentFontIndex = 0;
const colors = [ "BlueViolet", "Coral", "CornflowerBlue"];
const fonts = ['vazir-thin-fd', 'shabnam-bold-fd', 'vazir-light-fd', 'shabnam-thin-fd', 'vazir-light-fd', 'shabnam-bold-fd']
titleInterval = null;

function ChangeColor(listtitle) {
    const element = document.getElementById(listtitle)
    if (element) {
        element.style.color = colors[currentColorIndex];
        currentColorIndex++;
        if (currentColorIndex >= colors.length) currentColorIndex = 0;
    }
    
}
function ChangeFont(listtitle) {
    const element = document.getElementById(listtitle)
    if (element) {
        element.style.fontFamily = fonts[currentFontIndex]
        currentFontIndex++;
        if (currentFontIndex >= fonts.length) currentFontIndex = 0;
    }
}


function ChangeTitleTimer(listtitle) {
    StopInterval
    
    ChangeColor(listtitle);
    ChangeFont(listtitle);
    titleInterval = setInterval(() => { ChangeColor(listtitle); ChangeFont(listtitle);}, 500);
}


document.addEventListener("DOMContentLoaded", function () {
    const listtitle = "list-title"; 
    ChangeTitleTimer(listtitle);
});


function StopInterval() {
    if (titleInterval) {
        clearInterval(titleInterval);
        titleInterval = null;
    }

}


document.addEventListener("DOMContentLoaded", function () {

    //Banner Swiper
    const bannerwiper = new Swiper('.banner-swiper', {
        // Optional parameters
        direction: 'horizontal',
        loop: true,
        slidesPerview: `auto`,
        centeredSlides: true,
        spaceBetween: 10,
        pagination: {
            el: '.banner-swiper-pagination',
            type: `bullets`,
            clickable: true,
        },

        // Navigation arrows
        navigation: {
            nextEl: '.banner-swiper-button-next',
            prevEl: '.banner-swiper-button-prev',
            
        },
        on: {
        slideChange: function () {
            console.log(`Active Slide Index:`, this.activeIndex);
            console.log(`Active Slide Element:`,this.slides[this.activeIndex])
            }
        },


        breakpoints: {
            // When window width is >= 1px (mobile)
            1: {
                slidesPerView: 1,
                spaceBetween: 5,
            },
            // When window width is >= 577px (tablet)
            577: {
                slidesPerView: 2,
                spaceBetween: 10,
            },
            // When window width is >= 769px (desktop)
            769: {
                slidesPerView: 3,
                spaceBetween: 15,
            }
        }
        
    })
});