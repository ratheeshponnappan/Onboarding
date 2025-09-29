import React, { useState } from 'react';
import RegistrationForm from './RegistrationForm';
import AdminPanel from './AdminPanel';

function App() {
  const [view, setView] = useState<'register' | 'admin'>('register');
  return (
    <div>
      <nav style={{ margin: '1rem', textAlign: 'center' }}>
        <button onClick={() => setView('register')}>Register</button>
        <button onClick={() => setView('admin')} style={{ marginLeft: 8 }}>Admin Panel</button>
      </nav>
      {view === 'register' ? <RegistrationForm /> : <AdminPanel />}
    </div>
  );
}

export default App;
