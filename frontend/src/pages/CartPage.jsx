import { useContext, useState } from 'react';
import { CartContext } from '../context/CartContext';
import { AuthContext } from '../context/AuthContext';
import { ProductContext } from '../context/ProductContext';
import { Link, useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';

function CartPage() {
  
  const { cartItems, clearCart } = useContext(CartContext);
  const { isAuthenticated, token } = useContext(AuthContext);
  const { decreaseQuantities } = useContext(ProductContext);
  const navigate = useNavigate();
  const { t, i18n } = useTranslation();

  const [isSubmitting, setIsSubmitting] = useState(false);
  const [orderSuccess, setOrderSuccess] = useState(false);

  const fixImageUrl = (url) => {
    if (!url) return '';
    if (url.includes("https://") && url.indexOf("https://") !== url.lastIndexOf("https://")) {
      return url.substring(url.lastIndexOf("https://"));
    }
    return url;
  };

  const totalPrice = cartItems.reduce((total, item) => total + (item.price * item.qty), 0);

  const handleCheckout = async () => {
    if (!isAuthenticated) {
      alert(t('must_login'));
      navigate('/login');
      return;
    }

    setIsSubmitting(true);
    try {
      const orderData = {
        items: cartItems.map(item => ({
          productId: item.id,
          quantity: item.qty,
          price: item.price
        }))
      };

      const response = await fetch('/api/Orders', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${token}`
        },
        body: JSON.stringify(orderData)
      });

      if (response.ok) {
        setOrderSuccess(true);
        clearCart(); 
        decreaseQuantities(orderData.items); 
      } else {
        let errorMsg = 'حدث خطأ';
        try {
          const errorData = await response.json();
          errorMsg = JSON.stringify(errorData);
        } catch (e) {
          errorMsg = response.statusText;
        }
        alert(`خطأ من السيرفر: ${response.status} - ${errorMsg}`);
      }
    } catch (error) {
      alert(`استثناء: ${error.message}`);
    } finally {
      setIsSubmitting(false);
    }
  };

  if (orderSuccess) {
    return (
      <div style={{ textAlign: 'center', padding: '50px', direction: i18n.language === 'ar' ? 'rtl' : 'ltr' }}>
        <h2 style={{ color: '#2e7d32' }}>{t('order_success')}</h2>
        <p>{t('processing_order')}</p>
        <Link to="/" style={{ color: '#1976d2', fontSize: '18px', marginTop: '20px', display: 'block' }}>{t('continue_shopping')}</Link>
      </div>
    );
  }

  if (cartItems.length === 0) {
    return (
      <div style={{ textAlign: 'center', padding: '50px', direction: i18n.language === 'ar' ? 'rtl' : 'ltr' }}>
        <h2>{t('empty_cart')} 😔</h2>
        <Link to="/" style={{ color: '#1976d2', fontSize: '18px' }}>{t('go_shopping')}</Link>
      </div>
    );
  }

  return (
    <div style={{ padding: '20px', direction: i18n.language === 'ar' ? 'rtl' : 'ltr', fontFamily: 'Arial', maxWidth: '800px', margin: '0 auto' }}>
      <h1 style={{ color: '#fff', textAlign: 'center' }}>🛒 {t('cart_title')}</h1>
      
      <div style={{ background: '#fff', borderRadius: '12px', padding: '20px', marginTop: '20px' }}>
        {cartItems.map(item => (
          <div key={item.id} style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', borderBottom: '1px solid #eee', padding: '15px 0' }}>
            <div style={{ display: 'flex', gap: '15px', alignItems: 'center' }}>
              <img src={fixImageUrl(item.image)} alt={item.name} style={{ width: '80px', height: '80px', objectFit: 'cover', borderRadius: '8px' }} />
              <div>
                <h3 style={{ margin: '0' }}>{item.name}</h3>
                <p style={{ margin: '5px 0 0', color: '#666' }}>{t('quantity')}: {item.qty}</p>
              </div>
            </div>
            <h3 style={{ color: '#2e7d32' }}>{item.price * item.qty} {t('currency')}</h3>
          </div>
        ))}

        <div style={{ marginTop: '20px', textAlign: i18n.language === 'ar' ? 'left' : 'right', borderTop: '2px solid #222', paddingTop: '20px' }}>
          <h2>{t('total')}: <span style={{ color: '#2e7d32' }}>{totalPrice} {t('currency')}</span></h2>
          <button 
            onClick={handleCheckout} 
            disabled={isSubmitting}
            style={{ padding: '12px 30px', background: isSubmitting ? '#999' : '#2e7d32', color: 'white', border: 'none', borderRadius: '6px', fontSize: '18px', cursor: isSubmitting ? 'not-allowed' : 'pointer', marginTop: '10px' }}
          >
            {isSubmitting ? '...' : `${t('btn_checkout')} 💳`}
          </button>
        </div>
      </div>
    </div>
  );
}

export default CartPage;