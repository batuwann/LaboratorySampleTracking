
function Login({
  email,
  setEmail,
  password,
  setPassword,
  fullName,
  setFullName,
  isRegister,
  setIsRegister,
  login,
  register,
  busy
}) {
  function handleSubmit(event) {
    event.preventDefault();

    if (isRegister) {
      register();
    } else {
      login();
    }
  }

  return (
    <main className="auth-card">
      <h1>Laboratory Sample Tracking</h1>

      <p className="muted">
        {isRegister
          ? "Create a company account"
          : "Sign in to your account"}
      </p>

      <form onSubmit={handleSubmit} className="form-stack">
        {isRegister && (
          <label>
            Full Name
            <input
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
              required
            />
          </label>
        )}

        <label>
          Email
          <input
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
        </label>

        <label>
          Password
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />
        </label>

        <button type="submit" disabled={busy}>
          {busy
            ? "Please wait..."
            : isRegister
              ? "Register"
              : "Login"}
        </button>
      </form>

      <button
        className="secondary full-width"
        onClick={() => setIsRegister(!isRegister)}
        disabled={busy}
      >
        {isRegister ? "Back to Login" : "Create Account"}
      </button>
    </main>
  );
}

export default Login;
