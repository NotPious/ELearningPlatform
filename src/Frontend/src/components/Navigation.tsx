import React from 'react';
import { Link, useLocation } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';

const Navigation: React.FC = () => {
  const { isAuthenticated, user, logout } = useAuth();
  const location = useLocation();

  if (!isAuthenticated || location.pathname === '/login') {
    return null;
  }

  return (
    <nav className="bg-blue-600 shadow-lg">
      <div className="container mx-auto px-4">
        <div className="flex justify-between items-center py-4">
          <div className="flex items-center space-x-4">
            <h1 className="text-white text-xl font-bold">E-Learning Platform</h1>
            <div className="flex space-x-4">
              <Link
                to="/enrolled-courses"
                className={`text-white hover:text-blue-200 px-3 py-2 rounded ${
                  location.pathname === '/enrolled-courses' ? 'bg-blue-700' : ''
                }`}
              >
                My Courses
              </Link>
              <Link
                to="/buy-courses"
                className={`text-white hover:text-blue-200 px-3 py-2 rounded ${
                  location.pathname === '/buy-courses' ? 'bg-blue-700' : ''
                }`}
              >
                Browse Courses
              </Link>
            </div>
          </div>
          <div className="flex items-center space-x-4">
            <span className="text-white">Welcome, {user?.username}</span>
            <button
              onClick={logout}
              className="bg-blue-700 text-white px-4 py-2 rounded hover:bg-blue-800"
            >
              Logout
            </button>
          </div>
        </div>
      </div>
    </nav>
  );
};

export default Navigation;
