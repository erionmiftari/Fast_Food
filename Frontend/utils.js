(function bootstrapUtilities() {
  const API_ROOT = "http://localhost:5000/api";
  const API_HOST = "http://localhost:5000";
  const SESSION_KEY = "airbnb.session";
  const THEME_KEY = "airbnb.theme";

  function getSession() {
    const raw = sessionStorage.getItem(SESSION_KEY);
    if (!raw) {
      return null;
    }

    try {
      return JSON.parse(raw);
    } catch {
      return null;
    }
  }

  function setSession(session) {
    sessionStorage.setItem(SESSION_KEY, JSON.stringify(session));
  }

  function clearSession() {
    sessionStorage.removeItem(SESSION_KEY);
  }

  function resolveApiUrl(path) {
    return path.startsWith("http") ? path : `${API_ROOT}${path}`;
  }

  function resolveAssetUrl(path) {
    if (!path) {
      return "";
    }

    return path.startsWith("http") ? path : `${API_HOST}${path}`;
  }

  async function apiRequest(path, options = {}) {
    const headers = new Headers(options.headers || {});
    const session = getSession();

    if (session?.token && !headers.has("Authorization")) {
      headers.set("Authorization", `Bearer ${session.token}`);
    }

    if (options.body && !(options.body instanceof FormData) && !headers.has("Content-Type")) {
      headers.set("Content-Type", "application/json");
    }

    const response = await fetch(resolveApiUrl(path), {
      ...options,
      headers
    });

    const contentType = response.headers.get("content-type") || "";
    const isJson = contentType.includes("application/json");
    const payload = isJson ? await response.json().catch(() => null) : null;

    if (!response.ok) {
      throw new Error(payload?.message || payload?.error || `Request failed (${response.status})`);
    }

    return payload;
  }

  function formatCurrency(value) {
    return new Intl.NumberFormat("en-US", {
      style: "currency",
      currency: "USD",
      maximumFractionDigits: 0
    }).format(Number(value) || 0);
  }

  function formatDate(value) {
    if (!value) {
      return "Not available";
    }

    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
      return "Not available";
    }

    return new Intl.DateTimeFormat("en-US", {
      month: "short",
      day: "numeric",
      year: "numeric"
    }).format(date);
  }

  function fileSizeLabel(bytes) {
    const size = Number(bytes) || 0;
    if (size >= 1024 * 1024) {
      return `${(size / 1024 / 1024).toFixed(1)} MB`;
    }

    return `${Math.max(1, Math.round(size / 1024))} KB`;
  }

  function setButtonLoading(button, isLoading) {
    if (!button) {
      return;
    }

    if (isLoading) {
      if (!button.dataset.originalLabel) {
        button.dataset.originalLabel = button.textContent;
      }

      button.disabled = true;
      button.classList.add("is-loading");
      button.textContent = button.dataset.loadingLabel || "Working...";
      return;
    }

    button.disabled = false;
    button.classList.remove("is-loading");
    if (button.dataset.originalLabel) {
      button.textContent = button.dataset.originalLabel;
    }
  }

  function showToast(message, type = "success", title = type === "error" ? "Something went wrong" : "Done") {
    const root = document.getElementById("toast-root");
    if (!root) {
      return;
    }

    const toast = document.createElement("article");
    toast.className = `toast ${type}`;
    toast.innerHTML = `
      <strong>${title}</strong>
      <span>${message}</span>
    `;

    root.appendChild(toast);
    window.setTimeout(() => {
      toast.remove();
    }, 3600);
  }

  function restoreTheme() {
    const storedTheme = localStorage.getItem(THEME_KEY) || "dark";
    applyTheme(storedTheme);
  }

  function applyTheme(theme) {
    document.body.dataset.theme = theme === "dark" ? "dark" : "light";
    localStorage.setItem(THEME_KEY, document.body.dataset.theme);

    const themeToggle = document.getElementById("theme-toggle");
    if (themeToggle) {
      themeToggle.textContent = document.body.dataset.theme === "dark"
        ? "Use light theme"
        : "Use dark theme";
    }
  }

  function toggleTheme() {
    const nextTheme = document.body.dataset.theme === "dark" ? "light" : "dark";
    applyTheme(nextTheme);
  }

  function showConfirm({
    title = "Please confirm",
    message = "Are you sure you want to continue?",
    confirmText = "Confirm",
    cancelText = "Cancel",
    tone = "default"
  }) {
    return new Promise((resolve) => {
      const overlay = document.createElement("div");
      overlay.className = "modal";
      overlay.innerHTML = `
        <div class="modal-backdrop"></div>
        <section class="modal-panel" style="max-width: 34rem;">
          <div class="modal-copy" style="padding: 0.75rem;">
            <span class="eyebrow">Confirmation</span>
            <h3>${title}</h3>
            <p>${message}</p>
            <div class="form-actions">
              <button type="button" class="${tone === "danger" ? "btn-ghost" : "btn-secondary"}" data-confirm-cancel>${cancelText}</button>
              <button type="button" class="${tone === "danger" ? "btn-primary" : "btn-primary"}" data-confirm-accept>${confirmText}</button>
            </div>
          </div>
        </section>
      `;

      const cleanup = (value) => {
        overlay.remove();
        resolve(value);
      };

      overlay.querySelector("[data-confirm-cancel]").addEventListener("click", () => cleanup(false));
      overlay.querySelector("[data-confirm-accept]").addEventListener("click", () => cleanup(true));
      overlay.querySelector(".modal-backdrop").addEventListener("click", () => cleanup(false));

      document.body.appendChild(overlay);
    });
  }

  window.AirbnbApp = {
    API_ROOT,
    API_HOST,
    SESSION_KEY,
    getSession,
    setSession,
    clearSession,
    apiRequest,
    formatCurrency,
    formatDate,
    fileSizeLabel,
    resolveAssetUrl,
    setButtonLoading,
    showToast,
    showConfirm,
    restoreTheme,
    toggleTheme,
    applyTheme
  };

  restoreTheme();
})();
