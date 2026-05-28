(function bootstrapAuth() {
  const App = window.AirbnbApp;
  const Dashboard = window.AirbnbDashboard;

  const refs = {
    loginScreen: document.getElementById("login-screen"),
    dashboard: document.getElementById("dashboard"),
    loginForm: document.getElementById("login-form"),
    registerForm: document.getElementById("register-form"),
    loginError: document.getElementById("login-error"),
    logoutBtn: document.getElementById("logout-btn"),
    userBadge: document.getElementById("user-badge"),
    authTabLogin: document.getElementById("auth-tab-login"),
    authTabRegister: document.getElementById("auth-tab-register")
  };

  function showInlineFeedback(message, isError = false) {
    refs.loginError.textContent = message;
    refs.loginError.style.color = isError ? "var(--danger)" : "var(--success)";
  }

  function clearInlineFeedback() {
    refs.loginError.textContent = "";
  }

  function setAuthTab(mode) {
    const isLogin = mode === "login";
    refs.authTabLogin.classList.toggle("active", isLogin);
    refs.authTabRegister.classList.toggle("active", !isLogin);
    refs.loginForm.classList.toggle("active", isLogin);
    refs.registerForm.classList.toggle("active", !isLogin);
    clearInlineFeedback();
  }

  function showDashboard(session) {
    refs.userBadge.textContent = session.username;
    refs.loginScreen.classList.add("hidden");
    refs.dashboard.classList.remove("hidden");
    Dashboard.initializeSession();
  }

  function showLogin() {
    refs.loginScreen.classList.remove("hidden");
    refs.dashboard.classList.add("hidden");
    refs.loginForm.reset();
    refs.registerForm.reset();
    clearInlineFeedback();
    setAuthTab("login");
    Dashboard.clearSessionUI();
  }

  async function submitAuth(path, payload) {
    return App.apiRequest(path, {
      method: "POST",
      body: JSON.stringify(payload)
    });
  }

  refs.loginForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const submitButton = refs.loginForm.querySelector("button[type='submit']");
    App.setButtonLoading(submitButton, true);

    try {
      const payload = {
        username: document.getElementById("login-username").value.trim(),
        password: document.getElementById("login-password").value
      };

      const session = await submitAuth("/auth/login", payload);
      App.setSession(session);
      clearInlineFeedback();
      showDashboard(session);
      App.showToast("Signed in successfully.");
    } catch (error) {
      showInlineFeedback(error.message, true);
    } finally {
      App.setButtonLoading(submitButton, false);
    }
  });

  refs.registerForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const submitButton = refs.registerForm.querySelector("button[type='submit']");
    App.setButtonLoading(submitButton, true);

    try {
      const payload = {
        username: document.getElementById("register-username").value.trim(),
        password: document.getElementById("register-password").value
      };

      const session = await submitAuth("/auth/register", payload);
      App.setSession(session);
      clearInlineFeedback();
      showDashboard(session);
      App.showToast("Account created and signed in.");
    } catch (error) {
      showInlineFeedback(error.message, true);
    } finally {
      App.setButtonLoading(submitButton, false);
    }
  });

  refs.logoutBtn.addEventListener("click", () => {
    App.clearSession();
    showLogin();
    App.showToast("You have been signed out.");
  });

  refs.authTabLogin.addEventListener("click", () => setAuthTab("login"));
  refs.authTabRegister.addEventListener("click", () => setAuthTab("register"));

  const existingSession = App.getSession();
  if (existingSession?.token && existingSession?.expiresAtUtc) {
    const expiresAt = new Date(existingSession.expiresAtUtc);
    if (!Number.isNaN(expiresAt.getTime()) && expiresAt.getTime() > Date.now()) {
      showDashboard(existingSession);
    } else {
      App.clearSession();
      showLogin();
    }
  } else {
    showLogin();
  }
})();
