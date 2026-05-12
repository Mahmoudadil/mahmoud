import { createContext, useState } from 'react';

export const CartContext = createContext();

export const CartProvider = ({ children }) => {
  const [cartItems, setCartItems] = useState([]);

  const addToCart = (product) => {
    const existItem = cartItems.find(item => item.id === product.id);
    
    if (existItem) {
      setCartItems(cartItems.map(item => item.id === product.id ? { ...existItem, qty: existItem.qty + 1 } : item));
    } else {
      setCartItems([...cartItems, { ...product, qty: 1 }]);
    }
  };

  const clearCart = () => {
    setCartItems([]);
  };

  return (
    <CartContext.Provider value={{ cartItems, addToCart, clearCart }}>
      {children}
    </CartContext.Provider>
  );
};