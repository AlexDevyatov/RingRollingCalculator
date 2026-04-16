const form = document.getElementById("calculation-form");
const statusElement = document.getElementById("status");
const recommendationElement = document.getElementById("recommendation");
const xInput = form.elements.namedItem("x");
const zOutput = document.getElementById("derived-z");

const resultFields = {
  h1: document.getElementById("h1"),
  h2: document.getElementById("h2"),
  finalInnerDiameter: document.getElementById("finalInnerDiameter"),
  averageDiameter: document.getElementById("averageDiameter"),
  radialReduction: document.getElementById("radialReduction"),
  estimatedVolume: document.getElementById("estimatedVolume"),
  allowance: document.getElementById("allowance"),
  limitDeviation: document.getElementById("limitDeviation")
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
  resultFields.h1.textContent = `${result.h1.toFixed(2)} мм`;
  resultFields.h2.textContent = `${result.h2.toFixed(2)} мм`;
  resultFields.finalInnerDiameter.textContent = `${result.finalInnerDiameterMm.toFixed(2)} мм`;
  resultFields.averageDiameter.textContent = `${result.averageDiameterMm.toFixed(2)} мм`;
  resultFields.radialReduction.textContent = `${result.radialReductionPercent.toFixed(2)} %`;
  resultFields.estimatedVolume.textContent = `${result.estimatedVolumeMm3.toFixed(2)} мм3`;
  resultFields.allowance.textContent = result.allowance.toFixed(2);
  resultFields.limitDeviation.textContent = result.limitDeviation.toFixed(2);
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
