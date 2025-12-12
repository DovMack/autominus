import React, { useEffect, useState } from 'react'
import { fetchMarkes, fetchModelsForMarke, fetchCarsForModel, fetchAllCars } from '../api'
import CarCard from '../Components/CarCard'
import { Link } from 'react-router-dom'

export default function Home(){
    const [markes, setMarkes] = useState([])
    const [models, setModels] = useState([])
    const [cars, setCars] = useState([])
    const [selectedMarke, setSelectedMarke] = useState('')
    const [selectedModel, setSelectedModel] = useState('')
    const [loadingMarkes, setLoadingMarkes] = useState(false)
    const [loadingModels, setLoadingModels] = useState(false)
    const [loadingCars, setLoadingCars] = useState(false)
    const [showingAllCars, setShowingAllCars] = useState(false)
    const [error, setError] = useState(null)
    useEffect(() => {
        setLoadingMarkes(true)
        fetchMarkes()
            .then(setMarkes)
            .catch(e => setError(e.message))
            .finally(()=> setLoadingMarkes(false))
    }, [])
    useEffect(() => {
        if (!selectedMarke) {
            setModels([])
            setSelectedModel('')
            return
        }
        setLoadingModels(true)
        fetchModelsForMarke(selectedMarke)
            .then(setModels)
            .catch(e => setError(e.message))
            .finally(()=> setLoadingModels(false))
    }, [selectedMarke])
    useEffect(() => {
        if (!selectedMarke || !selectedModel) {
            setCars([])
            return
        }
        setShowingAllCars(false)
        setLoadingCars(true)
        fetchCarsForModel(selectedMarke, selectedModel)
            .then(setCars)
            .catch(e => setError(e.message))
            .finally(()=> setLoadingCars(false))
    }, [selectedMarke, selectedModel])
    
    const handleShowAllCars = () => {
        setLoadingCars(true)
        setSelectedMarke('')
        setSelectedModel('')
        setShowingAllCars(true)
        fetchAllCars()
            .then(setCars)
            .catch(e => setError(e.message))
            .finally(() => setLoadingCars(false))
    }
    return (
        <div className="container">
            <section className="selectors">
                <div className="selector">
                    <label>Markė</label>
                    <select value={selectedMarke} onChange={e => setSelectedMarke(e.target.value)}>
                        <option value="">— pasirinkite —</option>
                        {markes.map(m => (
                            <option key={m.id ?? m.markeId ?? m.id} value={m.id ?? m.markeId ?? m.id}>
                                {m.name ?? m.pavadinimas ?? m.title ?? m}
                            </option>
                        ))}
                    </select>
                    {loadingMarkes && <small>Įkeliamos markės…</small>}
                </div>
                <div className="selector">
                    <label>Modelis</label>
                    <select value={selectedModel} onChange={e => setSelectedModel(e.target.value)} disabled={!selectedMarke || loadingModels}>
                        <option value="">— pasirinkite —</option>
                        {models.map(m => (
                            <option key={m.id ?? m.modelId ?? m.id} value={m.id ?? m.modelId ?? m.id}>
                                {m.name ?? m.pavadinimas ?? m.title ?? m}
                            </option>
                        ))}
                    </select>
                    {loadingModels && <small>Įkeliami modeliai…</small>}
                </div>
                <div className="selector">
                    <button onClick={handleShowAllCars} className="btn btn-primary">Rodyti visus automobilius</button>
                </div>
            </section>
            <section className="cars">
                <h2>Automobiliai{showingAllCars && ' (visi)'}</h2>
                {error && <div className="error">{error}</div>}
                {loadingCars && <div>Įkeliami automobiliai…</div>}
                {!loadingCars && cars.length === 0 && <div>Rasta 0 automobilių</div>}
                <div className="car-grid">
                    {cars.map(car => {
                        const carId = car.id ?? car.masinaId ?? car.carId
                        const linkPath = showingAllCars 
                            ? `/masinos/${carId}`
                            : `/markes/${selectedMarke}/modeliai/${selectedModel}/masinos/${carId}`
                        return (
                            <Link
                                key={carId}
                                to={linkPath}
                                state={{ car, markeId: selectedMarke, modelId: selectedModel }}
                                className="car-link"
                            >
                                <CarCard car={car} />
                            </Link>
                        )
                    })}
                </div>
            </section>
        </div>
    )
}
