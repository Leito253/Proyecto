import React, { useEffect, useState } from "react";
import BookCard from "../components/BookCard";
import "../Styles/PaginaPrincipal.css";

import { useNavigate } from "react-router-dom";

export default function PaginaPrincipal() {
  const [libros, setLibros] = useState([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    fetch("http://localhost:5072/api/Libros")
      .then((res) => {
        if (!res.ok) throw new Error("Error en la respuesta del servidor");
        return res.json();
      })
      .then((data) => {
        setLibros(data);
        setLoading(false);
      })
      .catch((err) => {
        console.error("Error al obtener libros:", err);
        setLoading(false);
      });
  }, []);

  if (loading) return <div className="cargando">Cargando libros...</div>;

  return (
    <main className="pagina-principal">
      <h1 className="titulo">📚 Libros Disponibles</h1>
      <div className="grid">
        {libros.map((libro) => (
          <div key={libro.id} className="book-wrapper">
            <BookCard
              title={libro.titulo}
              author={libro.autor}
              cover={libro.urlPortada}
              onClick={() => navigate(`/libro/${libro.id}`)}
              onEdit={() => navigate(`/libro/${libro.id}`)}
              onDelete={async () => {
                if (!confirm('Eliminar este libro?')) return;
                try {
                  const token = localStorage.getItem('token');
                  const res = await fetch(`http://localhost:5072/api/Libros/${libro.id}`, {
                    method: 'DELETE',
                    headers: { 'Authorization': `Bearer ${token}` }
                  });
                  if (!res.ok) throw new Error('No autorizado o error');
                  setLibros((prev) => prev.filter((l) => l.id !== libro.id));
                } catch (err) {
                  alert('Error al eliminar: ' + err.message);
                }
              }}
            />
          </div>
        ))}
      </div>

      
    </main>
  );
}
