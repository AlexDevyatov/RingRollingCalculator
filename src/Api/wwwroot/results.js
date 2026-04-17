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
  workpieceInnerDiameterWithSample: document.getElementById("workpieceInnerDiameterWithSample")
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
