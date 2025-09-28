import axios from 'axios';

const axiosInstance = axios.create({
  baseURL: "https://localhost:44313/api",
  withCredentials: true
});

axiosInstance.interceptors.request.use((config) => {

  const token = localStorage.getItem('auth');

  if (token!=null) {
    config.headers['Authorization'] = `Bearer ${token}`;
  };
  
  return config;
  
});

export default axiosInstance;