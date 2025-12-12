import React, { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import { fetchTelefonai, createTelefonas } from '../api'
import { authUtils } from '../auth'

export default function Telefonai() {
    const navigate = useNavigate()
    const [telefonai, setTelefonai] = useState([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState(null)
    const [showForm, setShowForm] = useState(false)
    const [phoneNumber, setPhoneNumber] = useState('')
    const [submitting, setSubmitting] = useState(false)
    const [isAdmin, setIsAdmin] = useState(false)

    useEffect(() => {
        if (!authUtils.isAuthenticated()) {
            navigate('/login', { state: { from: '/telefonai', message: 'Turite prisijungti, kad galėtumėte peržiūrėti telefonus.' } })
            return
        }
        loadTelefonai()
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

    async function loadTelefonai() {
        try {
            setLoading(true)
            setError(null)
            const data = await fetchTelefonai()
            setTelefonai(data)
        } catch (err) {
            setError(err.message)
        } finally {
            setLoading(false)
        }
    }

    async function handleSubmit(e) {
        e.preventDefault()
        if (!phoneNumber.trim()) return

        try {
            setSubmitting(true)
            setError(null)
            await createTelefonas({ phoneNumber })
            setPhoneNumber('')
            setShowForm(false)
            loadTelefonai()
        } catch (err) {
            setError(err.message)
        } finally {
            setSubmitting(false)
        }
    }

    if (loading) return <div className="text-center py-5">Kraunama...</div>
    if (error && !showForm) return <div className="alert alert-danger">Klaida: {error}</div>

    return (
        <div className="telefonai-page">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h2>📱 Telefonai</h2>
                <button 
                    className="btn btn-primary"
                    onClick={() => setShowForm(!showForm)}
                >
                    {showForm ? 'Atšaukti' : '+ Pridėti telefoną'}
                </button>
            </div>

            {error && <div className="alert alert-danger mb-3">{error}</div>}

            {showForm && (
                <div className="card mb-4">
                    <div className="card-body">
                        <h5 className="card-title">Naujas telefonas</h5>
                        <form onSubmit={handleSubmit}>
                            <div className="mb-3">
                                <label className="form-label">Telefono numeris</label>
                                <input
                                    type="text"
                                    className="form-control"
                                    value={phoneNumber}
                                    onChange={(e) => setPhoneNumber(e.target.value)}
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

            <div className="card">
                <div className="card-body">
                    <h5 className="card-title">Telefonų sąrašas ({telefonai.length})</h5>
                    {telefonai.length === 0 ? (
                        <p className="text-muted">Telefonų nėra</p>
                    ) : (
                        <div className="table-responsive">
                            <table className="table table-hover">
                                <thead>
                                    <tr>
                                        <th>ID</th>
                                        <th>Telefono numeris</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {telefonai.map(tel => (
                                        <tr 
                                            key={tel.id} 
                                            onClick={() => navigate(`/telefonai/${tel.id}`)}
                                            style={{cursor: 'pointer'}}
                                        >
                                            <td>{tel.id}</td>
                                            <td>{tel.phoneNumber}</td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    )}
                </div>
            </div>
        </div>
    )
}
