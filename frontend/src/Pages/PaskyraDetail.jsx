import React, { useEffect, useState } from 'react'
import { useParams, Link, useNavigate } from 'react-router-dom'
import { fetchPaskyra, updatePaskyra, deletePaskyra, fetchTelefonai, createTelefonas } from '../api'
import { authUtils } from '../auth'

export default function PaskyraDetail() {
    const { paskyraId } = useParams()
    const navigate = useNavigate()
    const [paskyra, setPaskyra] = useState(null)
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState(null)
    const [isEditing, setIsEditing] = useState(false)
    const [formData, setFormData] = useState({ name: '', email: '', phoneNumber: '' })
    const [submitting, setSubmitting] = useState(false)
    const [isAdmin, setIsAdmin] = useState(false)

    useEffect(() => {
        checkAdminRole()
    }, [])

    function checkAdminRole() {
        const user = authUtils.getUser()
        if (user && user.roles) {
            const adminRoles = ['ForumAdmin', 'SuperAdmin']
            setIsAdmin(user.roles.some(role => adminRoles.includes(role)))
        }
    }

    useEffect(() => {
        if (!paskyraId) return
        
        setLoading(true)
        fetchPaskyra(paskyraId)
            .then(data => {
                setPaskyra(data)
                setFormData({ name: data.name, email: data.email, phoneNumber: data.phoneNumber })
            })
            .catch(err => setError(err.message))
            .finally(() => setLoading(false))
    }, [paskyraId])

    async function handleUpdate(e) {
        e.preventDefault()
        try {
            setSubmitting(true)
            setError(null)
            
            // Check if phone number exists or create new
            const allTelefonai = await fetchTelefonai()
            const existingPhone = allTelefonai.find(t => t.phoneNumber === formData.phoneNumber.trim())
            
            let telefonasId
            if (existingPhone) {
                telefonasId = existingPhone.id
            } else {
                const telefonas = await createTelefonas({ phoneNumber: formData.phoneNumber })
                telefonasId = telefonas.id
            }
            
            const updated = await updatePaskyra(paskyraId, {
                name: formData.name,
                email: formData.email,
                telefonasId: telefonasId
            })
            setPaskyra(updated)
            setIsEditing(false)
        } catch (err) {
            setError(err.message)
        } finally {
            setSubmitting(false)
        }
    }

    async function handleDelete() {
        if (!confirm('Ar tikrai norite ištrinti šią paskyrą?')) return
        
        try {
            setSubmitting(true)
            setError(null)
            await deletePaskyra(paskyraId)
            navigate('/paskyros')
        } catch (err) {
            setError(err.message)
            setSubmitting(false)
        }
    }

    if (loading) return <div className="text-center py-5">Įkeliama...</div>
    if (error) return <div className="alert alert-danger">Klaida: {error}</div>
    if (!paskyra) return <div className="alert alert-warning">Paskyra nerasta</div>

    return (
        <div className="paskyra-detail">
            <Link to="/paskyros" className="btn btn-outline-secondary mb-3">← Grįžti į paskyrų sąrašą</Link>
            
            <div className="card">
                <div className="card-header d-flex justify-content-between align-items-center">
                    <h2>👤 {paskyra.name}</h2>
                    <div>
                        {isAdmin && !isEditing && (
                            <>
                                <button onClick={() => setIsEditing(true)} className="btn btn-primary me-2" disabled={submitting}>
                                    Redaguoti
                                </button>
                                <button onClick={handleDelete} className="btn btn-danger" disabled={submitting}>
                                    Ištrinti
                                </button>
                            </>
                        )}
                    </div>
                </div>
                <div className="card-body">
                    {!isEditing ? (
                        <>
                            <div className="row mb-3">
                                <div className="col-md-3 fw-bold">ID:</div>
                                <div className="col-md-9">{paskyra.id}</div>
                            </div>
                            <div className="row mb-3">
                                <div className="col-md-3 fw-bold">Vardas:</div>
                                <div className="col-md-9">{paskyra.name}</div>
                            </div>
                            <div className="row mb-3">
                                <div className="col-md-3 fw-bold">El. paštas:</div>
                                <div className="col-md-9">
                                    <a href={`mailto:${paskyra.email}`}>{paskyra.email}</a>
                                </div>
                            </div>
                            <div className="row mb-3">
                                <div className="col-md-3 fw-bold">Telefonas:</div>
                                <div className="col-md-9">
                                    <a href={`tel:${paskyra.phoneNumber}`}>{paskyra.phoneNumber}</a>
                                </div>
                            </div>
                        </>
                    ) : (
                        <form onSubmit={handleUpdate}>
                            <div className="mb-3">
                                <label className="form-label fw-bold">Vardas</label>
                                <input
                                    type="text"
                                    className="form-control"
                                    value={formData.name}
                                    onChange={(e) => setFormData({...formData, name: e.target.value})}
                                    required
                                    disabled={submitting}
                                />
                            </div>
                            <div className="mb-3">
                                <label className="form-label fw-bold">El. paštas</label>
                                <input
                                    type="email"
                                    className="form-control"
                                    value={formData.email}
                                    onChange={(e) => setFormData({...formData, email: e.target.value})}
                                    required
                                    disabled={submitting}
                                />
                            </div>
                            <div className="mb-3">
                                <label className="form-label fw-bold">Telefono numeris</label>
                                <input
                                    type="tel"
                                    className="form-control"
                                    value={formData.phoneNumber}
                                    onChange={(e) => setFormData({...formData, phoneNumber: e.target.value})}
                                    pattern="\+?[0-9]{8,15}"
                                    required
                                    disabled={submitting}
                                />
                                <small className="form-text text-muted">
                                    8-15 skaitmenų, gali prasidėti +
                                </small>
                            </div>
                            <button type="submit" className="btn btn-success me-2" disabled={submitting}>
                                {submitting ? 'Išsaugoma...' : 'Išsaugoti'}
                            </button>
                            <button type="button" onClick={() => setIsEditing(false)} className="btn btn-secondary" disabled={submitting}>
                                Atšaukti
                            </button>
                        </form>
                    )}
                </div>
            </div>
        </div>
    )
}
