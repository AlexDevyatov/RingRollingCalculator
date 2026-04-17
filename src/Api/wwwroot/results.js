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

const ringPreview = {
  svg: document.getElementById("ring-preview"),
  outer: document.getElementById("outer-ring"),
  inner: document.getElementById("inner-ring")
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

  ringPreview.svg.setAttribute("viewBox", `0 0 ${result.drawing.viewBoxSize} ${result.drawing.viewBoxSize}`);
  ringPreview.outer.setAttribute("cx", result.drawing.center);
  ringPreview.outer.setAttribute("cy", result.drawing.center);
  ringPreview.outer.setAttribute("r", result.drawing.outerRadius);
  ringPreview.inner.setAttribute("cx", result.drawing.center);
  ringPreview.inner.setAttribute("cy", result.drawing.center);
  ringPreview.inner.setAttribute("r", result.drawing.innerRadius);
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
