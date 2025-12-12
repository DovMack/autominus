import React, { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import { fetchPaskyros, createPaskyra, createTelefonas, fetchTelefonai } from '../api'
import { authUtils } from '../auth'

export default function Paskyros() {
    const navigate = useNavigate()
    const [paskyros, setPaskyros] = useState([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState(null)
    const [showForm, setShowForm] = useState(false)
    const [formData, setFormData] = useState({
        name: '',
        email: '',
        phoneNumber: ''
    })
    const [submitting, setSubmitting] = useState(false)
    const [isAdmin, setIsAdmin] = useState(false)

    useEffect(() => {
        if (!authUtils.isAuthenticated()) {
            navigate('/login', { state: { from: '/paskyros', message: 'Turite prisijungti, kad galėtumėte peržiūrėti paskyras.' } })
            return
        }
        loadData()
        checkAdminRole()
    }, [navigate])
    
    if (!authUtils.isAuthenticated()) {
        return null
    }

    function checkAdminRole() {
        const user = authUtils.getUser()
        if (user && user.roles) {
            const adminRoles = ['ForumAdmin', 'SuperAdmin']
            setIsAdmin(user.roles.some(role => adminRoles.includes(role)))
        }
    }

    async function loadData() {
        try {
            setLoading(true)
            setError(null)
            const paskyrosData = await fetchPaskyros()
            setPaskyros(paskyrosData)
        } catch (err) {
            setError(err.message)
        } finally {
            setLoading(false)
        }
    }

    async function handleSubmit(e) {
        e.preventDefault()
        if (!formData.name.trim() || !formData.email.trim() || !formData.phoneNumber.trim()) return

        try {
            setSubmitting(true)
            setError(null)
            
            // Check if phone number already exists
            const allTelefonai = await fetchTelefonai()
            const existingPhone = allTelefonai.find(t => t.phoneNumber === formData.phoneNumber.trim())
            
            let telefonasId
            if (existingPhone) {
                // Use existing phone ID
                telefonasId = existingPhone.id
            } else {
                // Create new phone
                const telefonas = await createTelefonas({ phoneNumber: formData.phoneNumber })
                telefonasId = telefonas.id
            }
            
            // Then create the paskyra with the phone ID
            await createPaskyra({
                name: formData.name,
                email: formData.email,
                telefonasId: telefonasId
            })
            
            setFormData({ name: '', email: '', phoneNumber: '' })
            setShowForm(false)
            loadData()
        } catch (err) {
            setError(err.message)
        } finally {
            setSubmitting(false)
        }
    }

    if (loading) return <div className="text-center py-5">Kraunama...</div>
    if (error && !showForm) return <div className="alert alert-danger">Klaida: {error}</div>

    return (
        <div className="paskyros-page">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h2>👤 Paskyros</h2>
                <button 
                    className="btn btn-primary"
                    onClick={() => setShowForm(!showForm)}
                >
                    {showForm ? 'Atšaukti' : '+ Pridėti paskyrą'}
                </button>
            </div>

            {error && <div className="alert alert-danger mb-3">{error}</div>}

            {showForm && (
                <div className="card mb-4">
                    <div className="card-body">
                        <h5 className="card-title">Nauja paskyra</h5>
                        <form onSubmit={handleSubmit}>
                            <div className="mb-3">
                                <label className="form-label">Vardas</label>
                                <input
                                    type="text"
                                    className="form-control"
                                    value={formData.name}
                                    onChange={(e) => setFormData({...formData, name: e.target.value})}
                                    placeholder="Jonas Jonaitis"
                                    required
                                    disabled={submitting}
                                />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">El. paštas</label>
                                <input
                                    type="email"
                                    className="form-control"
                                    value={formData.email}
                                    onChange={(e) => setFormData({...formData, email: e.target.value})}
                                    placeholder="jonas@example.com"
                                    required
                                    disabled={submitting}
                                />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Telefono numeris</label>
                                <input
                                    type="tel"
                                    className="form-control"
                                    value={formData.phoneNumber}
                                    onChange={(e) => setFormData({...formData, phoneNumber: e.target.value})}
                                    placeholder="+37061234567"
                                    pattern="\+?[0-9]{8,15}"
                                    required
                                    disabled={submitting}
                                />
                                <small className="form-text text-muted">
                                    Įveskite telefono numerį (8-15 skaitmenų, gali prasidėti +)
                                </small>
                            </div>
                            <button 
                                type="submit" 
                                className="btn btn-success"
                                disabled={submitting}
                            >
                                {submitting ? 'Išsaugoma...' : 'Išsaugoti'}
                            </button>
                        </form>
                    </div>
                </div>
            )}

            {!showForm && (
                <div className="card">
                    <div className="card-body">
                        <h5 className="card-title">Paskyrų sąrašas ({paskyros.length})</h5>
                        {paskyros.length === 0 ? (
                            <p className="text-muted">Paskyrų nėra</p>
                        ) : (
                            <div className="table-responsive">
                                <table className="table table-hover">
                                    <thead>
                                        <tr>
                                            <th>ID</th>
                                            <th>Vardas</th>
                                            <th>El. paštas</th>
                                            <th>Telefonas</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {paskyros.map(p => (
                                            <tr 
                                                key={p.id} 
                                                onClick={() => navigate(`/paskyros/${p.id}`)}
                                                style={{cursor: 'pointer'}}
                                            >
                                                <td>{p.id}</td>
                                                <td>{p.name}</td>
                                                <td>{p.email}</td>
                                                <td>{p.phoneNumber}</td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>
                            </div>
                        )}
                    </div>
                </div>
            )}
        </div>
    )
}
