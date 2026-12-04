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

//Pin Diameter Make SURE ElementbyID maytches index.html id for it ffs
const pinDiameterSlider = document.getElementById('pinDiameter');
const pinDiameterValue = document.getElementById('pinDiameterValue');

pinDiameterSlider.addEventListener("input", () => {
    pinDiameterValue.value = pinDiameterSlider.value;
})

//Eccentricity 
const eccentricitySlider = document.getElementById('eccentricity');
const eccentricityValue = document.getElementById('eccentricityValue');

eccentricitySlider.addEventListener("input", () => {
    eccentricityValue.value = eccentricitySlider.value;
})

//Centre hole
const centreHoleDiameterSlider = document.getElementById('centreHoleDiameter');
const centreHoleDiameterValue  = document.getElementById('centreHoleDiameterValue');

centreHoleDiameterSlider.addEventListener("input", () => {
    centreHoleDiameterValue.value = centreHoleDiameterSlider.value;
});

//Output pins: the count is a number box, so it shows its own value
const outputPinCountBox = document.getElementById('outputPinCount');

const outputPinDiameterSlider = document.getElementById('outputPinDiameter');
const outputPinDiameterValue  = document.getElementById('outputPinDiameterValue');

outputPinDiameterSlider.addEventListener("input", () => {
    outputPinDiameterValue.value = outputPinDiameterSlider.value;
});

const outputPinCircleDiameterSlider = document.getElementById('outputPinCircleDiameter');
const outputPinCircleDiameterValue  = document.getElementById('outputPinCircleDiameterValue');

outputPinCircleDiameterSlider.addEventListener("input", () => {
    outputPinCircleDiameterValue.value = outputPinCircleDiameterSlider.value;
});


// ---------------------------------------------------------------
// Draw the disc and show the results, live whenever any control changes
// ---------------------------------------------------------------
const controls = document.getElementById('controls');
const discSvg  = document.getElementById('disc-svg');

const resultPins     = document.getElementById('result-pins');
const resultRatio    = document.getElementById('result-ratio');
const resultHole     = document.getElementById('result-hole');
const resultWarnings = document.getElementById('result-warnings');

const PIN_CLEARANCE = 0.1; // mm, fixed for now (no slider yet)

let latestRequest = 0; // stops an older, slower response drawing over a newer one

async function updateDisc() {
    // A half-typed number box (empty, or 0) can't make a disc, so wait for a real number.
    const outputPinCount = Number(outputPinCountBox.value);
    if (!Number.isInteger(outputPinCount) || outputPinCount < 1) {
        return;
    }

    const requestNumber = ++latestRequest;

    const params = new URLSearchParams({
        pinCircleDiameter:       pinCircleDiameterSlider.value,
        pinDiameter:             pinDiameterSlider.value,
        pinClearance:            PIN_CLEARANCE,
        lobes:                   lobesSlider.value,
        eccentricity:            eccentricitySlider.value,
        outputPinCount:          outputPinCount,
        outputPinDiameter:       outputPinDiameterSlider.value,
        outputPinCircleDiameter: outputPinCircleDiameterSlider.value,
        centreHoleDiameter:      centreHoleDiameterSlider.value
    });

    try {
        const response = await fetch(`/disc?${params}`);
        if (!response.ok) {
            throw new Error(`Server replied ${response.status}`);
        }
        const design = await response.json();

        if (requestNumber !== latestRequest) {
            return; // a newer request has been sent since this one; ignore this result
        }

        drawDisc(design);
        showResults(design.results);
    } catch (error) {
        console.error("Could not draw the disc:", error);
    }
}

// An SVG path for a circle: two half-circle arcs. y is flipped, like the profile.
function circlePath(hole) {
    const r = hole.diameter / 2;
    const x = hole.x;
    const y = -hole.y;
    return `M ${x + r} ${y} A ${r} ${r} 0 1 0 ${x - r} ${y} A ${r} ${r} 0 1 0 ${x + r} ${y} Z`;
}

function drawDisc(design) {
    // Outline: M = move to the first point, L = line to each next point, Z = close the shape.
    // y is negated because SVG's y axis points down, the opposite of the maths.
    const outline = design.profile
        .map((pt, i) => `${i === 0 ? "M" : "L"} ${pt.x.toFixed(3)} ${(-pt.y).toFixed(3)}`)
        .join(" ") + " Z";

    // The holes go in the same path as the outline. With fill-rule="evenodd",
    // any area inside two outlines (the disc AND a hole) is left unfilled, so they're real holes.
    const holes = [design.centreHole, ...design.outputHoles].map(circlePath).join(" ");

    // Show from -size to +size in both directions: the pin circle radius plus a 5 mm margin.
    const size = Number(pinCircleDiameterSlider.value) / 2 + 5;
    discSvg.setAttribute("viewBox", `${-size} ${-size} ${2 * size} ${2 * size}`);

    discSvg.innerHTML =
        `<path d="${outline} ${holes}" fill="lightsteelblue" fill-rule="evenodd" ` +
        `stroke="black" stroke-width="0.3" />`;
}

function showResults(results) {
    resultPins.value  = results.housingPins;
    resultRatio.value = `${results.ratio}:1`;
    resultHole.value  = results.outputHoleDiameter.toFixed(2);

    // One list item per design problem; an empty list means the design is OK.
    resultWarnings.innerHTML = results.warnings
        .map(warning => `<li class="warning">${warning}</li>`)
        .join("");
}

// "input" events bubble up from every slider and number box to the form,
// so this one listener covers every control, including ones added later.
controls.addEventListener("input", updateDisc);

updateDisc(); // draw once when the page first loads
