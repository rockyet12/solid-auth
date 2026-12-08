const state = {
  accessToken: null,
  refreshToken: null,
  user: null
};

const message = document.getElementById("message");
const sessionCard = document.getElementById("session");
const profileOutput = document.getElementById("profile-output");

const api = {
  async post(path, body, token) {
    const response = await fetch(`/api/${path}`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        ...(token ? { Authorization: `Bearer ${token}` } : {})
      },
      body: JSON.stringify(body)
    });

    if (response.status === 204) {
      return null;
    }

    const data = await response.json().catch(() => null);
    if (!response.ok) {
      throw new Error(data?.detail ?? "No se pudo completar la operación.");
    }
    return data;
  }
};

function setMessage(text, kind = "") {
  message.textContent = text;
  message.className = `message ${kind}`;
}

function showSession(response) {
  state.accessToken = response.accessToken;
  state.refreshToken = response.refreshToken;
  state.user = response.user;

  document.getElementById("session-user").textContent = state.user.email;
  document.getElementById("session-role").textContent = state.user.role;
  sessionCard.hidden = false;
  profileOutput.hidden = true;
}

function clearSession() {
  state.accessToken = null;
  state.refreshToken = null;
  state.user = null;
  sessionCard.hidden = true;
}

function withPending(button, task) {
  return async (event) => {
    event.preventDefault();
    button.disabled = true;
    setMessage("");
    try {
      await task();
    } catch (error) {
      setMessage(error.message, "error");
    } finally {
      button.disabled = false;
    }
  };
}

function formValues(form) {
  const data = new FormData(form);
  return { email: data.get("email"), password: data.get("password") };
}

document.querySelectorAll(".tab").forEach((tab) => {
  tab.addEventListener("click", () => {
    document.querySelectorAll(".tab").forEach((item) => item.classList.toggle("is-active", item === tab));
    document.querySelectorAll(".form").forEach((form) => form.classList.toggle("is-active", form.dataset.view === tab.dataset.view));
    setMessage("");
  });
});

const loginForm = document.getElementById("login-form");
loginForm.addEventListener("submit", withPending(loginForm.querySelector("button"), async () => {
  const response = await api.post("auth/login", formValues(loginForm));
  showSession(response);
  setMessage("Sesión iniciada.", "ok");
}));

const registerForm = document.getElementById("register-form");
registerForm.addEventListener("submit", withPending(registerForm.querySelector("button"), async () => {
  const response = await api.post("auth/register", formValues(registerForm));
  showSession(response);
  setMessage("Cuenta creada y sesión iniciada.", "ok");
}));

document.getElementById("profile-button").addEventListener("click", async (event) => {
  const button = event.currentTarget;
  button.disabled = true;
  try {
    const response = await fetch("/api/profile", {
      headers: { Authorization: `Bearer ${state.accessToken}` }
    });
    const data = await response.json();
    profileOutput.textContent = JSON.stringify(data, null, 2);
    profileOutput.hidden = false;
  } catch {
    setMessage("No se pudo consultar el perfil.", "error");
  } finally {
    button.disabled = false;
  }
});

document.getElementById("logout-button").addEventListener("click", withPending(
  document.getElementById("logout-button"),
  async () => {
    if (state.refreshToken) {
      await api.post("auth/logout", { refreshToken: state.refreshToken });
    }
    clearSession();
    setMessage("Sesión cerrada.", "ok");
  }
));
