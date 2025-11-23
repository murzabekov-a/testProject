import { useState } from 'react'
import SubmitForm from "./components/SubmitForm";
import SubmissionsList from "./components/SubmissionsList";
import './App.css'

function App() {
  const [count, setCount] = useState(0)
const [view, setView] = useState("form");
  return (
    <>
      <div style={{ padding: 20 }}>
      <button onClick={() => setView("form")}>Submit Form</button>
      <button onClick={() => setView("list")}>View Submissions</button>

      {view === "form" && <SubmitForm />}
      {view === "list" && <SubmissionsList />}
    </div>
    </>
  )
}

export default App
