import React, { useEffect, useState } from 'react'
import { useParams, Link, useNavigate } from 'react-router-dom'
import { fetchTelefonas, updateTelefonas, deleteTelefonas } from '../api'
import { authUtils } from '../auth'

export default function TelefonasDetail() {
    const { telefonasId } = useParams()
    const navigate = useNavigate()
    const [telefonas, setTelefonas] = useState(null)
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState(null)
    const [isEditing, setIsEditing] = useState(false)
    const [formData, setFormData] = useState({ phoneNumber: '' })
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
        if (!telefonasId) return
        
        setLoading(true)
        fetchTelefonas(telefonasId)
            .then(data => {
                setTelefonas(data)
                setFormData({ phoneNumber: data.phoneNumber })
            })
            .catch(err => setError(err.message))
            .finally(() => setLoading(false))
    }, [telefonasId])

    async function handleUpdate(e) {
        e.preventDefault()
        try {
            setSubmitting(true)
            setError(null)
            const updated = await updateTelefonas(telefonasId, formData)
            setTelefonas(updated)
            setIsEditing(false)
        } catch (err) {
            setError(err.message)
        } finally {
            setSubmitting(false)
        }
    }

    async function handleDelete() {
        if (!confirm('Ar tikrai norite ištrinti šį telefoną?')) return
        
        try {
            setSubmitting(true)
            setError(null)
            await deleteTelefonas(telefonasId)
            navigate('/telefonai')
        } catch (err) {
            setError(err.message)
            setSubmitting(false)
        }
    }

    if (loading) return <div className="text-center py-5">Įkeliama...</div>
    if (error) return <div className="alert alert-danger">Klaida: {error}</div>
    if (!telefonas) return <div className="alert alert-warning">Telefonas nerastas</div>

    return (
        <div className="telefonas-detail">
            <Link to="/telefonai" className="btn btn-outline-secondary mb-3">← Grįžti į telefonų sąrašą</Link>
            
            <div className="card">
                <div className="card-header d-flex justify-content-between align-items-center">
                    <h2>📱 {telefonas.phoneNumber}</h2>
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
                                <div className="col-md-9">{telefonas.id}</div>
                            </div>
                            <div className="row mb-3">
                                <div className="col-md-3 fw-bold">Telefono numeris:</div>
                                <div className="col-md-9">{telefonas.phoneNumber}</div>
                            </div>
                        </>
                    ) : (
                        <form onSubmit={handleUpdate}>
                            <div className="mb-3">
                                <label className="form-label fw-bold">Telefono numeris</label>
                                <input
                                    type="text"
                                    className="form-control"
                                    value={formData.phoneNumber}
                                    onChange={(e) => setFormData({ phoneNumber: e.target.value })}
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
