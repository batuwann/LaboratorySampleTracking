
import { useEffect, useRef } from "react";
import {
  HubConnectionBuilder,
  LogLevel
} from "@microsoft/signalr";

function RequestDetails({
  request,
  user,
  api,
  goBack,
  refresh,
  changeStatus
}) {
  const refreshRef = useRef(refresh);

  useEffect(() => {
    refreshRef.current = refresh;
  }, [refresh]);

  useEffect(() => {
    if (!request?.id) return;

    let isActive = true;

    const connection = new HubConnectionBuilder()
      .withUrl("/hubs/analysis", {
        accessTokenFactory: () =>
          localStorage.getItem("token") || ""
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    async function joinRequestGroup() {
      await connection.invoke("JoinRequestGroup", request.id);
    }

    connection.on("AnalysisUpdated", async () => {
      await refreshRef.current();
    });

    connection.on("StatusChanged", async () => {
      await refreshRef.current();
    });

    connection.onreconnected(async () => {
      if (!isActive) return;

      try {
        await joinRequestGroup();
        await refreshRef.current();
      } catch (error) {
        console.error("Could not rejoin request group:", error);
      }
    });

    async function startConnection() {
      try {
        await connection.start();

        if (isActive) {
          await joinRequestGroup();
        }
      } catch (error) {
        console.error("SignalR connection error:", error);
      }
    }

    startConnection();

    return () => {
      isActive = false;
      connection.stop();
    };
  }, [request.id]);

  async function addUpdate(event) {
    event.preventDefault();

    const form = event.currentTarget;

    try {
      await api.post(
        `/AnalysisRequests/${request.id}/updates`,
        {
          stageName: form.stageName.value,
          measurementParameter: form.measurementParameter.value,
          measurementValue: form.measurementValue.value,
          measurementUnit: form.measurementUnit.value,
          note: form.note.value
        }
      );

      form.reset();
      await refreshRef.current();
    } catch (error) {
      alert(
        error.response?.data?.message ||
        "Could not add laboratory update."
      );
    }
  }

  return (
    <section className="panel">
      <div className="section-heading">
        <h2>Analysis Details</h2>

        <button className="secondary" onClick={goBack}>
          Back to Requests
        </button>
      </div>

      <div className="details-grid">
        <p>
          <strong>Sample:</strong> {request.sampleName}
        </p>

        <p>
          <strong>Company:</strong> {request.companyName}
        </p>

        <p>
          <strong>Type:</strong> {request.sampleType}
        </p>

        <p>
          <strong>Sampling Date:</strong>{" "}
          {request.samplingDate
            ? new Date(request.samplingDate).toLocaleDateString()
            : "-"}
        </p>

        <p>
          <strong>Status:</strong>{" "}
          <span className="status">{request.status}</span>
        </p>

        {request.resultSummary && (
          <p>
            <strong>Result:</strong> {request.resultSummary}
          </p>
        )}

        {request.sampleDescription && (
          <p className="wide">
            <strong>Description:</strong>{" "}
            {request.sampleDescription}
          </p>
        )}
      </div>

      {user.role === "LabExpert" && (
        <div className="status-actions">
          <strong>Change Status:</strong>

          {request.status === "Pending" && (
            <button onClick={() => changeStatus("Accepted")}>
              Accept
            </button>
          )}

          {request.status === "Accepted" && (
            <button onClick={() => changeStatus("InProgress")}>
              Start Analysis
            </button>
          )}

          {request.status === "InProgress" && (
            <button onClick={() => changeStatus("Completed")}>
              Complete
            </button>
          )}
        </div>
      )}

      <h3>Laboratory Updates</h3>

      {!request.updates?.length ? (
        <p className="muted">
          No laboratory updates yet.
        </p>
      ) : (
        <div className="update-list">
          {request.updates.map((update) => (
            <article className="update-card" key={update.id}>
              <strong>{update.stageName}</strong>

              <p>
                {update.measurementParameter}:{" "}
                {update.measurementValue}{" "}
                {update.measurementUnit}
              </p>

              <p>{update.note}</p>

              <small>
                {update.createdAt
                  ? new Date(update.createdAt).toLocaleString()
                  : ""}
              </small>
            </article>
          ))}
        </div>
      )}

      {user.role === "LabExpert" &&
        request.status === "InProgress" && (
          <>
            <h3>Add Measurement</h3>

            <form
              className="request-form"
              onSubmit={addUpdate}
            >
              <label>
                Stage Name
                <input name="stageName" required />
              </label>

              <label>
                Measurement Parameter
                <input
                  name="measurementParameter"
                  required
                />
              </label>

              <label>
                Measurement Value
                <input name="measurementValue" required />
              </label>

              <label>
                Measurement Unit
                <input name="measurementUnit" />
              </label>

              <label>
                Note
                <textarea name="note" required />
              </label>

              <button type="submit">Add Update</button>
            </form>
          </>
        )}
    </section>
  );
}

export default RequestDetails;
