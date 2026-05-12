import { useParams, useNavigate } from 'react-router-dom';
import { useContext } from 'react';
import { CartContext } from '../context/CartContext';
import { ProductContext } from '../context/ProductContext';
import { useTranslation } from 'react-i18next'; 

function ProductDetailsPage() {
  const { id } = useParams(); 
  const navigate = useNavigate(); 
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

  const product = products.find(p => p.id === parseInt(id));

  if (!product) {
    return (
      <div style={{ textAlign: 'center', padding: '50px', direction: i18n.language === 'ar' ? 'rtl' : 'ltr' }}>
        <h2>Product not found!</h2>
        <button onClick={() => navigate('/')} style={{ padding: '10px 20px', cursor: 'pointer' }}>Home</button>
      </div>
    );
  }

  return (
    <div style={{ padding: '40px', direction: i18n.language === 'ar' ? 'rtl' : 'ltr', fontFamily: 'Arial, sans-serif', maxWidth: '900px', margin: '0 auto' }}>
      <button onClick={() => navigate('/')} style={{ marginBottom: '20px', padding: '8px 15px', background: '#eee', border: 'none', borderRadius: '5px', cursor: 'pointer' }}>
        {t('back_to_products')}
      </button>

      <div style={{ display: 'flex', gap: '30px', background: '#fff', padding: '20px', borderRadius: '12px', boxShadow: '0 4px 8px rgba(0,0,0,0.2)' }}>
        <img src={getProductImage(product)} alt={product.name} style={{ width: '400px', height: '400px', objectFit: 'cover', borderRadius: '8px' }} />
        
        <div style={{ flex: 1 }}>
          <span style={{ background: '#e3f2fd', color: '#1976d2', padding: '4px 8px', borderRadius: '4px', fontSize: '14px' }}>
            {product.categoryName}
          </span>
          <h1 style={{ margin: '15px 0', color: '#222' }}>{product.name}</h1>
          <p style={{ color: '#555', fontSize: '16px', lineHeight: '1.6', marginBottom: '20px' }}>{product.description}</p>
          
          <div style={{ borderTop: '1px solid #eee', paddingTop: '15px' }}>
            <p style={{ fontSize: '28px', fontWeight: 'bold', color: '#2e7d32', margin: '0 0 10px 0' }}>{product.price} {t('currency')}</p>
            <p style={{ color: '#888', margin: '0 0 20px 0' }}>{t('available_quantity')}: {product.quantity}</p>
            
            <button 
              onClick={() => addToCart(product)} 
              style={{ width: '100%', padding: '15px', background: '#1976d2', color: 'white', border: 'none', borderRadius: '8px', cursor: 'pointer', fontSize: '18px', fontWeight: 'bold' }}
            >
              {t('btn_add_cart')} 🛒
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}

export default ProductDetailsPage;