const calculationResultStorageKey = "ring-calculation-result";
const calculationInputStorageKey = "ring-calculation-input";

const resultFields = {
  h1: document.getElementById("h1"),
  h2: document.getElementById("h2"),
  workpieceH: document.getElementById("workpieceH"),
  workpieceHWithSample: document.getElementById("workpieceHWithSample"),
  partOuterDiameter: document.getElementById("partOuterDiameter"),
  workpieceOuterDiameter: document.getElementById("workpieceOuterDiameter"),
  workpieceOuterDiameterWithSample: document.getElementById("workpieceOuterDiameterWithSample"),
  partInnerDiameter: document.getElementById("partInnerDiameter"),
  workpieceInnerDiameter: document.getElementById("workpieceInnerDiameter"),
  workpieceInnerDiameterWithSample: document.getElementById("workpieceInnerDiameterWithSample"),
  massWithoutSampleOuterNominal: document.getElementById("massWithoutSampleOuterNominal"),
  massWithoutSampleOuterNominalMeta: document.getElementById("massWithoutSampleOuterNominalMeta"),
  massWithoutSampleOuterMaximum: document.getElementById("massWithoutSampleOuterMaximum"),
  massWithoutSampleOuterMaximumMeta: document.getElementById("massWithoutSampleOuterMaximumMeta"),
  massWithoutSampleInnerNominal: document.getElementById("massWithoutSampleInnerNominal"),
  massWithoutSampleInnerNominalMeta: document.getElementById("massWithoutSampleInnerNominalMeta"),
  massWithoutSampleInnerMaximum: document.getElementById("massWithoutSampleInnerMaximum"),
  massWithoutSampleInnerMaximumMeta: document.getElementById("massWithoutSampleInnerMaximumMeta"),
  massWithoutSampleRingNominal: document.getElementById("massWithoutSampleRingNominal"),
  massWithoutSampleRingMaximum: document.getElementById("massWithoutSampleRingMaximum"),
  massWithSampleOuterNominal: document.getElementById("massWithSampleOuterNominal"),
  massWithSampleOuterNominalMeta: document.getElementById("massWithSampleOuterNominalMeta"),
  massWithSampleOuterMaximum: document.getElementById("massWithSampleOuterMaximum"),
  massWithSampleOuterMaximumMeta: document.getElementById("massWithSampleOuterMaximumMeta"),
  massWithSampleInnerNominal: document.getElementById("massWithSampleInnerNominal"),
  massWithSampleInnerNominalMeta: document.getElementById("massWithSampleInnerNominalMeta"),
  massWithSampleInnerMaximum: document.getElementById("massWithSampleInnerMaximum"),
  massWithSampleInnerMaximumMeta: document.getElementById("massWithSampleInnerMaximumMeta"),
  massWithSampleRingNominal: document.getElementById("massWithSampleRingNominal"),
  massWithSampleRingMaximum: document.getElementById("massWithSampleRingMaximum")
};

const drawingPreviews = {
  withoutSample: document.getElementById("drawing-without-sample"),
  withSample: document.getElementById("drawing-with-sample")
};

const storedInput = sessionStorage.getItem(calculationInputStorageKey);
const storedResult = sessionStorage.getItem(calculationResultStorageKey);

if (storedInput === null || storedResult === null) {
  window.location.replace("/");
} else {
  const result = JSON.parse(storedResult);

  renderResult(result);
}

