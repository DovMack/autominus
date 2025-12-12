import React from 'react'

export default function CarCard({ car }) {
    const title = car.name ?? car.title ?? `${car.make ?? car.marke ?? ''} ${car.model ?? ''}`.trim()
    const created = car.created ? new Date(car.created).getFullYear() : ''
    const year = created || car.year || car.metai || car.metai_gam || ''
    const price = car.price ?? car.kaina ?? car.kaina_eur ?? ''
    const firstImage = car.images ? car.images.split(',')[0].trim() : null
    
    return (
        <article className="car-card">
            {firstImage && (
                <img 
                    src={`/uploads/${firstImage}`}
                    alt={title}
                    className="car-card-image"
                    style={{ width: '100%', height: '150px', objectFit: 'cover', borderRadius: '8px 8px 0 0', marginBottom: '8px' }}
                />
            )}
            <h3>{title || 'Automobilis'}</h3>
            <p>{year ? `Metai: ${year}` : 'Metai: —'}</p>
            <p>{price ? `Kaina: ${price} €` : 'Kaina: —'}</p>
        </article>
    )
}

