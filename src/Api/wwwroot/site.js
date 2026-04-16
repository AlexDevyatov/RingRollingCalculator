const form = document.getElementById("calculation-form");
const statusElement = document.getElementById("status");
const recommendationElement = document.getElementById("recommendation");
const xInput = form.elements.namedItem("x");
const zOutput = document.getElementById("derived-z");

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

syncDerivedFields();
xInput.addEventListener("input", syncDerivedFields);

form.addEventListener("submit", async (event) => {
  event.preventDefault();

  statusElement.textContent = "Выполняется расчет...";
  syncDerivedFields();

  const formData = new FormData(form);
  const payload = Object.fromEntries(formData.entries());

  for (const [key, value] of Object.entries(payload)) {
    payload[key] = Number(value);
  }

  try {
    const response = await fetch("/api/calculate", {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify(payload)
    });

    const body = await response.json();

    if (!response.ok) {
      const errorMessage = body?.errors?.input?.[0] ?? "Не удалось выполнить расчет.";
      throw new Error(errorMessage);
    }

    renderResult(body);
    statusElement.textContent = "Расчет завершен.";
  } catch (error) {
    statusElement.textContent = "Ошибка расчета.";
    recommendationElement.textContent = error.message;
  }
});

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
  recommendationElement.textContent = result.recommendation;

  ringPreview.svg.setAttribute("viewBox", `0 0 ${result.drawing.viewBoxSize} ${result.drawing.viewBoxSize}`);
  ringPreview.outer.setAttribute("cx", result.drawing.center);
  ringPreview.outer.setAttribute("cy", result.drawing.center);
  ringPreview.outer.setAttribute("r", result.drawing.outerRadius);
  ringPreview.inner.setAttribute("cx", result.drawing.center);
  ringPreview.inner.setAttribute("cy", result.drawing.center);
  ringPreview.inner.setAttribute("r", result.drawing.innerRadius);
}

function syncDerivedFields() {
  const xValue = Number(xInput.value);
  const zValue = Number.isFinite(xValue) ? Math.max(xValue - 1, 0) : 0;

  zOutput.value = zValue.toString();
  zOutput.textContent = zValue.toString();
}

function formatRange(baseValue, deltaValue) {
  return `${baseValue} ± ${deltaValue} мм`;
}
