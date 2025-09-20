import React, { useState, useEffect } from 'react';
import { learnerService } from '../services/learnerService';
import { Enrollment } from '../types';

const EnrolledCourses: React.FC = () => {
  const [enrollments, setEnrollments] = useState<Enrollment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    loadEnrollments();
  }, []);

  const loadEnrollments = async () => {
    try {
      setLoading(true);
      const data = await learnerService.getEnrollments();
      setEnrollments(data);
    } catch (error: any) {
      setError(error.message || 'Failed to load enrollments');
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="flex justify-center items-center h-64">
        <div className="text-lg">Loading your courses...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded">
        {error}
      </div>
    );
  }

  return (
    <div>
      <h1 className="text-3xl font-bold mb-6">My Enrolled Courses</h1>
      
      {enrollments.length === 0 ? (
        <div className="text-center py-12">
          <div className="text-gray-500 text-lg mb-4">
            You haven't enrolled in any courses yet.
          </div>
          <a
            href="/buy-courses"
            className="bg-blue-500 text-white px-6 py-2 rounded-lg hover:bg-blue-600"
          >
            Browse Courses
          </a>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {enrollments.map((enrollment) => (
            <div key={enrollment.enrollmentId} className="bg-white rounded-lg shadow-md p-6">
              <h3 className="text-xl font-semibold mb-2">{enrollment.title}</h3>
              <p className="text-gray-600 mb-4">{enrollment.description}</p>
              <div className="space-y-2 text-sm text-gray-500">
                <div><strong>Instructor:</strong> {enrollment.instructor}</div>
                <div><strong>Duration:</strong> {enrollment.durationHours} hours</div>
                <div><strong>Enrolled:</strong> {new Date(enrollment.enrolledAt).toLocaleDateString()}</div>
                <div><strong>Status:</strong> 
                  <span className={`ml-1 px-2 py-1 rounded text-xs ${
                    enrollment.status === 'Active' ? 'bg-green-100 text-green-800' : 'bg-gray-100 text-gray-800'
                  }`}>
                    {enrollment.status}
                  </span>
                </div>
              </div>
              <button className="mt-4 w-full bg-blue-500 text-white py-2 px-4 rounded hover:bg-blue-600">
                Continue Learning
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default EnrolledCourses;
