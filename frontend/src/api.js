import { authUtils } from './auth'

const API_BASE = import.meta.env.VITE_API_URL || '/api'

async function request(path, opts = {}) {
    // Add authorization header if token exists
    const headers = {
        ...opts.headers,
        ...authUtils.getAuthHeader()
    };

    const res = await fetch(`${API_BASE}${path}`, {
        ...opts,
        headers
    })
    
    // Handle 401 Unauthorized - token might be expired
    if (res.status === 401) {
        // Try to refresh token
        const refreshed = await tryRefreshToken();
        if (refreshed) {
            // Retry the request with new token
            const newHeaders = {
                ...opts.headers,
                ...authUtils.getAuthHeader()
            };
            const retryRes = await fetch(`${API_BASE}${path}`, {
                ...opts,
                headers: newHeaders
            });
            if (retryRes.ok) {
                const contentType = retryRes.headers.get('content-type') || '';
                if (!contentType.includes('application/json')) return null;
                return retryRes.json();
            }
        }
        // If refresh failed or retry failed, clear auth and throw
        authUtils.clearAuth();
        throw new Error('Session expired. Please login again.');
    }
    
    if (!res.ok) {
        let txt
        try { txt = await res.text() } catch(e) { txt = res.statusText }
        const err = txt || res.statusText || 'Network error'
        throw new Error(err)
    }
    const contentType = res.headers.get('content-type') || ''
    if (!contentType.includes('application/json')) return null
    return res.json()
}

async function tryRefreshToken() {
    const refreshToken = authUtils.getRefreshToken();
    if (!refreshToken) return false;

    try {
        const response = await fetch(`${API_BASE}/accessToken`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ refreshToken })
        });

        if (response.ok) {
            const data = await response.json();
            authUtils.setTokens(data.accessToken, data.refreshToken);
            return true;
        }
    } catch (error) {
        console.error('Token refresh failed:', error);
    }
    return false;
}

export const uploadImages = async (files) => {
    const formData = new FormData()
    files.forEach(file => formData.append('files', file))
    
    const res = await fetch(`${API_BASE}/upload-images`, {
        method: 'POST',
        body: formData
    })
    
    if (!res.ok) {
        throw new Error('Failed to upload images')
    }
    
    return res.json()
}

