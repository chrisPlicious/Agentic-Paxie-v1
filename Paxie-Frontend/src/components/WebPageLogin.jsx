
import nPaxImage from '../assets/npax-white.png';
import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { api } from '../api/api';

export default function Login() {
  const navigate = useNavigate();
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [checkingAutoLogin, setCheckingAutoLogin] = useState(true);

  useEffect(() => {
    const checkAutoGuestLogin = async () => {
      try {
        const res = await api.getPublicFeatureFlag('AutoGuestLogin');
        if (res.data?.isEnabled) {
          await handleGuestLogin();
          return;
        }
      } catch {
        // Flag not reachable — proceed normally
      }
      setCheckingAutoLogin(false);
    };
    checkAutoGuestLogin();
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    try {
      const res = await api.userLogin({ UserName: username, Password: password });
      localStorage.setItem("npax-username", username);
      localStorage.setItem("npax-userid", res.data.userId);
      setLoading(false);
      navigate('/LandingPage');
    } catch (err) {
      const errRes = err.response || err;
      if (errRes.status === 401) {
        setError('Invalid username and password. Try again.');
      } else {
        setError('Something is wrong. Please try again later.');
      }
      setLoading(false);
    }
  };

  const handleGuestLogin = async () => {
    setLoading(true);
    setError('');
    try {
      const existingGuestId = localStorage.getItem('npax-guestid') || '';
      const res = await api.guestToken(existingGuestId);
      const { guestId, token } = res.data;
      localStorage.setItem('npax-guestid', guestId);
      localStorage.setItem('npax-userid', guestId);
      localStorage.setItem('npax-username', guestId);
      localStorage.setItem('npax-usertype', 'guest');
      localStorage.setItem('npax-guesttoken', token);
      navigate('/LandingPage');
    } catch {
      setError('Something is wrong. Please try again later.');
    } finally {
      setLoading(false);
    }
  };

  if (checkingAutoLogin) return null;

  return (
    <div className="min-h-screen flex items-center justify-center bg-[url('/adminBG.jpg')] select-none">
      <div className="w-full max-w-md mx-4 bg-white/10 backdrop-blur-lg rounded-2xl border border-white/10 shadow-2xl p-8">
        <div className="text-center mb-6">
          <div className="inline-flex items-center justify-center rounded-full">
            <img src={nPaxImage} alt="nPax Logo" className=" h-16" />
          </div>
          <h1 className="mt-3 text-white text-2xl font-semibold">WELCOME BACK USER</h1>
          <p className=" text-white/80 text-sm">Sign in to your account</p>
        </div>

        <form onSubmit={handleSubmit} className="space-y-3">
          <label className="block">
            <span className="text-white/90 text-sm">Username</span>
            <input
              type="text"
              required
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              className="mt-2 block w-full rounded-lg bg-white/10 border border-white/20 px-4 py-2 text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80"
              placeholder="Enter your username"
            />
          </label>

          <label className="block">
            <span className="text-white/90 text-sm">Password</span>
            <input
              type="password"
              required
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              className="mt-2 block w-full rounded-lg bg-white/10 border border-white/20 px-4 py-2 text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80"
              placeholder="Enter your password"
            />
          </label>

          {error && <p className={`text-red-600 text-sm mt-2 font-medium
            bg-white p-1.5 px-2 rounded-b-lg`}>{error}</p>}
        
          <div className="py-8">
            <button 
                type="submit" 
                disabled={loading}
                className={`w-full ${loading ? 'bg-white/20 text-gray-500' : 'bg-white hover:bg-white/25 hover:text-white text-[#183398]'}  text-md font-bold py-1.5 rounded-full transition`}
            >
                {loading ? "LOGGING IN..."  : "LOG IN"}
            </button>
          </div>

          <div className="mt-2 text-center">
            <button
              type="button"
              onClick={handleGuestLogin}
              disabled={loading}
              className="text-white/70 hover:text-white text-sm underline underline-offset-2 transition disabled:opacity-50"
            >
              Continue as Guest
            </button>
          </div>

        </form>

      </div>

    </div>
  );
}
