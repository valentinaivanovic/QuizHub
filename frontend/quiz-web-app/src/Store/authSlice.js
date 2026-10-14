import { createSlice } from '@reduxjs/toolkit';
import { jwtDecode } from "jwt-decode";

// Proveravamo da li već postoji sačuvan token pri pokretanju
const savedToken = localStorage.getItem("auth");
let initialUser = null;

if (savedToken) {
  try {
    const decoded = jwtDecode(savedToken);
    const currentTime = Math.floor(Date.now() / 1000);
    if (!decoded.exp || decoded.exp >= currentTime) {
      initialUser = {
        token: savedToken,
        role: decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"],
        username: decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"]
      };
    } else {
      localStorage.removeItem("auth");
    }
  } catch (err) {
    localStorage.removeItem("auth");
  }
}

const authSlice = createSlice({
  name: 'auth',
  initialState: {
    user: initialUser,
    loading: false
  },
  reducers: {
    loginSuccess: (state, action) => {
      const token = action.payload;
      localStorage.setItem("auth", token);
      const decoded = jwtDecode(token);
      
      state.user = {
        token: token,
        role: decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"],
        username: decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"]
      };
    },
    logout: (state) => {
      state.user = null;
      localStorage.removeItem("auth");
    }
  }
});

export const { loginSuccess, logout } = authSlice.actions;
export default authSlice.reducer;