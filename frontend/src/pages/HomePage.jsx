import { Link } from 'react-router-dom';
import { useContext } from 'react';
import { CartContext } from '../context/CartContext';
import { ProductContext } from '../context/ProductContext';
import { useTranslation } from 'react-i18next'; 

function HomePage() {
  const { addToCart } = useContext(CartContext);
  const { products } = useContext(ProductContext);
  const { t, i18n } = useTranslation(); 

  const getProductImage = (product) => {
    if (product.name.toLowerCase().includes('mac') || product.name.toLowerCase().includes('laptop')) {
      return 'https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=500&q=80';
    }
    if (product.name.toLowerCase().includes('shirt') || product.name.toLowerCase().includes('t-shirt')) {
      return 'https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=500&q=80';
    }
    if (product.name.toLowerCase().includes('react') || product.name.toLowerCase().includes('book')) {
      return 'https://images.unsplash.com/photo-1532012197267-da84d127e765?w=500&q=80';
    }
    return 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500&q=80';
  };

  return (
    <div style={{ padding: '20px', direction: i18n.language === 'ar' ? 'rtl' : 'ltr' }}>
      <h1 style={{ textAlign: 'center', color: '#fff' }}>🛒 {t('home_title')}</h1>
      
      <div style={{ display: 'flex', gap: '20px', justifyContent: 'center', flexWrap: 'wrap', marginTop: '30px' }}>
        
        {products.map(product => (
          <Link to={`/product/${product.id}`} key={product.id} style={{ textDecoration: 'none', color: 'inherit' }}>
            <div style={{ 
              border: '1px solid #e0e0e0', borderRadius: '12px', width: '300px', overflow: 'hidden',
              boxShadow: '0 4px 8px rgba(0,0,0,0.3)', background: '#fff', cursor: 'pointer', transition: 'transform 0.2s',
            }}
            onMouseEnter={(e) => e.currentTarget.style.transform = 'scale(1.03)'}
            onMouseLeave={(e) => e.currentTarget.style.transform = 'scale(1)'}
            >
              <img src={getProductImage(product)} alt={product.name} style={{ width: '100%', height: '200px', objectFit: 'cover' }} />
              
              <div style={{ padding: '15px' }}>
                <span style={{ background: '#e3f2fd', color: '#1976d2', padding: '4px 8px', borderRadius: '4px', fontSize: '12px' }}>
                  {product.categoryName}
                </span>
                <h3 style={{ margin: '10px 0 5px', color: '#222' }}>{product.name}</h3>
                <p style={{ color: '#666', fontSize: '14px', margin: '0 0 10px' }}>{product.description && product.description.substring(0, 30)}...</p>
                
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', borderTop: '1px solid #eee', paddingTop: '10px' }}>
                  <span style={{ fontWeight: 'bold', fontSize: '18px', color: '#2e7d32' }}>{product.price} {t('currency')}</span>
                  <span style={{ fontSize: '12px', color: '#888' }}>{t('available')}: {product.quantity}</span>
                </div>
                
                <button 
                  onClick={(e) => { e.preventDefault(); e.stopPropagation(); addToCart(product); }} 
                  style={{ width: '100%', marginTop: '10px', padding: '10px', background: '#1976d2', color: 'white', border: 'none', borderRadius: '6px', cursor: 'pointer', fontSize: '16px' }}
                >
                  {t('btn_add_cart')} 🛒
                </button>
              </div>
            </div>
          </Link>
        ))}
      </div>
    </div>
  );
}

export default HomePage;