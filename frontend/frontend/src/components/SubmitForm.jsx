import { useState } from "react";

export default function SubmitForm() {
  const [form, setForm] = useState({
    name: "",
    email: "",
    product: "",
    deliveryDate: "",
    priority: "low",
    terms: false
  });
  const [files, setFiles] = useState([]);

  const update = (e) => {
    const { name, value, type, checked } = e.target;
    setForm({ ...form, [name]: type === "checkbox" ? checked : value });
  };

  const submit = async () => {
    if (!form.name || !form.email || !form.terms) {
      alert("Please fill required fields");
      return;
    }

    const fd = new FormData();
    fd.append("FormName", "exampleContact");
    Object.entries(form).forEach(([k, v]) => fd.append(k, v));
    files.forEach((f) => fd.append("files", f));

    console.log(fd);
    const res = await fetch("https://localhost:7295/api/submissions", {
      method: "POST",
      body: fd
    });

    if (res.ok) {
      alert("Submitted!");
      setForm({ name: "", email: "", product: "", deliveryDate: "", priority: "low", terms: false });
      setFiles([]);
    } else {
      alert("Error submitting form");
    }
  };

  return (
    <div>
      <h2>Submit Form</h2>
      <input name="name" placeholder="Name *" value={form.name} onChange={update} /><br/>
      <input name="email" placeholder="Email *" value={form.email} onChange={update} /><br/>

      <select name="product" value={form.product} onChange={update}>
        <option value="">Select product</option>
        <option value="Standard">Standard</option>
        <option value="Premium">Premium</option>
      </select><br/>

      <input type="date" name="deliveryDate" value={form.deliveryDate} onChange={update} /><br/>

      <label>
        <input type="radio" name="priority" value="low" checked={form.priority === "low"} onChange={update} />
        Low
      </label>
      <label>
        <input type="radio" name="priority" value="high" checked={form.priority === "high"} onChange={update} />
        High
      </label>
      <br/>

      <label>
        <input type="checkbox" name="terms" checked={form.terms} onChange={update} />
        I agree *
      </label>
      <br/>

      <input type="file" multiple onChange={(e)=>setFiles([...e.target.files])} /><br/>

      <button onClick={submit}>Send</button>
    </div>
  );
}
