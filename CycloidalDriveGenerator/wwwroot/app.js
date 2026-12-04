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

//Eccentricity ratio: lambda = E x N / R. The server works out E from it and sends it back.
const lambdaSlider      = document.getElementById('lambda');
const lambdaValue       = document.getElementById('lambdaValue');
const eccentricityValue = document.getElementById('eccentricityValue');

lambdaSlider.addEventListener("input", () => {
    lambdaValue.value = lambdaSlider.value;
});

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

//Load and material: number boxes and dropdowns show their own values.
//The output torque next to the input torque comes back from the server.
const inputTorqueBox     = document.getElementById('inputTorque');
const outputTorqueValue  = document.getElementById('outputTorqueValue');
const discCountSelect    = document.getElementById('discCount');
const discMaterialSelect = document.getElementById('discMaterial');
const pinMaterialSelect  = document.getElementById('pinMaterial');
const safetyFactorBox    = document.getElementById('safetyFactor');
const discThicknessBox   = document.getElementById('discThickness');

const DEFAULT_DISC_MATERIAL = "petg";   // the 14:1 build's discs are printed in PETG
const DEFAULT_PIN_MATERIAL  = "ss304";  // steel housing pins

// Fill both material dropdowns from the server's list (MaterialLibrary.cs), so the materials
// are only written down in one place. Each material becomes <option value="petg">PETG</option>.
async function loadMaterials() {
    const response = await fetch("/materials");
    if (!response.ok) {
        throw new Error(`Server replied ${response.status}`);
    }
    const materials = await response.json();

    const options = materials
        .map(material => `<option value="${material.id}">${material.name}</option>`)
        .join("");
    discMaterialSelect.innerHTML = options;
    pinMaterialSelect.innerHTML  = options;

    discMaterialSelect.value = DEFAULT_DISC_MATERIAL;
    pinMaterialSelect.value  = DEFAULT_PIN_MATERIAL;
}


// ---------------------------------------------------------------
// Draw the disc and show the results, live whenever any control changes
// ---------------------------------------------------------------
const controls = document.getElementById('controls');
const discSvg  = document.getElementById('disc-svg');

const resultPins     = document.getElementById('result-pins');
const resultRatio    = document.getElementById('result-ratio');
const resultHole     = document.getElementById('result-hole');
const resultOuter    = document.getElementById('result-outer');
const resultEcc      = document.getElementById('result-eccentricity');
const resultWarnings = document.getElementById('result-warnings');

const resultOutputTorque  = document.getElementById('result-output-torque');
const resultTorquePerDisc = document.getElementById('result-torque-per-disc');
const resultPinForce      = document.getElementById('result-pin-force');
const resultModulus       = document.getElementById('result-modulus');
const resultContactAngle  = document.getElementById('result-contact-angle');
const resultContactForce  = document.getElementById('result-contact-force');
const resultReq           = document.getElementById('result-req');
const resultAllowable     = document.getElementById('result-allowable');
const resultLimiting      = document.getElementById('result-limiting');
const resultDesignStress  = document.getElementById('result-design-stress');
const resultRequired      = document.getElementById('result-required');
const resultRecommended   = document.getElementById('result-recommended');
const resultStress        = document.getElementById('result-stress');
const resultFos           = document.getElementById('result-fos');
const strengthWarnings    = document.getElementById('strength-warnings');

const PIN_CLEARANCE = 0.1; // mm, fixed for now (no slider yet)

let latestRequest = 0; // stops an older, slower response drawing over a newer one

async function updateDisc() {
    // A half-typed number box (empty, or 0) can't make a disc, so wait for a real number.
    const outputPinCount = Number(outputPinCountBox.value);
    if (!Number.isInteger(outputPinCount) || outputPinCount < 1) {
        return;
    }

    // The same for the load boxes. Number("") is 0 and Number("abc") is NaN, and both fail these tests.
    // The material dropdowns are empty until loadMaterials() has filled them.
    const inputTorque   = Number(inputTorqueBox.value);
    const safetyFactor  = Number(safetyFactorBox.value);
    const discThickness = Number(discThicknessBox.value);
    if (!(inputTorque > 0) || !(safetyFactor >= 1) || !(discThickness > 0) || !discMaterialSelect.value) {
        return;
    }

    const requestNumber = ++latestRequest;

    const params = new URLSearchParams({
        pinCircleDiameter:       pinCircleDiameterSlider.value,
        pinDiameter:             pinDiameterSlider.value,
        pinClearance:            PIN_CLEARANCE,
        lobes:                   lobesSlider.value,
        lambda:                  lambdaSlider.value,
        outputPinCount:          outputPinCount,
        outputPinDiameter:       outputPinDiameterSlider.value,
        outputPinCircleDiameter: outputPinCircleDiameterSlider.value,
        centreHoleDiameter:      centreHoleDiameterSlider.value,
        inputTorque:             inputTorque,
        discCount:               discCountSelect.value,
        discMaterial:            discMaterialSelect.value,
        pinMaterial:             pinMaterialSelect.value,
        safetyFactor:            safetyFactor,
        discThickness:           discThickness
    });

    try {
        const response = await fetch(`/disc?${params}`);
        if (!response.ok) {
            throw new Error(`Server replied ${response.status}`);
        }
        // The server sends { design: {...}, strength: {...} }. This "destructuring" copies
        // each part into a variable of the same name in one line.
        const { design, strength } = await response.json();

        if (requestNumber !== latestRequest) {
            return; // a newer request has been sent since this one; ignore this result
        }

        applyLimits(design);
        drawDisc(design);
        showResults(design.results);
        showStrength(strength);
    } catch (error) {
        console.error("Could not draw the disc:", error);
    }
}

