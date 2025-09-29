import React, { useEffect, useState } from 'react';
import AdminLogin from './AdminLogin';

const API_URL = 'http://localhost:5219';

interface User {
  id: string;
  username: string;
  email: string;
  createdAt: string;
}

const AdminPanel: React.FC = () => {
  const [pendingUsers, setPendingUsers] = useState<User[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [token, setToken] = useState('');

  useEffect(() => {
    if (!token) return;
    fetch(`${API_URL}/admin/pending`, {
      headers: { Authorization: `Bearer ${token}` }
    })
      .then(res => res.json())
      .then(data => setPendingUsers(data))
      .catch(() => setError('Failed to fetch pending users'));
  }, [token]);

  const handleAction = async (id: string, action: 'approve' | 'reject') => {
    try {
      const res = await fetch(`${API_URL}/admin/${action}/${id}`, {
        method: 'POST',
        headers: { Authorization: `Bearer ${token}` }
      });
      if (!res.ok) throw new Error('Action failed');
      setPendingUsers(users => users.filter(u => u.id !== id));
    } catch {
      setError(`Failed to ${action} user`);
    }
  };

  if (!token) {
    return <AdminLogin onLogin={setToken} />;
  }

  return (
    <div style={{ maxWidth: 600, margin: '2rem auto' }}>
      <h2>Admin Panel: Pending Users</h2>
      {error && <div style={{ color: 'red' }}>{error}</div>}
      <ul>
        {pendingUsers.map(user => (
          <li key={user.id} style={{ margin: '1rem 0', borderBottom: '1px solid #ccc' }}>
            <strong>{user.username}</strong> ({user.email})<br />
            Registered: {new Date(user.createdAt).toLocaleString()}<br />
            <button onClick={() => handleAction(user.id, 'approve')}>Approve</button>
            <button onClick={() => handleAction(user.id, 'reject')} style={{ marginLeft: 8 }}>Reject</button>
          </li>
        ))}
      </ul>
    </div>
  );
};

export default AdminPanel;
