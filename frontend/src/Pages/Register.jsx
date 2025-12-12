import React, { useState } from 'react';
import { register } from '../api';
import { useNavigate } from 'react-router-dom';

export default function Register() {
    const [userName, setUserName] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [confirmPassword, setConfirmPassword] = useState('');
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError('');
        setLoading(true);

        // Validation
        if (!userName || !email || !password || !confirmPassword) {
            setError('Prašome užpildyti visus laukus');
            setLoading(false);
            return;
        }

        if (!email.includes('@')) {
            setError('Neteisingas el. pašto formatas');
            setLoading(false);
            return;
        }

        if (password.length < 8) {
            setError('Slaptažodis turi būti bent 8 simbolių');
            setLoading(false);
            return;
        }

        if (password !== confirmPassword) {
            setError('Slaptažodžiai nesutampa');
            setLoading(false);
            return;
        }

        try {
            await register(userName, email, password);
            // Redirect to home page or dashboard after successful registration
            navigate('/');
        } catch (err) {
            setError(err.message || 'Registracija nepavyko. Bandykite dar kartą.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="login-page">
            <div className="login-container">
                <div className="login-card">
                    <div className="login-header">
                        <i className="fas fa-user-plus"></i>
                        <h2>Registracija</h2>
                        <p>Sukurkite naują Autominus paskyrą</p>
                    </div>

                    <form onSubmit={handleSubmit} className="login-form">
                        {error && (
                            <div className="alert alert-danger">
                                <i className="fas fa-exclamation-circle"></i> {error}
                            </div>
                        )}

                        <div className="form-group">
                            <label htmlFor="userName">
                                <i className="fas fa-user"></i> Vartotojo vardas
                            </label>
                            <input
                                type="text"
                                id="userName"
                                className="form-control"
                                placeholder="Įveskite vartotojo vardą"
                                value={userName}
                                onChange={(e) => setUserName(e.target.value)}
                                disabled={loading}
                            />
                        </div>

                        <div className="form-group">
                            <label htmlFor="email">
                                <i className="fas fa-envelope"></i> El. paštas
                            </label>
                            <input
                                type="email"
                                id="email"
                                className="form-control"
                                placeholder="jusu@epastas.lt"
                                value={email}
                                onChange={(e) => setEmail(e.target.value)}
                                disabled={loading}
                            />
                        </div>

                        <div className="form-group">
                            <label htmlFor="password">
                                <i className="fas fa-lock"></i> Slaptažodis
                            </label>
                            <input
                                type="password"
                                id="password"
                                className="form-control"
                                placeholder="Įveskite slaptažodį (min. 8 simboliai)"
                                value={password}
                                onChange={(e) => setPassword(e.target.value)}
                                disabled={loading}
                            />
                        </div>

                        <div className="form-group">
                            <label htmlFor="confirmPassword">
                                <i className="fas fa-lock"></i> Pakartokite slaptažodį
                            </label>
                            <input
                                type="password"
                                id="confirmPassword"
                                className="form-control"
                                placeholder="Pakartokite slaptažodį"
                                value={confirmPassword}
                                onChange={(e) => setConfirmPassword(e.target.value)}
                                disabled={loading}
                            />
                        </div>

                        <button 
                            type="submit" 
                            className="btn btn-primary btn-block login-btn"
                            disabled={loading}
                        >
                            {loading ? (
                                <>
                                    <i className="fas fa-spinner fa-spin"></i> Registruojama...
                                </>
                            ) : (
                                <>
                                    <i className="fas fa-user-plus"></i> Registruotis
                                </>
                            )}
                        </button>
                    </form>

                    <div className="login-footer">
                        <div className="signup-link">
                            Jau turite paskyrą? <a href="/login"><strong>Prisijungti</strong></a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}