function renderResult(result) {
  resultFields.h1.textContent = `${result.h1} мм`;
  resultFields.h2.textContent = `${result.h2} мм`;
  resultFields.workpieceH.textContent = formatRange(result.workpieceHBase, result.workpieceHDelta);
  resultFields.workpieceHWithSample.textContent = formatRange(result.workpieceHWithSampleBase, result.workpieceHWithSampleDelta);
  resultFields.partOuterDiameter.textContent = `${result.partOuterDiameter} мм`;
  resultFields.workpieceOuterDiameter.textContent = formatRange(result.workpieceOuterDiameterBase, result.workpieceOuterDiameterDelta);
  resultFields.workpieceOuterDiameterWithSample.textContent = formatRange(result.workpieceOuterDiameterWithSampleBase, result.workpieceOuterDiameterWithSampleDelta);
  resultFields.partInnerDiameter.textContent = `${result.partInnerDiameter} мм`;
  resultFields.workpieceInnerDiameter.textContent = formatRange(result.workpieceInnerDiameterBase, result.workpieceInnerDiameterDelta);
  resultFields.workpieceInnerDiameterWithSample.textContent = formatRange(result.workpieceInnerDiameterWithSampleBase, result.workpieceInnerDiameterWithSampleDelta);
  resultFields.massWithoutSampleOuterNominal.textContent = formatMass(result.massWithoutSample.outerNominal.mass);
  resultFields.massWithoutSampleOuterNominalMeta.textContent = formatMassMeta(result.massWithoutSample.outerNominal);
  resultFields.massWithoutSampleOuterMaximum.textContent = formatMass(result.massWithoutSample.outerMaximum.mass);
  resultFields.massWithoutSampleOuterMaximumMeta.textContent = formatMassMeta(result.massWithoutSample.outerMaximum);
  resultFields.massWithoutSampleInnerNominal.textContent = formatMass(result.massWithoutSample.innerNominal.mass);
  resultFields.massWithoutSampleInnerNominalMeta.textContent = formatMassMeta(result.massWithoutSample.innerNominal);
  resultFields.massWithoutSampleInnerMaximum.textContent = formatMass(result.massWithoutSample.innerMaximum.mass);
  resultFields.massWithoutSampleInnerMaximumMeta.textContent = formatMassMeta(result.massWithoutSample.innerMaximum);
  resultFields.massWithoutSampleRingNominal.textContent = formatMass(result.massWithoutSample.ringNominal);
  resultFields.massWithoutSampleRingMaximum.textContent = formatMass(result.massWithoutSample.ringMaximum);
  resultFields.massWithSampleOuterNominal.textContent = formatMass(result.massWithSample.outerNominal.mass);
  resultFields.massWithSampleOuterNominalMeta.textContent = formatMassMeta(result.massWithSample.outerNominal);
  resultFields.massWithSampleOuterMaximum.textContent = formatMass(result.massWithSample.outerMaximum.mass);
  resultFields.massWithSampleOuterMaximumMeta.textContent = formatMassMeta(result.massWithSample.outerMaximum);
  resultFields.massWithSampleInnerNominal.textContent = formatMass(result.massWithSample.innerNominal.mass);
  resultFields.massWithSampleInnerNominalMeta.textContent = formatMassMeta(result.massWithSample.innerNominal);
  resultFields.massWithSampleInnerMaximum.textContent = formatMass(result.massWithSample.innerMaximum.mass);
  resultFields.massWithSampleInnerMaximumMeta.textContent = formatMassMeta(result.massWithSample.innerMaximum);
  resultFields.massWithSampleRingNominal.textContent = formatMass(result.massWithSample.ringNominal);
  resultFields.massWithSampleRingMaximum.textContent = formatMass(result.massWithSample.ringMaximum);

  renderEngineeringDrawing(drawingPreviews.withoutSample, result.drawing.withoutSample);
  renderEngineeringDrawing(drawingPreviews.withSample, result.drawing.withSample);
}

function formatRange(baseValue, deltaValue) {
  return `${baseValue} ± ${deltaValue} мм`;
}

function formatMass(value) {
  return `${value.toFixed(3)} кг`;
}

function formatMassMeta(point) {
  return `D = ${point.diameter} мм, r = ${point.radius.toFixed(3)} мм, H = ${point.height} мм, V = ${point.volume.toFixed(3)} мм3`;
}

