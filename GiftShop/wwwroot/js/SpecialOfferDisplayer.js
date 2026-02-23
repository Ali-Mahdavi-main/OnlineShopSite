// checking if the item has spectial value and adjust the price format by that

function AdjustOfferDisplay( specialoffer, priceid, discountedpriceid, itemid, iconid) { 

		if(specialoffer && priceid && discountedpriceid && itemid && iconid){
		document.getElementById(priceid + itemid).style.textDecoration = "line-through red";
		document.getElementById(discountedpriceid + itemid ).style.visibility = "visible";
		document.getElementById(iconid + itemid ).style.visibility = "visible";
		}
	else{
		document.getElementById(priceid + itemid).style.textDecoration = "none";
		document.getElementById(discountedpriceid + itemid ).style.visibility = "hidden";
		document.getElementById(iconid + itemid ).style.visibility = "hidden";
		}
}