export const fetchMarkes = async () => {
    const response = await request('/markes?pageSize=1000')
    return response?.items || []
}
export const fetchMarke = (markeId) => request(`/markes/${markeId}`)
export const createMarke = (payload) => {
    return request('/markes', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}
export const updateMarke = (markeId, payload) => {
    return request(`/markes/${markeId}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}
export const deleteMarke = (markeId) => {
    return request(`/markes/${markeId}`, { method: 'DELETE' })
}

export const fetchModelsForMarke = async (markeId) => {
    console.log(`API: Fetching models for marke ${markeId}`)
    try {
        const response = await request(`/markes/${markeId}/modeliai?pageSize=1000`)
        console.log(`API: Response for marke ${markeId}:`, response)
        return response?.items || []
    } catch (err) {
        console.error(`API: Error fetching models for marke ${markeId}:`, err)
        throw err
    }
}
export const fetchModel = (markeId, modelId) => request(`/markes/${markeId}/modeliai/${modelId}`)
export const createModel = (markeId, payload) => {
    return request(`/markes/${markeId}/modeliai`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}
export const updateModel = (markeId, modelId, payload) => {
    return request(`/markes/${markeId}/modeliai/${modelId}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}
export const deleteModel = (markeId, modelId) => {
    return request(`/markes/${markeId}/modeliai/${modelId}`, { method: 'DELETE' })
}

export const fetchCarsForModel = async (markeId, modelId) => {
    const response = await request(`/markes/${markeId}/modeliai/${modelId}/masinos?pageSize=1000`)
    return response?.items || []
}
export async function fetchCar(markeId, modelId, carId) {
    try {
        var reposnse = await request(`/markes/${markeId}/modeliai/${modelId}/masinos/${carId}`)
        reposnse.Name = reposnse.Name.toUpperCase();
        return reposnse

    } catch (err) {
        try { return await request(`/masinos/${carId}`) } catch (e) { throw err }
    }
}

export const createCar = (markeId, modelId, payload) => {
    return request(`/markes/${markeId}/modeliai/${modelId}/masinos`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}

export const updateCar = (carId, payload) => {
    return request(`/masinos/${carId}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}

export const deleteCar = (carId) => {
    return request(`/masinos/${carId}`, { method: 'DELETE' })
}

// Telefonai API
export const fetchTelefonai = () => request('/telefonai')
export const fetchTelefonas = (telefonasId) => request(`/telefonai/${telefonasId}`)
export const createTelefonas = (payload) => {
    return request('/telefonai', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}
export const updateTelefonas = (telefonasId, payload) => {
    return request(`/telefonai/${telefonasId}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}
export const deleteTelefonas = (telefonasId) => {
    return request(`/telefonai/${telefonasId}`, { method: 'DELETE' })
}

// Paskyros API
export const fetchPaskyros = () => request('/paskyros')
export const fetchPaskyra = (paskyraId) => request(`/paskyros/${paskyraId}`)
export const createPaskyra = (payload) => {
    return request('/paskyros', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}
export const updatePaskyra = (paskyraId, payload) => {
    return request(`/paskyros/${paskyraId}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}
export const deletePaskyra = (paskyraId) => {
    return request(`/paskyros/${paskyraId}`, { method: 'DELETE' })
}

// Masina-Telefonas relationship API
export const fetchTelefonaiForMasina = (masinaId) => request(`/masinos/${masinaId}/telefonai`)
export const addTelefonasToMasina = (masinaId, payload) => {
    return request(`/masinos/${masinaId}/telefonai`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
}

// All Masinos API
export const fetchAllCars = () => request('/masinos')

// Authentication API
export const register = async (userName, email, password) => {
    const response = await fetch(`${API_BASE}/register`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ userName, email, password })
    });

    if (!response.ok) {
        const error = await response.text();
        throw new Error(error || 'Registration failed');
    }

    const data = await response.json();
    // Store tokens
    authUtils.setTokens(data.accessToken, data.refreshToken);
    
    // Decode JWT to extract user info and roles
    try {
        const payload = JSON.parse(atob(data.accessToken.split('.')[1]));
        const roles = Array.isArray(payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']) 
            ? payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
            : [payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']].filter(Boolean);
        
        authUtils.setUser({ 
            id: payload.sub,
            userName: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || userName,
            email: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] || email,
            roles: roles
        });
    } catch (err) {
        console.error('Failed to decode token:', err);
        authUtils.setUser({ userName, email });
    }
    
    return data;
}

export const login = async (userName, password) => {
    const response = await fetch(`${API_BASE}/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ userName, password })
    });

    if (!response.ok) {
        const error = await response.text();
        throw new Error(error || 'Login failed');
    }

    const data = await response.json();
    // Store tokens
    authUtils.setTokens(data.accessToken, data.refreshToken);
    
    // Decode JWT to extract user info and roles
    try {
        const payload = JSON.parse(atob(data.accessToken.split('.')[1]));
        const roles = Array.isArray(payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']) 
            ? payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
            : [payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']].filter(Boolean);
        
        authUtils.setUser({ 
            id: payload.sub,
            userName: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || userName,
            roles: roles
        });
    } catch (err) {
        console.error('Failed to decode token:', err);
        authUtils.setUser({ userName });
    }
    
    return data;
}

export const logout = async () => {
    try {
        await request('/logout', { method: 'POST' });
    } catch (error) {
        console.error('Logout error:', error);
    } finally {
        authUtils.clearAuth();
    }
}

export const refreshAccessToken = async () => {
    const refreshToken = authUtils.getRefreshToken();
    if (!refreshToken) {
        throw new Error('No refresh token available');
    }

    const response = await fetch(`${API_BASE}/accessToken`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ refreshToken })
    });

    if (!response.ok) {
        authUtils.clearAuth();
        throw new Error('Token refresh failed');
    }

    const data = await response.json();
    authUtils.setTokens(data.accessToken, data.refreshToken);
    
    // Decode JWT to extract user info and roles
    try {
        const payload = JSON.parse(atob(data.accessToken.split('.')[1]));
        const roles = Array.isArray(payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']) 
            ? payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
            : [payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']].filter(Boolean);
        
        authUtils.setUser({ 
            id: payload.sub,
            userName: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'],
            roles: roles
        });
    } catch (err) {
        console.error('Failed to decode refreshed token:', err);
    }
    
    return data;
}
