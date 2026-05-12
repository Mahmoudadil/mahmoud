import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next'; 

function RegisterPage() {
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const navigate = useNavigate();
  const { t, i18n } = useTranslation(); 
  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const response = await fetch('/api/Account/register', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, password, fullName })
      });

      if (response.ok) {
        alert(t('register_success'));
        navigate('/login');
      } else {
        alert('Error');
      }
    } catch (error) {
      console.error('Register error:', error);
      alert('Error');
    }
  };

  return (
    <div style={{ padding: '20px', direction: i18n.language === 'ar' ? 'rtl' : 'ltr', fontFamily: 'Arial', maxWidth: '400px', margin: '50px auto' }}>
      <h1 style={{ color: '#fff', textAlign: 'center' }}>📝 {t('register_title')}</h1>
      
      <div style={{ background: '#fff', padding: '30px', borderRadius: '12px', marginTop: '20px' }}>
        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '15px' }}>
          
          <div>
            <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('full_name')}:</label>
            <input type="text" value={fullName} onChange={(e) => setFullName(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }} />
          </div>

          <div>
            <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('email')}:</label>
            <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }} />
          </div>

          <div>
            <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('password')}:</label>
            <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }} />
          </div>

          <button 
            type="submit" 
            style={{ padding: '12px', background: '#2e7d32', color: 'white', border: 'none', borderRadius: '6px', fontSize: '18px', cursor: 'pointer', fontWeight: 'bold', marginTop: '10px' }}
          >
            {t('btn_register')} ✅
          </button>
        </form>

        <p style={{ textAlign: 'center', marginTop: '20px', color: '#666' }}>
          {t('have_account')} <Link to="/login" style={{ color: '#1976d2', textDecoration: 'none', fontWeight: 'bold' }}>{t('login_here')}</Link>
        </p>
      </div>
    </div>
  );
}

export default RegisterPage;