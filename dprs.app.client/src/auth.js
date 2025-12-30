export function loginFake() {
  localStorage.setItem("token", "fake-jwt-token");
}

export function logout() {
  localStorage.removeItem("token");
}

export function isLoggedIn() {
  return !!localStorage.getItem("token");
}
