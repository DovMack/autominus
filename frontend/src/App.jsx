import React, { useState } from 'react'
import { Routes, Route, Link, useNavigate } from 'react-router-dom'
import { authUtils } from './auth'
import { logout } from './api'
import Main from './Pages/Main'
import Home from './Pages/Home'        
import AddCar from './Pages/AddCar'
import CarDetail from './Pages/CarDetail'
import Telefonai from './Pages/Telefonai'
import TelefonasDetail from './Pages/TelefonasDetail'
import Paskyros from './Pages/Paskyros'
import PaskyraDetail from './Pages/PaskyraDetail'
import Markes from './Pages/Markes'
import MarkeDetail from './Pages/MarkeDetail'
import Modeliai from './Pages/Modeliai'
import ModelisDetail from './Pages/ModelisDetail'
import Login from './Pages/Login'
import Register from './Pages/Register'

export default function App(){
    const navigate = useNavigate();
    const [menuOpen, setMenuOpen] = useState(false);
    const [modalOpen, setModalOpen] = useState(false);
    const [isAuthenticated, setIsAuthenticated] = useState(authUtils.isAuthenticated());

    // Update auth state when storage changes (e.g., after login/logout)
    React.useEffect(() => {
        const checkAuth = () => setIsAuthenticated(authUtils.isAuthenticated());
        window.addEventListener('storage', checkAuth);
        // Also check periodically in case of same-tab changes
        const interval = setInterval(checkAuth, 1000);
        return () => {
            window.removeEventListener('storage', checkAuth);
            clearInterval(interval);
        };
    }, []);

    const toggleMenu = () => setMenuOpen(!menuOpen);
    const closeMenu = () => setMenuOpen(false);

    const handleLogout = async () => {
        try {
            await logout();
        } catch (error) {
            console.error('Logout error:', error);
        } finally {
            authUtils.clearAuth();
            setIsAuthenticated(false);
            closeMenu();
            navigate('/login');
        }
    };

    return (
        <div className="app">
            <header className="header">
                <nav className="navbar navbar-dark bg-dark">
                    <div className="container d-flex justify-content-between align-items-center">
                        <Link to="/" className="navbar-brand"><i className="fas fa-car"></i> Autominus</Link>
                        
                        <button className="hamburger" onClick={toggleMenu} aria-label="Toggle menu">
                            <i className={menuOpen ? "fas fa-times" : "fas fa-bars"}></i>
                        </button>

                        <div className={`nav-menu ${menuOpen ? 'active' : ''}`}>
                            <Link to="/" className="nav-link" onClick={closeMenu}><i className="fas fa-home"></i> Pagrindinis</Link>
                            <Link to="/home" className="nav-link" onClick={closeMenu}><i className="fas fa-list"></i> Sąrašas</Link>
                            <Link to="/add" className="nav-link" onClick={closeMenu}><i className="fas fa-plus-circle"></i> Įvedimas</Link>
                            <Link to="/markes" className="nav-link" onClick={closeMenu}><i className="fas fa-tags"></i> Markės</Link>
                            <Link to="/modeliai" className="nav-link" onClick={closeMenu}><i className="fas fa-car-side"></i> Modeliai</Link>
                            <Link to="/telefonai" className="nav-link" onClick={closeMenu}><i className="fas fa-phone"></i> Telefonai</Link>
                            <Link to="/paskyros" className="nav-link" onClick={closeMenu}><i className="fas fa-user"></i> Paskyros</Link>
                            {!isAuthenticated ? (
                                <Link to="/login" className="nav-link" onClick={closeMenu}><i className="fas fa-sign-in-alt"></i> Prisijungti</Link>
                            ) : (
                                <button className="nav-link" onClick={handleLogout} style={{background: 'none', border: 'none', cursor: 'pointer'}}>
                                    <i className="fas fa-sign-out-alt"></i> Atsijungti
                                </button>
                            )}
                            <button className="nav-link btn-info-modal" onClick={() => { setModalOpen(true); closeMenu(); }}>
                                <i className="fas fa-info-circle"></i> Informacija
                            </button>
                        </div>
                    </div>
                </nav>
            </header>
            <main className="main py-4">
                <div className="container">
                    <Routes>
                        <Route path="/" element={<Main />} />
                        <Route path="/home" element={<Home />} />
                        <Route path="/add" element={<AddCar />} />
                        <Route path="/login" element={<Login />} />
                        <Route path="/register" element={<Register />} />
                        <Route path="/markes" element={<Markes />} />
                        <Route path="/markes/:markeId" element={<MarkeDetail />} />
                        <Route path="/modeliai" element={<Modeliai />} />
                        <Route path="/markes/:markeId/modeliai/:modelId" element={<ModelisDetail />} />
                        <Route path="/telefonai" element={<Telefonai />} />
                        <Route path="/telefonai/:telefonasId" element={<TelefonasDetail />} />
                        <Route path="/paskyros" element={<Paskyros />} />
                        <Route path="/paskyros/:paskyraId" element={<PaskyraDetail />} />
                        <Route path="/markes/:markeId/modeliai/:modelId/masinos/:carId" element={<CarDetail />} />
                        <Route path="/masinos/:carId" element={<CarDetail />} />
                        <Route path="*" element={<div>Page not found — <Link to="/">Back</Link></div>} />
                    </Routes>
                </div>
            </main>
            
            {modalOpen && (
                <div className="modal-overlay" onClick={() => setModalOpen(false)}>
                    <div className="modal-content" onClick={(e) => e.stopPropagation()}>
                        <button className="modal-close" onClick={() => setModalOpen(false)}>
                            <i className="fas fa-times"></i>
                        </button>
                        <h2><i className="fas fa-info-circle"></i> Apie Autominus</h2>
                        <div className="modal-body">
                            <p><strong>Autominus</strong> yra moderni automobilių pardavimo platforma, sukurta palengvinti automobilių paiešką ir pardavimą.</p>
                            <h3><i className="fas fa-check-circle"></i> Funkcijos:</h3>
                            <ul>
                                <li><i className="fas fa-search"></i> Paieška pagal markę, modelį ir kainą</li>
                                <li><i className="fas fa-image"></i> Kelių nuotraukų įkėlimas (iki 10 MB)</li>
                                <li><i className="fas fa-shield-alt"></i> Saugi failų validacija</li>
                                <li><i className="fas fa-mobile-alt"></i> Responsive dizainas visiems įrenginiams</li>
                                <li><i className="fas fa-database"></i> REST API integracija</li>
                            </ul>
                            <h3><i className="fas fa-envelope"></i> Kontaktai:</h3>
                            <p>El. paštas: info@autominus.lt</p>
                            <p>Telefonas: +370 600 00000</p>
                        </div>
                    </div>
                </div>
            )}

            <footer className="footer">
                <div className="footer-content">
                    <div className="footer-section">
                        <h4><i className="fas fa-car"></i> Autominus</h4>
                        <p>Geriausia automobilių pardavimo platforma Lietuvoje</p>
                    </div>
                    <div className="footer-section">
                        <h4><i className="fas fa-link"></i> Nuorodos</h4>
                        <Link to="/"><i className="fas fa-home"></i> Pagrindinis</Link>
                        <Link to="/home"><i className="fas fa-list"></i> Sąrašas</Link>
                        <Link to="/add"><i className="fas fa-plus-circle"></i> Pridėti</Link>
                    </div>
                    <div className="footer-section">
                        <h4><i className="fas fa-envelope"></i> Kontaktai</h4>
                        <p><i className="fas fa-phone"></i> +370 600 00000</p>
                        <p><i className="fas fa-envelope"></i> info@autominus.lt</p>
                    </div>
                </div>
                <div className="footer-bottom">
                    <p>&copy; 2025 Autominus. Visos teisės saugomos.</p>
                </div>
            </footer>
        </div>
    )
}
