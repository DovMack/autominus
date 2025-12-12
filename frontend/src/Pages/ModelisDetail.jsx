import React, { useEffect, useState } from 'react'
import { useParams, Link, useNavigate } from 'react-router-dom'
import { fetchModel, fetchMarke, updateModel, deleteModel } from '../api'
import { authUtils } from '../auth'

export default function ModelisDetail() {
    const { markeId, modelId } = useParams()
    const navigate = useNavigate()
    const [modelis, setModelis] = useState(null)
    const [marke, setMarke] = useState(null)
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState(null)
    const [isEditing, setIsEditing] = useState(false)
    const [formData, setFormData] = useState({ description: '' })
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
        if (!markeId || !modelId) return
        
        setLoading(true)
        Promise.all([
            fetchModel(markeId, modelId),
            fetchMarke(markeId)
        ])
            .then(([modelData, markeData]) => {
                setModelis(modelData)
                setMarke(markeData)
                setFormData({ description: modelData.description })
            })
            .catch(err => setError(err.message))
            .finally(() => setLoading(false))
    }, [markeId, modelId])

    async function handleUpdate(e) {
        e.preventDefault()
        try {
            setSubmitting(true)
            setError(null)
            const updated = await updateModel(markeId, modelId, formData)
            setModelis(updated)
            setIsEditing(false)
        } catch (err) {
            setError(err.message)
        } finally {
            setSubmitting(false)
        }
    }

    async function handleDelete() {
        if (!confirm('Ar tikrai norite ištrinti šį modelį?')) return
        
        try {
            setSubmitting(true)
            setError(null)
            await deleteModel(markeId, modelId)
            navigate('/modeliai')
        } catch (err) {
            setError(err.message)
            setSubmitting(false)
        }
    }

    if (loading) return <div className="text-center py-5">Įkeliama...</div>
    if (error) return <div className="alert alert-danger">Klaida: {error}</div>
    if (!modelis) return <div className="alert alert-warning">Modelis nerastas</div>

    return (
        <div className="modelis-detail">
            <Link to="/modeliai" className="btn btn-outline-secondary mb-3">← Grįžti į modelių sąrašą</Link>
            
            <div className="card">
                <div className="card-header d-flex justify-content-between align-items-center">
                    <h2>🚗 {modelis.name}</h2>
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
                                <div className="col-md-3 fw-bold">Modelio ID:</div>
                                <div className="col-md-9">{modelis.id}</div>
                            </div>
                            <div className="row mb-3">
                                <div className="col-md-3 fw-bold">Pavadinimas:</div>
                                <div className="col-md-9">{modelis.name}</div>
                            </div>
                            <div className="row mb-3">
                                <div className="col-md-3 fw-bold">Aprašymas:</div>
                                <div className="col-md-9">{modelis.description}</div>
                            </div>
                            <div className="row mb-3">
                                <div className="col-md-3 fw-bold">Markė:</div>
                                <div className="col-md-9">
                                    <Link to={`/markes/${markeId}`} className="badge bg-primary text-decoration-none">
                                        {marke?.name || `ID: ${markeId}`}
                                    </Link>
                                </div>
                            </div>
                            <div className="row mb-3">
                                <div className="col-md-3 fw-bold">Paskutinis keitimas:</div>
                                <div className="col-md-9">
                                    {new Date(modelis.lastModified).toLocaleString('lt-LT')}
                                </div>
                            </div>
                        </>
                    ) : (
                        <form onSubmit={handleUpdate}>
                            <div className="mb-3">
                                <label className="form-label fw-bold">Aprašymas</label>
                                <textarea
                                    className="form-control"
                                    value={formData.description}
                                    onChange={(e) => setFormData({ description: e.target.value })}
                                    rows="4"
                                    required
                                    disabled={submitting}
                                />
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
