
function RequestList({
  requests,
  pageNumber,
  totalPages,
  loadRequests,
  openDetails,
  user,
  showForm,
  setShowForm,
  createRequest,
  formData,
  setFormData
}) {
  return (
    <section className="panel">
      <div className="section-heading">
        <h2>Analysis Requests</h2>

        <div className="actions">
          <button
            className="secondary"
            onClick={() => loadRequests(pageNumber)}
          >
            Refresh
          </button>

          {user.role === "Company" && (
            <button onClick={() => setShowForm(!showForm)}>
              {showForm ? "Close Form" : "New Analysis Request"}
            </button>
          )}
        </div>
      </div>

      {showForm && user.role === "Company" && (
        <form className="request-form" onSubmit={createRequest}>
          <label>
            Company Name
            <input
              value={formData.companyName}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  companyName: e.target.value
                })
              }
              required
            />
          </label>

          <label>
            Sample Name
            <input
              value={formData.sampleName}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  sampleName: e.target.value
                })
              }
              required
            />
          </label>

          <label>
            Sample Type
            <select
              value={formData.sampleType}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  sampleType: e.target.value
                })
              }
            >
              <option value="Food">Food</option>
              <option value="Water">Water</option>
              <option value="Soil">Soil</option>
            </select>
          </label>

          <label>
            Sample Description
            <textarea
              value={formData.sampleDescription}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  sampleDescription: e.target.value
                })
              }
              required
            />
          </label>

          <label>
            Sampling Date
            <input
              type="date"
              value={formData.samplingDate}
              onChange={(e) =>
                setFormData({
                  ...formData,
                  samplingDate: e.target.value
                })
              }
              required
            />
          </label>

          <button type="submit">Create Request</button>
        </form>
      )}

      {requests.length === 0 ? (
        <p className="muted">No analysis requests found.</p>
      ) : (
        <div className="request-list">
          {requests.map((request) => (
            <article className="request-card" key={request.id}>
              <div>
                <h3>{request.sampleName}</h3>
                <p>{request.companyName}</p>
                <span className="status">{request.status}</span>
              </div>

              <button
                className="secondary"
                onClick={() => openDetails(request.id)}
              >
                View Details
              </button>
            </article>
          ))}
        </div>
      )}

      <div className="pagination">
        <button
          className="secondary"
          disabled={pageNumber <= 1}
          onClick={() => loadRequests(pageNumber - 1)}
        >
          Previous
        </button>

        <span>
          Page {pageNumber} / {Math.max(totalPages, 1)}
        </span>

        <button
          className="secondary"
          disabled={pageNumber >= totalPages}
          onClick={() => loadRequests(pageNumber + 1)}
        >
          Next
        </button>
      </div>
    </section>
  );
}

export default RequestList;
