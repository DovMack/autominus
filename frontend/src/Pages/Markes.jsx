import React, { useState, useEffect } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { fetchMarkes, createMarke } from '../api'
import { authUtils } from '../auth'

export default function Markes() {
    const navigate = useNavigate()
    const [markes, setMarkes] = useState([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState(null)
    const [showForm, setShowForm] = useState(false)
    const [formData, setFormData] = useState({
        name: '',
        description: ''
    })
    const [submitting, setSubmitting] = useState(false)
    const [isAdmin, setIsAdmin] = useState(false)

    useEffect(() => {
        loadData()
        checkAdminRole()
    }, [])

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
            const data = await fetchMarkes()
            setMarkes(data)
        } catch (err) {
            setError(err.message)
        } finally {
            setLoading(false)
        }
    }

    async function handleSubmit(e) {
        e.preventDefault()
        if (!formData.name.trim() || !formData.description.trim()) return

        try {
            setSubmitting(true)
            setError(null)
            await createMarke({
                name: formData.name,
                description: formData.description
            })
            setFormData({ name: '', description: '' })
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
        <div className="markes-page">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h2>🏭 Markės</h2>
                {isAdmin && (
                    <button 
                        className="btn btn-primary"
                        onClick={() => setShowForm(!showForm)}
                    >
                        {showForm ? 'Atšaukti' : '+ Pridėti markę'}
                    </button>
                )}
            </div>

            {error && <div className="alert alert-danger mb-3">{error}</div>}

            {showForm && (
                <div className="card mb-4">
                    <div className="card-body">
                        <h5 className="card-title">Nauja markė</h5>
                        <form onSubmit={handleSubmit}>
                            <div className="mb-3">
                                <label className="form-label">Pavadinimas</label>
                                <input
                                    type="text"
                                    className="form-control"
                                    value={formData.name}
                                    onChange={(e) => setFormData({...formData, name: e.target.value})}
                                    placeholder="Toyota"
                                    required
                                    disabled={submitting}
                                />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Aprašymas</label>
                                <textarea
                                    className="form-control"
                                    value={formData.description}
                                    onChange={(e) => setFormData({...formData, description: e.target.value})}
                                    placeholder="Patikima Japonijos markė"
                                    rows="3"
                                    required
                                    disabled={submitting}
                                />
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
                        <h5 className="card-title">Markių sąrašas ({markes.length})</h5>
                        {markes.length === 0 ? (
                            <p className="text-muted">Markių nėra</p>
                        ) : (
                            <div className="table-responsive">
                                <table className="table table-hover">
                                    <thead>
                                        <tr>
                                            <th>ID</th>
                                            <th>Pavadinimas</th>
                                            <th>Aprašymas</th>
                                            <th>Paskutinis keitimas</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {markes.map(m => (
                                            <tr 
                                                key={m.id} 
                                                onClick={() => navigate(`/markes/${m.id}`)}
                                                style={{cursor: 'pointer'}}
                                            >
                                                <td>{m.id}</td>
                                                <td><strong>{m.name}</strong></td>
                                                <td>{m.description}</td>
                                                <td>{new Date(m.lastModified).toLocaleDateString('lt-LT')}</td>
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
