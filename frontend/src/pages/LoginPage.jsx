import { useState, useContext } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { AuthContext } from '../context/AuthContext';
import { useTranslation } from 'react-i18next'; 

function LoginPage() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const { login } = useContext(AuthContext);
  const navigate = useNavigate();
  const { t, i18n } = useTranslation(); 

  const handleSubmit = async (e) => {
    e.preventDefault();
    const success = await login(email, password);
    if (success) {
      alert(t('login_success'));
      navigate('/');
    } else {
      alert(t('invalid_credentials'));
    }
  };

  return (
    <div style={{ padding: '20px', direction: i18n.language === 'ar' ? 'rtl' : 'ltr', fontFamily: 'Arial', maxWidth: '400px', margin: '50px auto' }}>
      <h1 style={{ color: '#fff', textAlign: 'center' }}>🔐 {t('login_title')}</h1>
      
      <div style={{ background: '#fff', padding: '30px', borderRadius: '12px', marginTop: '20px' }}>
        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '15px' }}>
          
          <div>
            <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('email')}:</label>
            <input 
              type="email" 
              value={email} 
              onChange={(e) => setEmail(e.target.value)} 
              required 
              style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }}
            />
          </div>

          <div>
            <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('password')}:</label>
            <input 
              type="password" 
              value={password} 
              onChange={(e) => setPassword(e.target.value)} 
              required 
              style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }}
            />
          </div>

          <button 
            type="submit" 
            style={{ padding: '12px', background: '#1976d2', color: 'white', border: 'none', borderRadius: '6px', fontSize: '18px', cursor: 'pointer', fontWeight: 'bold', marginTop: '10px' }}
          >
            {t('btn_login')} 🚀
          </button>
        </form>

        <p style={{ textAlign: 'center', marginTop: '20px', color: '#666' }}>
          {t('no_account')} <Link to="/register" style={{ color: '#2e7d32', textDecoration: 'none', fontWeight: 'bold' }}>{t('register_here')}</Link>
        </p>
      </div>
    </div>
  );
}

export default LoginPage;