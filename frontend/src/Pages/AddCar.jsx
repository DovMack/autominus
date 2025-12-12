import React, { useEffect, useState } from 'react'
import { fetchMarkes, fetchModelsForMarke, createCar, fetchTelefonai, addTelefonasToMasina, uploadImages } from '../api'
import { useNavigate } from 'react-router-dom'
import { authUtils } from '../auth'

export default function AddCar() {
    const navigate = useNavigate()
    const [markes, setMarkes] = useState([])
    const [models, setModels] = useState([])
    const [telefonai, setTelefonai] = useState([])
    const [selectedMarke, setSelectedMarke] = useState('')
    const [selectedModel, setSelectedModel] = useState('')
    const [form, setForm] = useState({
        Name: '',
        Description: '',
        Price: ''
    })
    const [phoneInput, setPhoneInput] = useState('')
    const [selectedPhone, setSelectedPhone] = useState('')
    const [addedPhones, setAddedPhones] = useState([])
    const [selectedImages, setSelectedImages] = useState([])
    const [imagePreviews, setImagePreviews] = useState([])
    const [loadingMarkes, setLoadingMarkes] = useState(false)
    const [loadingModels, setLoadingModels] = useState(false)
    const [loadingTelefonai, setLoadingTelefonai] = useState(false)
    const [submitting, setSubmitting] = useState(false)
    const [error, setError] = useState(null)
    const [successMsg, setSuccessMsg] = useState(null)
    
    // Check authentication FIRST - before loading any data
    useEffect(() => {
        if (!authUtils.isAuthenticated()) {
            navigate('/login', { state: { from: '/add', message: 'Turite prisijungti, kad galėtumėte įkelti automobilį.' } })
            return
        }
        
        // Only load data if authenticated
        setLoadingMarkes(true)
        fetchMarkes()
            .then(setMarkes)
            .catch(e => setError(String(e)))
            .finally(() => setLoadingMarkes(false))
        
        setLoadingTelefonai(true)
        fetchTelefonai()
            .then(data => {
                console.log('Fetched telefonai:', data)
                setTelefonai(data || [])
            })
            .catch(e => {
                console.error('Failed to load phones:', e)
                setTelefonai([])
            })
            .finally(() => setLoadingTelefonai(false))
    }, [navigate])
    
    // Don't render anything if not authenticated
    if (!authUtils.isAuthenticated()) {
        return null
    }
    useEffect(() => {
        if (!selectedMarke) {
            setModels([])
            setSelectedModel('')
            return
        }
        setLoadingModels(true)
        fetchModelsForMarke(selectedMarke)
            .then(setModels)
            .catch(e => setError(String(e)))
            .finally(() => setLoadingModels(false))
    }, [selectedMarke])
    const handleChange = (e) => {
        const { name, value } = e.target
        setForm(f => ({ ...f, [name]: value }))
    }
    
    const handleAddPhone = () => {
        if (selectedPhone) {
            const phone = telefonai.find(t => t.id === parseInt(selectedPhone))
            if (phone) {
                // Check if phone already exists by id
                const exists = addedPhones.some(p => p.id && p.id === phone.id)
                if (!exists) {
                    setAddedPhones([...addedPhones, phone])
                }
                setSelectedPhone('')
            }
        } else if (phoneInput.trim()) {
            // Validate phone format: 8-15 digits, optional + prefix
            const phoneRegex = /^\+?[0-9]{8,15}$/
            if (!phoneRegex.test(phoneInput.trim())) {
                setError('Neteisingas telefono numerio formatas. Naudokite 8-15 skaitmenu, gali prasideti +')
                return
            }
            
            const newPhone = { id: null, phoneNumber: phoneInput.trim() }
            // Check if phone already exists by number
            const exists = addedPhones.some(p => p.phoneNumber === newPhone.phoneNumber)
            if (!exists) {
                setAddedPhones([...addedPhones, newPhone])
                setError(null) // Clear any previous errors
            }
            setPhoneInput('')
        }
    }
    
    const handleRemovePhone = (index) => {
        setAddedPhones(addedPhones.filter((_, i) => i !== index))
    }
    
    const handleImageChange = (e) => {
        const files = Array.from(e.target.files)
        const validFiles = files.filter(file => {
            const validTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/gif', 'image/webp']
            return validTypes.includes(file.type)
        })
        
        if (validFiles.length !== files.length) {
            setError('Kai kurie failai buvo praleisti. Palaikomi tik JPG, PNG, GIF, WEBP formatai.')
        } else {
            setError(null)
        }
        
        // Add to existing images instead of replacing
        const newImages = [...selectedImages, ...validFiles]
        setSelectedImages(newImages)
        
        // Create preview URLs for new files and add to existing previews
        const newPreviews = validFiles.map(file => URL.createObjectURL(file))
        setImagePreviews([...imagePreviews, ...newPreviews])
        
        // Reset file input so the same file can be selected again if needed
        e.target.value = ''
    }
    
    const handleRemoveImage = (index) => {
        URL.revokeObjectURL(imagePreviews[index])
        setSelectedImages(selectedImages.filter((_, i) => i !== index))
        setImagePreviews(imagePreviews.filter((_, i) => i !== index))
    }
    
    const parseBackendError = (errMsg) => {
        try {
            const parsed = JSON.parse(errMsg)
            if (parsed?.errors) {
                return Object.entries(parsed.errors)
                    .map(([k, v]) => `${k}: ${Array.isArray(v) ? v.join(', ') : v}`)
                    .join(' | ')
            }
            if (parsed?.title) return parsed.title
        } catch {
        }
        return errMsg
    }
    const handleSubmit = async (e) => {
        e.preventDefault()
        setError(null)
        setSuccessMsg(null)
        if (!selectedMarke || !selectedModel) {
            setError('Prašome pasirinkti markę ir modelį.')
            return
        }
        if (!form.Name || !form.Name.trim()) {
            setError('Modelis privalomas.')
            return
        }
        if (!form.Description || !form.Description.trim()) {
            setError('Aprašymas privalomas.')
            return
        }
        const priceNum = Number(form.Price)
        if (Number.isNaN(priceNum) || priceNum <= 0) {
            setError('Kaina turi buti teigiamas skaicius.')
            return
        }
        if (addedPhones.length === 0) {
            setError('Pridekite bent viena telefono numeri.')
            return
        }
        
        setSubmitting(true)
        try {
            // Upload images first
            let imageFilenames = null
            if (selectedImages.length > 0) {
                const uploadResult = await uploadImages(selectedImages)
                imageFilenames = uploadResult.filenames.join(',')
            }
            
            const payload = {
                Name: form.Name.trim(),
                Description: form.Description.trim(),
                Price: priceNum,
                Images: imageFilenames
            }
            
            const newCar = await createCar(selectedMarke, selectedModel, payload)
            
            // Add phones to the created car
            if (addedPhones.length > 0 && newCar?.id) {
                for (const phone of addedPhones) {
                    await addTelefonasToMasina(newCar.id, {
                        TelefonasId: phone.id,
                        PhoneNumber: phone.id ? null : phone.phoneNumber
                    })
                }
            }
            
            setSuccessMsg('Automobilis sekmingai sukurtas.')
            setTimeout(() => navigate('/home'), 900)
        } catch (err) {
            const message = err?.message ? parseBackendError(err.message) : String(err)
            setError(message)
        } finally {
            setSubmitting(false)
        }
    }
    return (
        <div className="add-car">
            <h2>Įkelti automobilį</h2>
            {error && <div className="alert alert-danger">{error}</div>}
            {successMsg && <div className="alert alert-success">{successMsg}</div>}
            <form onSubmit={handleSubmit}>
                <div className="mb-3">
                    <label className="form-label">Marke</label>
                    <select
                        className="form-select"
                        value={selectedMarke}
                        onChange={e => setSelectedMarke(e.target.value)}
                        required
                    >
                        <option value="">— pasirinkite —</option>
                        {markes.map(m => {
                            const id = m.id ?? m.Id ?? m.markeId ?? m.MarkesId
                            const label = m.name ?? m.Name ?? m.pavadinimas ?? m.title ?? JSON.stringify(m)
                            return <option key={id} value={id}>{label}</option>
                        })}
                    </select>
                    {loadingMarkes && <small>Įkeliamos markės…</small>}
                </div>

                <div className="mb-3">
                    <label className="form-label">Modelis</label>
                    <select
                        className="form-select"
                        value={selectedModel}
                        onChange={e => setSelectedModel(e.target.value)}
                        disabled={!selectedMarke || loadingModels}
                        required
                    >
                        <option value="">— pasirinkite —</option>
                        {models.map(m => {
                            const id = m.id ?? m.Id ?? m.modelId
                            const label = m.name ?? m.Name ?? m.pavadinimas ?? JSON.stringify(m)
                            return <option key={id} value={id}>{label}</option>
                        })}
                    </select>
                    {loadingModels && <small>Įkeliami modeliai…</small>}
                </div>

                <div className="mb-3">
                    <label className="form-label">Pavadinimas (Name)</label>
                    <input
                        name="Name"
                        className="form-control"
                        value={form.Name}
                        onChange={handleChange}
                        required
                    />
                </div>

                <div className="mb-3">
                    <label className="form-label">Trumpas aprašymas (Description)</label>
                    <textarea
                        name="Description"
                        className="form-control"
                        value={form.Description}
                        onChange={handleChange}
                        rows="4"
                        required
                    />
                </div>

                <div className="mb-3">
                    <label className="form-label">Kaina (Price) EUR</label>
                    <input
                        name="Price"
                        className="form-control"
                        value={form.Price}
                        onChange={handleChange}
                        type="number"
                        step="0.01"
                        min="0"
                        required
                    />
                </div>

                <div className="mb-3">
                    <label className="form-label">Nuotraukos</label>
                    <input
                        type="file"
                        className="form-control"
                        accept="image/jpeg,image/jpg,image/png,image/gif,image/webp"
                        multiple
                        onChange={handleImageChange}
                    />
                    <small className="form-text text-muted">
                        Palaikomi formatai: JPG, PNG, GIF, WEBP. Galite pasirinkti kelias nuotraukas.
                    </small>
                    {imagePreviews.length > 0 && (
                        <div className="mt-3 d-flex flex-wrap gap-2">
                            {imagePreviews.map((preview, index) => (
                                <div key={index} className="position-relative" style={{ width: '150px' }}>
                                    <img 
                                        src={preview} 
                                        alt={`Preview ${index + 1}`}
                                        className="img-thumbnail"
                                        style={{ width: '100%', height: '150px', objectFit: 'cover' }}
                                    />
                                    <button
                                        type="button"
                                        className="btn btn-danger btn-sm position-absolute top-0 end-0 m-1"
                                        onClick={() => handleRemoveImage(index)}
                                    >
                                        ×
                                    </button>
                                </div>
                            ))}
                        </div>
                    )}
                </div>

                <div className="mb-3">
                    <label className="form-label">Telefonai (Phone Numbers)</label>
                    <div className="d-flex gap-2 mb-2">
                        <select 
                            className="form-select" 
                            value={selectedPhone}
                            onChange={e => setSelectedPhone(e.target.value)}
                            disabled={loadingTelefonai}
                        >
                            <option value="">— pasirinkite telefoną —</option>
                            {telefonai.map(t => (
                                <option key={t.id} value={t.id}>{t.phoneNumber}</option>
                            ))}
                        </select>
                        <span className="align-self-center">arba</span>
                        <input
                            type="text"
                            className="form-control"
                            placeholder="Įveskite telefono numerį"
                            value={phoneInput}
                            onChange={e => setPhoneInput(e.target.value)}
                        />
                        <button 
                            type="button" 
                            className="btn btn-secondary"
                            onClick={handleAddPhone}
                        >
                            Pridėti
                        </button>
                    </div>
                    {addedPhones.length > 0 && (
                        <ul className="list-group">
                            {addedPhones.map((phone, index) => (
                                <li key={index} className="list-group-item d-flex justify-content-between align-items-center">
                                    {phone.phoneNumber}
                                    <button 
                                        type="button"
                                        className="btn btn-sm btn-danger"
                                        onClick={() => handleRemovePhone(index)}
                                    >
                                        Šalinti
                                    </button>
                                </li>
                            ))}
                        </ul>
                    )}
                </div>

                <button className="btn btn-primary" type="submit" disabled={submitting}>
                    {submitting ? 'Siunčiama…' : 'Įkelti automobilį'}
                </button>
            </form>
        </div>
    )
}
