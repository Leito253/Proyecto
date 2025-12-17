import React from "react";
import "../Styles/BookCard.css";

export default function BookCard({ title, author, cover, onClick, onEdit, onDelete }) {
  const usuario = JSON.parse(localStorage.getItem("usuario") || "null");
  const isAdmin = usuario && (usuario.Rol === "Admin" || usuario.rol === "Admin");

  return (
    <div className="book-card">
      <div className="card-body" onClick={onClick}>
        <img
          src={cover ? `http://localhost:5072${cover}` : '/'}
          alt={title}
          className="book-cover"
        />
        <div className="book-info">
          <h3 className="book-title">{title}</h3>
          <p className="book-author">{author}</p>
        </div>
      </div>
      {isAdmin && (
        <div className="admin-actions">
          <button className="edit-btn" onClick={(e) => { e.stopPropagation(); onEdit && onEdit(); }}>Editar</button>
          <button className="delete-btn" onClick={(e) => { e.stopPropagation(); onDelete && onDelete(); }}>Eliminar</button>
        </div>
      )}
    </div>
  );
}
