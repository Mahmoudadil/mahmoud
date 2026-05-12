import { useState, useContext, useEffect } from 'react';
import { ProductContext } from '../context/ProductContext';
import { AuthContext } from '../context/AuthContext';
import { useTranslation } from 'react-i18next'; 

function AdminPage() {
  const { products = [], addProduct, fetchProducts } = useContext(ProductContext);
  const { token } = useContext(AuthContext);
  const { t, i18n } = useTranslation();

  useEffect(() => {
    fetchProducts();
  }, []);

  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [price, setPrice] = useState('');
  const [quantity, setQuantity] = useState('');
  const [categoryId, setCategoryId] = useState('1');
  const [imagePreview, setImagePreview] = useState('https://via.placeholder.com/300x200?text=No+Image');

  const handleImageChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      setImagePreview(URL.createObjectURL(file));
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const newProduct = {
      id: Date.now(),
      name,
      description,
      price: parseFloat(price),
      quantity: parseInt(quantity),
      categoryName: categoryId === '1' ? 'Electronics' : categoryId === '2' ? 'Clothes' : 'Books',
      image: imagePreview
    };
    addProduct(newProduct);
    alert('Added locally! 🎉');
    setName(''); setDescription(''); setPrice(''); setQuantity('');
    setImagePreview('https://via.placeholder.com/300x200?text=No+Image');
  };

  const [selectedProductId, setSelectedProductId] = useState('');
  const [updateName, setUpdateName] = useState('');
  const [updateDescription, setUpdateDescription] = useState('');
  const [updatePrice, setUpdatePrice] = useState('');
  const [updateQuantity, setUpdateQuantity] = useState('');
  const [updateCategoryId, setUpdateCategoryId] = useState('1');

  const handleSelectProduct = (e) => {
    const id = e.target.value;
    setSelectedProductId(id);
    const product = products.find(p => p.id === parseInt(id));
    
    if (product) {
      setUpdateName(product.name);
      setUpdateDescription(product.description);
      setUpdatePrice(product.price);
      setUpdateQuantity(product.quantity);
      
      if (product.categoryName === 'Clothes') setUpdateCategoryId('2');
      else if (product.categoryName === 'Books') setUpdateCategoryId('3');
      else setUpdateCategoryId('1');
    }
  };

  const handleUpdateProduct = async (e) => {
    e.preventDefault();
    if (!selectedProductId) return;

    const formData = new FormData();
    formData.append('Name', updateName);
    formData.append('Description', updateDescription);
    formData.append('Price', updatePrice);
    formData.append('Quantity', updateQuantity);
    formData.append('CategoryId', updateCategoryId);

    try {
      const response = await fetch(`/api/Products/${selectedProductId}`, {
        method: 'PUT',
        headers: { 'Authorization': `Bearer ${token}` },
        body: formData
      });

      if (response.ok) {
        alert('Updated! 🎉');
        fetchProducts();
      } else {
        alert('Error');
      }
    } catch (error) {
      alert('Error');
    }
  };

  return (
    <div style={{ padding: '20px', direction: i18n.language === 'ar' ? 'rtl' : 'ltr', fontFamily: 'Arial', maxWidth: '600px', margin: '0 auto' }}>
      <h1 style={{ color: '#fff', textAlign: 'center' }}>👨‍💼 {t('admin_title')}</h1>
      
      <div style={{ background: '#fff', padding: '30px', borderRadius: '12px', marginTop: '20px' }}>
        <h2 style={{ borderBottom: '2px solid #eee', paddingBottom: '10px' }}>➕ {t('add_product')}</h2>
        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '15px' }}>
          <div>
            <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('product_name')}:</label>
            <input type="text" value={name} onChange={(e) => setName(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }} />
          </div>
          <div>
            <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('description')}:</label>
            <textarea value={description} onChange={(e) => setDescription(e.target.value)} required rows="3" style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }}></textarea>
          </div>
          <div style={{ display: 'flex', gap: '15px' }}>
            <div style={{ flex: 1 }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('price')}:</label>
              <input type="number" value={price} onChange={(e) => setPrice(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }} />
            </div>
            <div style={{ flex: 1 }}>
              <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('quantity')}:</label>
              <input type="number" value={quantity} onChange={(e) => setQuantity(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }} />
            </div>
          </div>
          <div>
            <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('category_id')}:</label>
            <input type="number" value={categoryId} onChange={(e) => setCategoryId(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }} />
          </div>
          <button type="submit" style={{ padding: '12px', background: '#2e7d32', color: 'white', border: 'none', borderRadius: '6px', fontSize: '18px', cursor: 'pointer', fontWeight: 'bold', marginTop: '10px' }}>
            {t('btn_add')} ➕
          </button>
        </form>
      </div>

      <div style={{ background: '#fff', padding: '30px', borderRadius: '12px', marginTop: '40px' }}>
        <h2 style={{ borderBottom: '2px solid #eee', paddingBottom: '10px' }}>🔄 {t('edit_product')}</h2>
        <form onSubmit={handleUpdateProduct} style={{ display: 'flex', flexDirection: 'column', gap: '15px' }}>
          
          <div>
            <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('select_product')}</label>
            <select value={selectedProductId} onChange={handleSelectProduct} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }}>
              <option value="">{t('select_product')}</option>
              {products.map(p => (
                <option key={p.id} value={p.id}>{p.name} ({t('current_quantity')}: {p.quantity})</option>
              ))}
            </select>
          </div>

          {selectedProductId && (
            <>
              <div>
                <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('new_quantity')}:</label>
                <input type="number" value={updateQuantity} onChange={(e) => setUpdateQuantity(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '2px solid #2196f3' }} />
              </div>
              <div>
                <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('product_name')}:</label>
                <input type="text" value={updateName} onChange={(e) => setUpdateName(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }} />
              </div>
              <div>
                <label style={{ display: 'block', marginBottom: '5px', fontWeight: 'bold' }}>{t('price')}:</label>
                <input type="number" value={updatePrice} onChange={(e) => setUpdatePrice(e.target.value)} required style={{ width: '100%', padding: '10px', borderRadius: '5px', border: '1px solid #ccc' }} />
              </div>
              <button type="submit" style={{ padding: '12px', background: '#1976d2', color: 'white', border: 'none', borderRadius: '6px', fontSize: '18px', cursor: 'pointer', fontWeight: 'bold', marginTop: '10px' }}>
                {t('save_changes')} 💾
              </button>
            </>
          )}
        </form>
      </div>
    </div>
  );
}

export default AdminPage;