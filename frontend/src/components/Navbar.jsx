import { useContext } from 'react';
import { Link } from 'react-router-dom';
import { CartContext } from '../context/CartContext';
import { AuthContext } from '../context/AuthContext';
import { useTranslation } from 'react-i18next'; 

function Navbar() {
  const { cartItems } = useContext(CartContext);
  const { isAuthenticated, logout } = useContext(AuthContext);
  const totalItems = cartItems.reduce((total, item) => total + item.qty, 0);
  
  const { t, i18n } = useTranslation(); 

  const toggleLanguage = () => {
    const newLang = i18n.language === 'ar' ? 'en' : 'ar';
    i18n.changeLanguage(newLang);
    document.dir = newLang === 'ar' ? 'rtl' : 'ltr'; 
  };

  return (
    <nav style={{ 
      display: 'flex', 
      justifyContent: 'space-between', 
      alignItems: 'center', 
      padding: '15px 30px', 
      background: '#1e1e1e', 
      color: '#fff',
      boxShadow: '0 2px 5px rgba(0,0,0,0.3)',
      direction: i18n.language === 'ar' ? 'rtl' : 'ltr'
    }}>
      <div style={{ display: 'flex', gap: '20px', alignItems: 'center' }}>
        <Link to="/" style={{ color: '#fff', textDecoration: 'none', fontSize: '24px', fontWeight: 'bold' }}>
          🛍️ {t('nav_home')}
        </Link>
        <Link to="/admin" style={{ color: '#ff9800', textDecoration: 'none', fontSize: '16px', fontWeight: 'bold' }}>
          {t('nav_admin')} 👨‍💼
        </Link>
      </div>
      
      <div style={{ display: 'flex', gap: '20px', alignItems: 'center' }}>
        {/* زرار تغيير اللغة */}
        <button 
          onClick={toggleLanguage} 
          style={{ background: '#333', color: '#fff', border: '1px solid #555', padding: '8px 15px', borderRadius: '5px', cursor: 'pointer', fontWeight: 'bold' }}
        >
          {i18n.language === 'ar' ? 'EN' : 'عربي'}
        </button>

        <Link to="/cart" style={{ color: '#fff', textDecoration: 'none', position: 'relative', fontSize: '24px' }}>
          🛒 {t('nav_cart')}
          {totalItems > 0 && (
            <span style={{
              position: 'absolute', top: '-10px', right: '-10px', background: 'red', color: 'white',
              borderRadius: '50%', width: '20px', height: '20px', display: 'flex',
              justifyContent: 'center', alignItems: 'center', fontSize: '12px'
            }}>
              {totalItems}
            </span>
          )}
        </Link>

        {isAuthenticated ? (
          <button 
            onClick={logout} 
            style={{ background: '#f44336', color: 'white', border: 'none', padding: '8px 15px', borderRadius: '5px', cursor: 'pointer', fontWeight: 'bold' }}
          >
            {t('nav_logout')} 🚪
          </button>
        ) : (
          <Link to="/login" style={{ color: '#4caf50', textDecoration: 'none', fontSize: '16px', fontWeight: 'bold' }}>
            {t('nav_login')} 🔐
          </Link>
        )}
      </div>
    </nav>
  );
}

export default Navbar;