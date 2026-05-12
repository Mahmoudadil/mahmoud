import { createContext, useState, useEffect } from 'react';
import { mockProducts } from '../data/mockData';

export const ProductContext = createContext();

export const ProductProvider = ({ children }) => {
  const [products, setProducts] = useState(mockProducts);

  const fetchProducts = async () => {
    try {
      const response = await fetch('/api/Products', {
        headers: {
          'Cache-Control': 'no-cache',
          'Pragma': 'no-cache',
          'Expires': '0'
        }
      });
      if (!response.ok) {
        throw new Error('Network response was not ok');
      }
      const data = await response.json();
      if (data.length > 0) { 
        setProducts(data);
      }
    } catch (error) {
      console.error("فشل في جلب الداتا:", error);
    }
  };

  useEffect(() => {
    fetchProducts();
  }, []);

  const addProduct = (newProduct) => {
    setProducts([newProduct, ...products]);
  };

  
  const decreaseQuantities = (items) => {
    setProducts(prevProducts => {
      return prevProducts.map(p => {
        const item = items.find(i => i.productId === p.id);
        if (item) {
          return { ...p, quantity: Math.max(0, p.quantity - item.quantity) };
        }
        return p;
      });
    });
  };

  return (
    <ProductContext.Provider value={{ products, addProduct, fetchProducts, decreaseQuantities }}>
      {children}
    </ProductContext.Provider>
  );
};