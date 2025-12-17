import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import "../Styles/Admin.css";

export default function AdminPanel() {
  const [libros, setLibros] = useState([]);
  const [loading, setLoading] = useState(true);
  const [editing, setEditing] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const navigate = useNavigate();

  useEffect(() => {
    fetchLibros();
  }, []);

  const fetchLibros = async () => {
    setLoading(true);
    try {
      const res = await fetch("http://localhost:5072/api/Libros");
      const data = await res.json();
      setLibros(data);
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id) => {
    if (!confirm('Eliminar libro?')) return;
    try {
      const token = localStorage.getItem('token');
      const res = await fetch(`http://localhost:5072/api/Libros/${id}`, {
        method: 'DELETE',
        headers: { 'Authorization': `Bearer ${token}` }
      });
      if (!res.ok) throw new Error('Error al eliminar');
      fetchLibros();
    } catch (err) {
      alert(err.message);
    }
  };

  return (
    <div className="admin-page">
      <div className="admin-header">
        <h1>Panel Admin</h1>
        <button className="btn-primary" onClick={() => { setEditing(null); setShowForm(true); }}>Crear libro</button>
      </div>

      {loading ? <p>Cargando...</p> : (
        <div className="admin-grid">
          {libros.map(l => (
            <div className="admin-card" key={l.id}>
              <img src={l.urlPortada ? `http://localhost:5072${l.urlPortada}` : ''} alt={l.titulo} />
              <h3>{l.titulo}</h3>
              <p>{l.autor}</p>
              <div className="actions">
                <button onClick={() => { setEditing(l); setShowForm(true); }}>Editar</button>
                <button onClick={() => handleDelete(l.id)}>Eliminar</button>
              </div>
            </div>
          ))}
        </div>
      )}

      {showForm && <div className="modal">
        <div className="modal-card">
          <h2>{editing ? 'Editar libro' : 'Crear libro'}</h2>
          <AdminForm libro={editing} onClose={() => { setShowForm(false); fetchLibros(); }} />
        </div>
      </div>}
    </div>
  );
}

function AdminForm({ libro, onClose }) {
  const [titulo, setTitulo] = useState(libro?.titulo || '');
  const [autor, setAutor] = useState(libro?.autor || '');
  const [categoriaId, setCategoriaId] = useState(libro?.categoriaId || '');
  const [urlPortada, setUrlPortada] = useState(libro?.urlPortada || '');
  const [urlPdf, setUrlPdf] = useState(libro?.urlPdf || '');

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const token = localStorage.getItem('token');
      const payload = { titulo, autor, categoriaId, urlPortada, urlPdf };
      const method = libro ? 'PUT' : 'POST';
      const url = libro ? `http://localhost:5072/api/Libros/${libro.id}` : 'http://localhost:5072/api/Libros';
      const res = await fetch(url, {
        method,
        headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${token}` },
        body: JSON.stringify(payload)
      });
      if (!res.ok) throw new Error('Error al guardar');
      onClose();
    } catch (err) {
      alert(err.message);
    }
  };

  return (
    <form className="admin-form" onSubmit={handleSubmit}>
      <input value={titulo} onChange={e => setTitulo(e.target.value)} placeholder="Título" required />
      <input value={autor} onChange={e => setAutor(e.target.value)} placeholder="Autor" required />
      <input value={categoriaId} onChange={e => setCategoriaId(e.target.value)} placeholder="CategoriaId" />
      <input value={urlPortada} onChange={e => setUrlPortada(e.target.value)} placeholder="UrlPortada" />
      <input value={urlPdf} onChange={e => setUrlPdf(e.target.value)} placeholder="UrlPdf" />
      <div style={{ display: 'flex', gap: 8, justifyContent: 'flex-end' }}>
        <button type="button" onClick={onClose}>Cancelar</button>
        <button type="submit">Guardar</button>
      </div>
    </form>
  );
}