function renderEngineeringDrawing(svg, scenario) {
  if (!(svg instanceof SVGElement) || scenario === undefined) {
    return;
  }

  const left = scenario.centerX - scenario.halfHeight;
  const right = scenario.centerX + scenario.halfHeight;
  const top = scenario.centerY - scenario.outerHalfDiameter;
  const bottom = scenario.centerY + scenario.outerHalfDiameter;
  const innerTop = scenario.centerY - scenario.innerHalfDiameter;
  const innerBottom = scenario.centerY + scenario.innerHalfDiameter;
  const outerDimensionX = left - 34;
  const innerDimensionX = right + 30;
  const heightDimensionY = bottom + 34;
  const axisTop = top - 20;
  const axisBottom = bottom + 20;
  const axisLeft = left - 20;
  const axisRight = right + 20;

  svg.setAttribute("viewBox", `0 0 ${scenario.viewBoxWidth} ${scenario.viewBoxHeight}`);
  svg.innerHTML = `
    <defs>
      <marker id="${svg.id}-arrow" markerWidth="8" markerHeight="8" refX="4" refY="4" orient="auto-start-reverse">
        <path d="M 0 0 L 8 4 L 0 8 z" class="drawing-arrow"></path>
      </marker>
      <pattern id="${svg.id}-hatch" width="8" height="8" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">
        <line x1="0" y1="0" x2="0" y2="8" class="drawing-hatch"></line>
      </pattern>
    </defs>
    <rect width="${scenario.viewBoxWidth}" height="${scenario.viewBoxHeight}" rx="8" class="preview-bg"></rect>
    <line x1="${scenario.centerX}" y1="${axisTop}" x2="${scenario.centerX}" y2="${axisBottom}" class="drawing-axis"></line>
    <line x1="${axisLeft}" y1="${scenario.centerY}" x2="${axisRight}" y2="${scenario.centerY}" class="drawing-axis"></line>
    <rect x="${left}" y="${top}" width="${scenario.halfHeight * 2}" height="${scenario.outerHalfDiameter * 2}" class="drawing-body"></rect>
    <rect x="${left}" y="${top}" width="${scenario.halfHeight * 2}" height="${scenario.outerHalfDiameter - scenario.innerHalfDiameter}" class="drawing-section-fill" fill="url(#${svg.id}-hatch)"></rect>
    <rect x="${left}" y="${innerBottom}" width="${scenario.halfHeight * 2}" height="${scenario.outerHalfDiameter - scenario.innerHalfDiameter}" class="drawing-section-fill" fill="url(#${svg.id}-hatch)"></rect>
    <rect x="${left}" y="${innerTop}" width="${scenario.halfHeight * 2}" height="${scenario.innerHalfDiameter * 2}" class="drawing-hole"></rect>

    <line x1="${left}" y1="${top}" x2="${outerDimensionX}" y2="${top}" class="drawing-extension"></line>
    <line x1="${left}" y1="${bottom}" x2="${outerDimensionX}" y2="${bottom}" class="drawing-extension"></line>
    <line x1="${outerDimensionX}" y1="${top}" x2="${outerDimensionX}" y2="${bottom}" class="drawing-dimension" marker-start="url(#${svg.id}-arrow)" marker-end="url(#${svg.id}-arrow)"></line>
    <text x="${outerDimensionX - 10}" y="${scenario.centerY}" class="drawing-text" text-anchor="end">⌀${scenario.outerDiameterMm}</text>

    <line x1="${right}" y1="${innerTop}" x2="${innerDimensionX}" y2="${innerTop}" class="drawing-extension"></line>
    <line x1="${right}" y1="${innerBottom}" x2="${innerDimensionX}" y2="${innerBottom}" class="drawing-extension"></line>
    <line x1="${innerDimensionX}" y1="${innerTop}" x2="${innerDimensionX}" y2="${innerBottom}" class="drawing-dimension" marker-start="url(#${svg.id}-arrow)" marker-end="url(#${svg.id}-arrow)"></line>
    <text x="${innerDimensionX + 10}" y="${scenario.centerY}" class="drawing-text" text-anchor="start">⌀${scenario.innerDiameterMm}</text>

    <line x1="${left}" y1="${bottom}" x2="${left}" y2="${heightDimensionY}" class="drawing-extension"></line>
    <line x1="${right}" y1="${bottom}" x2="${right}" y2="${heightDimensionY}" class="drawing-extension"></line>
    <line x1="${left}" y1="${heightDimensionY}" x2="${right}" y2="${heightDimensionY}" class="drawing-dimension" marker-start="url(#${svg.id}-arrow)" marker-end="url(#${svg.id}-arrow)"></line>
    <text x="${scenario.centerX}" y="${heightDimensionY - 8}" class="drawing-text" text-anchor="middle">${scenario.heightMm}</text>

    <text x="${scenario.centerX}" y="22" text-anchor="middle" class="preview-caption">Размеры поковки: D, d, H</text>
  `;
}
