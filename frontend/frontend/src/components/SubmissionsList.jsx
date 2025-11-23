import { useEffect, useState } from "react";

export default function SubmissionsList() {
  const [submissions, setSubmissions] = useState([]);
  const [q, setQ] = useState("");

  const load = async () => {
    const res = await fetch(`http://localhost:7295/api/submissions?q=${encodeURIComponent(q)}`);
    const json = await res.json();
    setSubmissions(json.items || json);
  };

  useEffect(() => { load(); }, []);

  const view = (s) => {
    alert(JSON.stringify(JSON.parse(s.jsonData || "{}"), null, 2));
  };

  const download = (id, attId) => {
    window.open(`http://localhost:7295/api/submissions/${id}/attachments/${attId}`, "_blank");
  };

  return (
    <div>
      <h2>Submissions</h2>
      <input value={q} onChange={(e)=>setQ(e.target.value)} placeholder="Search..." />
      <button onClick={load}>Search</button>

      <table border="1" cellPadding="6" style={{ marginTop: 10 }}>
        <thead>
          <tr><th>ID</th><th>Form</th><th>Created</th><th>Actions</th></tr>
        </thead>
        <tbody>
          {submissions.map(s => (
            <tr key={s.id}>
              <td>{s.id}</td>
              <td>{s.formName}</td>
              <td>{new Date(s.createdAt).toLocaleString()}</td>
              <td>
                <button onClick={() => view(s)}>View</button>
                {s.attachments?.map(a => (
                  <button key={a.id} onClick={() => download(s.id, a.id)}>
                    {a.fileName}
                  </button>
                ))}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