// The ranges written in index.html are the widest each control can ever go.
const HTML_RANGES = {
    pinDiameterMax:         Number(pinDiameterSlider.max),
    centreHoleMax:          Number(centreHoleDiameterSlider.max),
    outputPinCountMax:      Number(outputPinCountBox.max),
    outputPinDiameterMax:   Number(outputPinDiameterSlider.max),
    outputPinCircleMin:     Number(outputPinCircleDiameterSlider.min),
    outputPinCircleMax:     Number(outputPinCircleDiameterSlider.max)
};

// The server works out how far each control may go for the current settings (so the lobes stay
// smooth and every hole keeps its walls), and moves any value outside its limits to the nearest
// allowed value. Narrow the controls to those limits, and show the values the server actually used.
function applyLimits(design) {
    const limits = design.limits;
    const drive  = design.drive;
    const holes  = design.holes;

    // Limits: never wider than the range written in index.html.
    lambdaSlider.min                  = limits.minLambda;
    lambdaSlider.max                  = limits.maxLambda;
    pinDiameterSlider.max             = Math.min(HTML_RANGES.pinDiameterMax, limits.maxPinDiameter);
    centreHoleDiameterSlider.max      = Math.min(HTML_RANGES.centreHoleMax, limits.maxCentreHoleDiameter);
    outputPinCountBox.max             = Math.min(HTML_RANGES.outputPinCountMax, limits.maxOutputPinCount);
    outputPinDiameterSlider.max       = Math.min(HTML_RANGES.outputPinDiameterMax, limits.maxOutputPinDiameter);
    outputPinCircleDiameterSlider.min = Math.max(HTML_RANGES.outputPinCircleMin, limits.minOutputPinCircleDiameter);
    outputPinCircleDiameterSlider.max = Math.min(HTML_RANGES.outputPinCircleMax, limits.maxOutputPinCircleDiameter);

    // Values used. Setting .value from code doesn't fire an "input" event, so this can't start a loop.
    setControl(lambdaSlider, lambdaValue, design.lambda);
    setControl(pinDiameterSlider, pinDiameterValue, drive.pinDiameter);
    setControl(centreHoleDiameterSlider, centreHoleDiameterValue, holes.centreHoleDiameter);
    setControl(outputPinDiameterSlider, outputPinDiameterValue, holes.outputPinDiameter);
    setControl(outputPinCircleDiameterSlider, outputPinCircleDiameterValue, holes.outputPinCircleDiameter);
    outputPinCountBox.value = holes.outputPinCount;

    eccentricityValue.value = drive.eccentricity.toFixed(2);
}

// Move a slider and the <output> next to it to the same value.
function setControl(slider, output, value) {
    slider.value = value;
    output.value = value;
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
    resultOuter.value = results.discOuterDiameter.toFixed(2);
    resultEcc.value   = results.eccentricity.toFixed(2);

    // One list item per design problem; an empty list means the design is OK.
    resultWarnings.innerHTML = results.warnings
        .map(warning => `<li class="warning">${warning}</li>`)
        .join("");
}

// The Hertz contact stress check: how thick the disc must be, and how safe your thickness is.
function showStrength(strength) {
    outputTorqueValue.value   = strength.outputTorque.toFixed(2);
    resultOutputTorque.value  = strength.outputTorque.toFixed(2);
    resultTorquePerDisc.value = strength.torquePerDisc.toFixed(2);
    resultPinForce.value      = strength.maxPinForce.toFixed(1);
    resultModulus.value       = strength.effectiveModulus.toFixed(0);
    resultContactAngle.value  = strength.contactAngle.toFixed(0);
    resultContactForce.value  = strength.contactForce.toFixed(1);
    resultReq.value           = strength.equivalentRadius.toFixed(2);
    resultAllowable.value     = strength.allowableStress.toFixed(0);
    resultLimiting.value      = strength.limitingMaterial;
    resultDesignStress.value  = strength.designStress.toFixed(1);
    resultRequired.value      = strength.requiredThickness.toFixed(2);
    resultRecommended.value   = strength.recommendedThickness.toFixed(1);
    resultStress.value        = strength.peakStress.toFixed(1);
    resultFos.value           = strength.safetyFactor.toFixed(2);

    strengthWarnings.innerHTML = strength.warnings
        .map(warning => `<li class="warning">${warning}</li>`)
        .join("");
}

// "input" events bubble up from every slider, number box and dropdown to the form,
// so this one listener covers every control, including ones added later.
controls.addEventListener("input", updateDisc);

// Draw once when the page first loads, after the material dropdowns are filled
// (the stress check can't run without a material).
loadMaterials()
    .then(updateDisc)
    .catch(error => console.error("Could not load the materials:", error));
