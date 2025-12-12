import React, { useEffect, useState } from 'react'
import { useParams, useLocation, Link, useNavigate } from 'react-router-dom'
import { fetchCar, fetchTelefonaiForMasina, updateCar, deleteCar } from '../api'
import { authUtils } from '../auth'

export default function CarDetail() {
    const { carId, markeId, modelId } = useParams()
    const location = useLocation()
    const navigate = useNavigate()
    const [car, setCar] = useState(location?.state?.car || null)
    const [telefonai, setTelefonai] = useState([])
    const [isEditing, setIsEditing] = useState(false)
    const [formData, setFormData] = useState({ description: '', price: '' })
    const [loading, setLoading] = useState(!car)
    const [loadingTelefonai, setLoadingTelefonai] = useState(false)
    const [error, setError] = useState(null)
    const [canEdit, setCanEdit] = useState(false)
    
    // Use markeId and modelId if available, otherwise pass null to trigger fallback
    const effectiveMarkeId = markeId || null
    const effectiveModelId = modelId || null
    
    useEffect(() => {
        if (car) {
            setFormData({ description: car.description || '', price: car.price || '' })
            checkEditPermission(car)
            return
        }
        setLoading(true)
        fetchCar(effectiveMarkeId, effectiveModelId, carId)
            .then(res => {
                setCar(res)
                setFormData({ description: res.description || '', price: res.price || '' })
                checkEditPermission(res)
            })
            .catch(e => setError(e.message))
            .finally(()=> setLoading(false))
    }, [car, effectiveMarkeId, effectiveModelId, carId])
    
    const checkEditPermission = (carData) => {
        const user = authUtils.getUser()
        if (!user) {
            setCanEdit(false)
            return
        }
        
        // Check if user is admin or super admin
        const roles = user.roles || []
        const isAdmin = roles.includes('ForumAdmin') || roles.includes('SuperAdmin')
        
        // Check if user owns the car
        const isOwner = carData.userId && user.id === carData.userId
        
        setCanEdit(isAdmin || isOwner)
    }
    
    useEffect(() => {
        if (!carId) return
        setLoadingTelefonai(true)
        fetchTelefonaiForMasina(carId)
            .then(setTelefonai)
            .catch(e => console.error('Failed to load phone numbers:', e))
            .finally(() => setLoadingTelefonai(false))
    }, [carId])
    
    const handleUpdate = async () => {
        try {
            const payload = {}
            if (formData.description !== car.description) payload.description = formData.description
            if (formData.price && parseFloat(formData.price) !== car.price) payload.price = parseFloat(formData.price)
            
            const updated = await updateCar(carId, payload)
            setCar(updated)
            setIsEditing(false)
        } catch (err) {
            console.error('Failed to update car:', err)
            alert('Nepavyko atnaujinti automobilio')
        }
    }

    const handleDelete = async () => {
        if (!window.confirm('Ar tikrai norite ištrinti šį automobilį? Bus pašalinti visi ryšiai su telefonais.')) return
        try {
            await deleteCar(carId)
            if (effectiveMarkeId && effectiveModelId) {
                navigate(`/markes/${effectiveMarkeId}/modeliai/${effectiveModelId}`)
            } else {
                navigate('/sarasas')
            }
        } catch (err) {
            console.error('Failed to delete car:', err)
            alert('Nepavyko ištrinti automobilio')
        }
    }
    
    if (loading) return <div>Įkeliama automobilio informacija…</div>
    if (error) return <div>Klaida: {error}</div>
    if (!car) return <div>Automobilis nerastas.</div>
    
    return (
        <div className="car-detail container mt-4">
            <div className="card">
                <div className="card-header d-flex justify-content-between align-items-center">
                    <h3>Automobilio Detalės</h3>
                    <div>
                        <Link to="/" className="btn btn-secondary btn-sm me-2">← Grįžti</Link>
                        {canEdit && !isEditing && (
                            <>
                                <button onClick={() => setIsEditing(true)} className="btn btn-warning btn-sm me-2">Redaguoti</button>
                                <button onClick={handleDelete} className="btn btn-danger btn-sm">Ištrinti</button>
                            </>
                        )}
                    </div>
                </div>
                <div className="card-body">
                    {car.images && car.images.split(',').length > 0 && car.images !== '' && (
                        <div className="mb-4">
                            <h5>Nuotraukos</h5>
                            <div className="d-flex flex-wrap gap-2">
                                {car.images.split(',').map((filename, index) => (
                                    <img 
                                        key={index}
                                        src={`/uploads/${filename.trim()}`}
                                        alt={`Car image ${index + 1}`}
                                        className="car-image img-thumbnail"
                                        style={{ maxWidth: '200px', height: 'auto' }}
                                    />
                                ))}
                            </div>
                        </div>
                    )}
                    
                    {isEditing ? (
                        <div className="mb-3">
                            <div className="mb-3">
                                <label className="form-label">Pavadinimas (nekeičiamas)</label>
                                <input type="text" className="form-control" value={car.name} disabled />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Aprašymas</label>
                                <textarea
                                    className="form-control"
                                    value={formData.description}
                                    onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                                />
                            </div>
                            <div className="mb-3">
                                <label className="form-label">Kaina (€)</label>
                                <input
                                    type="number"
                                    step="0.01"
                                    className="form-control"
                                    value={formData.price}
                                    onChange={(e) => setFormData({ ...formData, price: e.target.value })}
                                    required
                                />
                            </div>
                            <button onClick={handleUpdate} className="btn btn-primary me-2">Išsaugoti</button>
                            <button onClick={() => setIsEditing(false)} className="btn btn-secondary">Atšaukti</button>
                        </div>
                    ) : (
                        <div className="detail-grid">
                            {Object.entries(car).map(([k, v]) => (
                                <div key={k} className="detail-row">
                                    <div className="detail-key">{k}</div>
                                    <div className="detail-value"> {k === "name" ? String(v ?? "—").toUpperCase() : String(v ?? "—")}</div>
                                </div>
                            ))}
                        </div>
                    )}
            
                    <div className="mt-4">
                        <h4>Priskirti telefonai</h4>
                        {loadingTelefonai && <div>Įkeliami telefonai…</div>}
                        {!loadingTelefonai && telefonai.length === 0 && <div className="text-muted">Telefonų nėra.</div>}
                        {!loadingTelefonai && telefonai.length > 0 && (
                            <ul className="list-group">
                                {telefonai.map(tel => (
                                    <li key={tel.id} className="list-group-item">
                                        {tel.phoneNumber}
                                    </li>
                                ))}
                            </ul>
                        )}
                    </div>
                </div>
            </div>
        </div>
    )
}
