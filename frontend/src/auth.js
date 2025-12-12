// Token management utilities
const ACCESS_TOKEN_KEY = 'autominus_access_token';
const REFRESH_TOKEN_KEY = 'autominus_refresh_token';
const USER_KEY = 'autominus_user';

export const authUtils = {
    // Save tokens to localStorage
    setTokens(accessToken, refreshToken) {
        localStorage.setItem(ACCESS_TOKEN_KEY, accessToken);
        localStorage.setItem(REFRESH_TOKEN_KEY, refreshToken);
    },

    // Get access token
    getAccessToken() {
        return localStorage.getItem(ACCESS_TOKEN_KEY);
    },

    // Get refresh token
    getRefreshToken() {
        return localStorage.getItem(REFRESH_TOKEN_KEY);
    },

    // Clear all auth data
    clearAuth() {
        localStorage.removeItem(ACCESS_TOKEN_KEY);
        localStorage.removeItem(REFRESH_TOKEN_KEY);
        localStorage.removeItem(USER_KEY);
    },

    // Save user data
    setUser(user) {
        localStorage.setItem(USER_KEY, JSON.stringify(user));
    },

    // Get user data
    getUser() {
        const user = localStorage.getItem(USER_KEY);
        return user ? JSON.parse(user) : null;
    },

    // Check if user is authenticated
    isAuthenticated() {
        return !!this.getAccessToken();
    },

    // Get authorization header
    getAuthHeader() {
        const token = this.getAccessToken();
        return token ? { 'Authorization': `Bearer ${token}` } : {};
    },

    // Check if user is admin (SuperAdmin or ForumAdmin)
    isAdmin() {
        const user = this.getUser();
        if (!user || !user.roles) return false;
        return user.roles.includes('SuperAdmin') || user.roles.includes('ForumAdmin');
    }
};
