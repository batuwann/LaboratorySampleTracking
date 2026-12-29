
import { useState } from "react";
import api from "./api";
import Login from "./Login";
import RequestList from "./RequestList";
import RequestDetails from "./RequestDetails";
import "./App.css";

const emptyForm = {
  companyName: "",
  sampleName: "",
  sampleType: "Food",
  sampleDescription: "",
  samplingDate: ""
};

function readUserFromToken(token) {
  try {
    const payload = JSON.parse(
      atob(token.split(".")[1].replace(/-/g, "+").replace(/_/g, "/"))
    );

    return {
      id: payload.nameid || payload.sub,
      fullName: payload.unique_name || payload.name || "",
      email: payload.email || "",
      role:
        payload.role ||
        payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"]
    };
  } catch {
    return null;
  }
}

function App() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [fullName, setFullName] = useState("");
  const [isRegister, setIsRegister] = useState(false);
  const [busy, setBusy] = useState(false);

  const [user, setUser] = useState(null);
  const [requests, setRequests] = useState([]);
  const [pageNumber, setPageNumber] = useState(1);
  const [totalPages, setTotalPages] = useState(1);

  const [selectedRequest, setSelectedRequest] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [formData, setFormData] = useState(emptyForm);

  async function loadRequests(page = 1) {
    try {
      const response = await api.get("/AnalysisRequests", {
        params: {
          pageNumber: page,
          pageSize: 5
        }
      });

      const data = response.data;
      const items = data.items || data.data || data.results || [];

      setRequests(items);
      setPageNumber(data.pageNumber || page);
      setTotalPages(
        data.totalPages ||
        Math.max(1, Math.ceil((data.totalCount || items.length) / 5))
      );
    } catch (error) {
      alert(error.response?.data?.message || "Could not load requests.");
    }
  }

  async function login() {
    setBusy(true);

    try {
      const response = await api.post("/auth/login", {
        email,
        password
      });

      const token = response.data.token || response.data.accessToken;

      if (!token) {
        throw new Error("Login response did not contain a token.");
      }

      localStorage.setItem("token", token);

      const loggedInUser = response.data.user || readUserFromToken(token);

      if (!loggedInUser?.role) {
        throw new Error("Could not read user role.");
      }

      setUser(loggedInUser);
      await loadRequests(1);
    } catch (error) {
      localStorage.removeItem("token");
      alert(error.response?.data?.message || error.message || "Login failed.");
    } finally {
      setBusy(false);
    }
  }

  async function register() {
    setBusy(true);

    try {
      await api.post("/auth/register", {
        fullName,
        email,
        password
      });

      alert("Registration successful. You can now log in.");
      setIsRegister(false);
      setPassword("");
    } catch (error) {
      alert(error.response?.data?.message || "Registration failed.");
    } finally {
      setBusy(false);
    }
  }

  async function createRequest(event) {
    event.preventDefault();

    try {
      await api.post("/AnalysisRequests", {
        ...formData,
        samplingDate: `${formData.samplingDate}T00:00:00Z`
      });

      setFormData(emptyForm);
      setShowForm(false);
      await loadRequests(1);
    } catch (error) {
      alert(error.response?.data?.message || "Could not create request.");
    }
  }

  async function openDetails(id) {
    try {
      const response = await api.get(`/AnalysisRequests/${id}`);
      setSelectedRequest(response.data);
    } catch (error) {
      alert(error.response?.data?.message || "Could not load details.");
    }
  }

  async function refreshDetails() {
    if (selectedRequest?.id) {
      await openDetails(selectedRequest.id);
    }
  }

  async function changeStatus(status) {
    try {
      await api.patch(
        `/AnalysisRequests/${selectedRequest.id}/status`,
        status,
        {
          headers: {
            "Content-Type": "application/json"
          }
        }
      );

      await refreshDetails();
      await loadRequests(pageNumber);
    } catch (error) {
      alert(error.response?.data?.message || "Could not change status.");
    }
  }

  function logout() {
    localStorage.removeItem("token");
    setUser(null);
    setRequests([]);
    setSelectedRequest(null);
    setPassword("");
  }

  if (!user) {
    return (
      <div className="app-shell">
        <Login
          email={email}
          setEmail={setEmail}
          password={password}
          setPassword={setPassword}
          fullName={fullName}
          setFullName={setFullName}
          isRegister={isRegister}
          setIsRegister={setIsRegister}
          login={login}
          register={register}
          busy={busy}
        />
      </div>
    );
  }

  return (
    <div className="app-shell">
      <header className="topbar">
        <div>
          <h1>Laboratory Sample Tracking</h1>
          <p className="muted">
            {user.fullName || user.email} · {user.role}
          </p>
        </div>

        <button className="secondary" onClick={logout}>
          Logout
        </button>
      </header>

      {selectedRequest ? (
        <RequestDetails
          request={selectedRequest}
          user={user}
          api={api}
          goBack={() => setSelectedRequest(null)}
          refresh={refreshDetails}
          changeStatus={changeStatus}
        />
      ) : (
        <RequestList
          requests={requests}
          pageNumber={pageNumber}
          totalPages={totalPages}
          loadRequests={loadRequests}
          openDetails={openDetails}
          user={user}
          showForm={showForm}
          setShowForm={setShowForm}
          createRequest={createRequest}
          formData={formData}
          setFormData={setFormData}
        />
      )}
    </div>
  );
}

export default App;
