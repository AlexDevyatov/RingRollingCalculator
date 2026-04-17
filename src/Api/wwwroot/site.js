const form = document.getElementById("calculation-form");
const xInput = form.elements.namedItem("x");
const zOutput = document.getElementById("derived-z");
const submitButton = form.querySelector('button[type="submit"]');
const formErrorElement = document.getElementById("form-error");
const calculationInputStorageKey = "ring-calculation-input";
const calculationResultStorageKey = "ring-calculation-result";

restoreFormValues();
syncDerivedFields();
xInput.addEventListener("input", syncDerivedFields);

form.addEventListener("submit", async (event) => {
  event.preventDefault();

  setFormError("");
  setSubmitState(true);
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

    sessionStorage.setItem(calculationInputStorageKey, JSON.stringify(payload));
    sessionStorage.setItem(calculationResultStorageKey, JSON.stringify(body));
    window.location.assign("/results.html");
  } catch (error) {
    setFormError(error instanceof Error ? error.message : "Не удалось выполнить расчет.");
    setSubmitState(false);
  }
});

function syncDerivedFields() {
  const xValue = Number(xInput.value);
  const zValue = Number.isFinite(xValue) ? Math.max(xValue - 1, 0) : 0;

  zOutput.value = zValue.toString();
  zOutput.textContent = zValue.toString();
}

function restoreFormValues() {
  const storedInput = sessionStorage.getItem(calculationInputStorageKey);

  if (storedInput === null) {
    return;
  }

  const values = JSON.parse(storedInput);

  for (const [key, value] of Object.entries(values)) {
    const field = form.elements.namedItem(key);

    if (field instanceof HTMLInputElement) {
      field.value = String(value);
    }
  }
}

function setFormError(value) {
  if (formErrorElement === null) {
    return;
  }

  formErrorElement.textContent = value;
  formErrorElement.hidden = value.length === 0;
}

function setSubmitState(isSubmitting) {
  if (!(submitButton instanceof HTMLButtonElement)) {
    return;
  }

  submitButton.disabled = isSubmitting;
  submitButton.textContent = isSubmitting ? "Выполняется расчет..." : "Выполнить расчет";
}
