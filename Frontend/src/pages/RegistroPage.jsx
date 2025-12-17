import React, { useState } from "react";
import { Link } from "react-router-dom";
import "../Styles/Registro.css";

export default function RegistroPage() {
    const [nombre, setNombre] = useState("");
    const [apellido, setApellido] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [mensaje, setMensaje] = useState("");
    const [loading, setLoading] = useState(false);

    const handleRegistro = async (e) => {
        e.preventDefault();
        setMensaje("");
        setLoading(true);
        try {
            const response = await fetch("http://localhost:5072/api/Usuarios/register", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ nombre, apellido, email, password })
            });

            if (!response.ok) {
                let errorText = "Error al registrarse";
                try {
                    const error = await response.json();
                    errorText = error.mensaje || errorText;
                } catch (_) {}
                setMensaje(errorText);
                console.error('Registro fallido:', errorText);
                return;
            }

            const data = await response.json();
            console.log('Registro exitoso response:', data);
            // backend devuelve { usuario, token }
            if (data.usuario) localStorage.setItem("usuario", JSON.stringify(data.usuario));
            if (data.token) localStorage.setItem("token", data.token);
            window.location.href = "/";
        } catch (err) {
            console.error('Error de red al registrar:', err);
            setMensaje('No se pudo conectar con el servidor. ¿El backend está corriendo?');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="registro-container">
            <div className="registro-card">
                <h1 className="registro-title">Crear cuenta</h1>
                <p className="registro-sub">Únete y descubre libros increíbles</p>
                <form className="registro-form" onSubmit={handleRegistro}>
                    <div className="row">
                        <input className="input" type="text" placeholder="Nombre" value={nombre} onChange={e => setNombre(e.target.value)} required />
                        <input className="input" type="text" placeholder="Apellido" value={apellido} onChange={e => setApellido(e.target.value)} required />
                    </div>
                    <input className="input" type="email" placeholder="Email" value={email} onChange={e => setEmail(e.target.value)} required />
                    <input className="input" type="password" placeholder="Contraseña" value={password} onChange={e => setPassword(e.target.value)} required />
                    <button className="btn" type="submit" disabled={loading}>{loading ? 'Registrando...' : 'Crear cuenta'}</button>
                </form>
                {mensaje && <p className="mensaje-error">{mensaje}</p>}
                <p className="registro-footer">¿Ya tienes cuenta? <Link to="/login">Iniciar sesión</Link></p>
            </div>
        </div>
    );
}
