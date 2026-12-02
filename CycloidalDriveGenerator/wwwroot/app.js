// lobes slider creation
const lobesSlider = document.getElementById('lobes');
const lobesValue = document.getElementById('lobesValue');

lobesSlider.addEventListener("input", () => {
    lobesValue.value = lobesSlider.value;
});


// pin circle slider
const pinCircleDiameterSlider = document.getElementById('pinCircleDiameter');
const pinCircleDiameterValue  = document.getElementById('pinCircleDiameterValue');

pinCircleDiameterSlider.addEventListener("input", () => {  
    pinCircleDiameterValue.value = pinCircleDiameterSlider.value; 
});




