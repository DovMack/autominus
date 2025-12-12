import React, { useState } from 'react';
import { login } from '../api';
import { useNavigate, useLocation } from 'react-router-dom';

export default function Login() {
    const [userName, setUserName] = useState('');
    const [password, setPassword] = useState('');
    const [rememberMe, setRememberMe] = useState(false);
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();
    const location = useLocation();
    
    // Get redirect info from location state
    const from = location.state?.from || '/';
    const redirectMessage = location.state?.message;

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError('');
        setLoading(true);

        // Basic validation
        if (!userName || !password) {
            setError('Prašome užpildyti visus laukus');
            setLoading(false);
            return;
        }

        try {
            await login(userName, password);
            // Redirect to the page they came from, or home
            navigate(from);
        } catch (err) {
            setError(err.message || 'Prisijungimas nepavyko. Patikrinkite prisijungimo duomenis.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="login-page">
            <div className="login-container">
                <div className="login-card">
                    <div className="login-header">
                        <i className="fas fa-car"></i>
                        <h2>Prisijungti prie Autominus</h2>
                        <p>Įveskite savo prisijungimo duomenis</p>
                    </div>

                    <form onSubmit={handleSubmit} className="login-form">
                        {redirectMessage && (
                            <div className="alert alert-info">
                                <i className="fas fa-info-circle"></i> {redirectMessage}
                            </div>
                        )}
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
                            <label htmlFor="password">
                                <i className="fas fa-lock"></i> Slaptažodis
                            </label>
                            <input
                                type="password"
                                id="password"
                                className="form-control"
                                placeholder="Įveskite slaptažodį"
                                value={password}
                                onChange={(e) => setPassword(e.target.value)}
                                disabled={loading}
                            />
                        </div>

                        <div className="form-check">
                            <input
                                type="checkbox"
                                id="rememberMe"
                                className="form-check-input"
                                checked={rememberMe}
                                onChange={(e) => setRememberMe(e.target.checked)}
                                disabled={loading}
                            />
                            <label htmlFor="rememberMe" className="form-check-label">
                                Prisiminti mane
                            </label>
                        </div>

                        <button 
                            type="submit" 
                            className="btn btn-primary btn-block login-btn"
                            disabled={loading}
                        >
                            {loading ? (
                                <>
                                    <i className="fas fa-spinner fa-spin"></i> Jungiamasi...
                                </>
                            ) : (
                                <>
                                    <i className="fas fa-sign-in-alt"></i> Prisijungti
                                </>
                            )}
                        </button>
                    </form>

                    <div className="login-footer">
                        <a href="#" className="forgot-password">
                            <i className="fas fa-question-circle"></i> Pamiršote slaptažodį?
                        </a>
                        <div className="signup-link">
                            Neturite paskyros? <a href="/register"><strong>Registruotis</strong></a>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
}
