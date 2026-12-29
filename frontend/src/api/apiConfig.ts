const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

export const API_URL = API_BASE_URL;

export const SIGNALR_URL = API_BASE_URL
    ? API_BASE_URL.replace(/\/api\/?$/, "/hubs/games")
    : "/hubs/games";