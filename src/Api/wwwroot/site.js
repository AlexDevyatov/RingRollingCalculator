const form = document.getElementById("calculation-form");
const statusElement = document.getElementById("status");
const recommendationElement = document.getElementById("recommendation");

const resultFields = {
  finalInnerDiameter: document.getElementById("finalInnerDiameter"),
  averageDiameter: document.getElementById("averageDiameter"),
  radialReduction: document.getElementById("radialReduction"),
  estimatedVolume: document.getElementById("estimatedVolume")
};

const ringPreview = {
  svg: document.getElementById("ring-preview"),
  outer: document.getElementById("outer-ring"),
  inner: document.getElementById("inner-ring")
};

form.addEventListener("submit", async (event) => {
  event.preventDefault();

  statusElement.textContent = "Calculating...";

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
      const errorMessage = body?.errors?.input?.[0] ?? "Calculation failed.";
      throw new Error(errorMessage);
    }

    renderResult(body);
    statusElement.textContent = "Calculation complete.";
  } catch (error) {
    statusElement.textContent = "Calculation failed.";
    recommendationElement.textContent = error.message;
  }
});

function renderResult(result) {
  resultFields.finalInnerDiameter.textContent = `${result.finalInnerDiameterMm.toFixed(2)} mm`;
  resultFields.averageDiameter.textContent = `${result.averageDiameterMm.toFixed(2)} mm`;
  resultFields.radialReduction.textContent = `${result.radialReductionPercent.toFixed(2)} %`;
  resultFields.estimatedVolume.textContent = `${result.estimatedVolumeMm3.toFixed(2)} mm3`;
  recommendationElement.textContent = result.recommendation;

  ringPreview.svg.setAttribute("viewBox", `0 0 ${result.drawing.viewBoxSize} ${result.drawing.viewBoxSize}`);
  ringPreview.outer.setAttribute("cx", result.drawing.center);
  ringPreview.outer.setAttribute("cy", result.drawing.center);
  ringPreview.outer.setAttribute("r", result.drawing.outerRadius);
  ringPreview.inner.setAttribute("cx", result.drawing.center);
  ringPreview.inner.setAttribute("cy", result.drawing.center);
  ringPreview.inner.setAttribute("r", result.drawing.innerRadius);
}
