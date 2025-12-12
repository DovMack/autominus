import React, { useState, useEffect } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { fetchMarkes, fetchModelsForMarke, createModel } from '../api'
import { authUtils } from '../auth'

export default function Modeliai() {
    const navigate = useNavigate()
    const [modeliai, setModeliai] = useState([])
    const [markes, setMarkes] = useState([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState(null)
    const [showForm, setShowForm] = useState(false)
    const [formData, setFormData] = useState({
        name: '',
        description: '',
        markeId: ''
    })
    const [submitting, setSubmitting] = useState(false)

    useEffect(() => {
        loadData()
    }, [])

    async function loadData() {
        try {
            setLoading(true)
            setError(null)
            
            // Fetch all markes first
            const markesData = await fetchMarkes()
            console.log('Fetched markes:', markesData)
            setMarkes(markesData)
            
            if (!markesData || markesData.length === 0) {
                console.log('No markes found')
                setModeliai([])
                return
            }
            
            // Then fetch models for each marke
            const allModeliai = []
            for (const marke of markesData) {
                try {
                    const models = await fetchModelsForMarke(marke.id)
                    console.log(`Fetched ${models.length} models for marke ${marke.name}:`, models)
                    // Add marke info to each model
                    models.forEach(model => {
                        allModeliai.push({
                            ...model,
                            markeId: marke.id,
                            markeName: marke.name
                        })
                    })
                } catch (err) {
                    console.error(`Failed to load models for marke ${marke.id}:`, err)
                }
            }
            
            console.log('Total modeliai loaded:', allModeliai.length)
            setModeliai(allModeliai)
        } catch (err) {
            console.error('Error in loadData:', err)
            setError(err.message)
        } finally {
            setLoading(false)
        }
    }

    async function handleSubmit(e) {
        e.preventDefault()
        if (!formData.name.trim() || !formData.description.trim() || !formData.markeId) return

        try {
            setSubmitting(true)
            setError(null)
            await createModel(parseInt(formData.markeId), {
                name: formData.name,
                description: formData.description
            })
            setFormData({ name: '', description: '', markeId: '' })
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
        <div className="modeliai-page">
            <div className="d-flex justify-content-between align-items-center mb-4">
                <h2>🚗 Modeliai</h2>
                {authUtils.isAdmin() && (
                    <button 
                        className="btn btn-primary"
                        onClick={() => {
                            if (!authUtils.isAuthenticated()) {
                                navigate('/login', { state: { from: '/modeliai', message: 'Turite prisijungti, kad galėtumėte pridėti modelį.' } })
                                return
                            }
                            setShowForm(!showForm)
                        }}
                    >
                        {showForm ? 'Atšaukti' : '+ Pridėti modelį'}
                    </button>
                )}
            </div>

            {error && <div className="alert alert-danger mb-3">{error}</div>}

            {showForm && (
                <div className="card mb-4">
                    <div className="card-body">
                        <h5 className="card-title">Naujas modelis</h5>
                        <form onSubmit={handleSubmit}>
                            <div className="mb-3">
                                <label className="form-label">Markė</label>
                                <select
                                    className="form-select"
                                    value={formData.markeId}
                                    onChange={(e) => setFormData({...formData, markeId: e.target.value})}
                                    required
                                    disabled={submitting}
                                >
                                    <option value="">Pasirinkite markę...</option>
                                    {markes.map(m => (
                                        <option key={m.id} value={m.id}>{m.name}</option>
                                    ))}
                                </select>
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Pavadinimas</label>
                                <input
                                    type="text"
                                    className="form-control"
                                    value={formData.name}
                                    onChange={(e) => setFormData({...formData, name: e.target.value})}
                                    placeholder="Corolla"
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
                                    placeholder="Kompaktiškas sedanas"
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

            <div className="card">
                <div className="card-body">
                    <h5 className="card-title">Modelių sąrašas ({modeliai.length})</h5>
                    {modeliai.length === 0 ? (
                        <p className="text-muted">Modelių nėra</p>
                    ) : (
                            <div className="table-responsive">
                                <table className="table table-hover">
                                    <thead>
                                        <tr>
                                            <th>Modelio ID</th>
                                            <th>Pavadinimas</th>
                                            <th>Aprašymas</th>
                                            <th>Markės ID</th>
                                            <th>Markės pavadinimas</th>
                                            <th>Paskutinis keitimas</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {modeliai.map(m => (
                                            <tr 
                                                key={`${m.markeId}-${m.id}`} 
                                                onClick={() => navigate(`/markes/${m.markeId}/modeliai/${m.id}`)}
                                                style={{cursor: 'pointer'}}
                                            >
                                                <td>{m.id}</td>
                                                <td><strong>{m.name}</strong></td>
                                                <td>{m.description}</td>
                                                <td>{m.markeId}</td>
                                                <td><span className="badge bg-primary">{m.markeName}</span></td>
                                                <td>{new Date(m.lastModified).toLocaleDateString('lt-LT')}</td>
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
