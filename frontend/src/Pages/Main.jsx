import React from 'react'

export default function Main() {

    return (
        <div className="main-landing">
            <div className="card mb-4">
                <img
                    src="/kar2.JPG"
                    className="card-img-top"
                    alt="F1 car"
                    style={{ maxWidth: '100%', height: 'auto', objectFit: 'cover' }}
                />
            </div>
            <div className="card mb-5">
                <div className="card-body">
                    <h2 className="card-title">Čia yra geriausia automobilių pardavimų svetainė</h2>
                    <h3 className="card-text">Čia galima įkelti visus automobilius, kuriuos tik norite!</h3>
                </div>
            </div>
        </div>
    )
}
