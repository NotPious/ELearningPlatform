import React, { useState, useEffect } from 'react';
import { learnerService } from '../services/learnerService';
import { orderService } from '../services/orderService';
import { Course } from '../types';

const BuyCourses: React.FC = () => {
  const [courses, setCourses] = useState<Course[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [purchasingCourse, setPurchasingCourse] = useState<string | null>(null);

  useEffect(() => {
    loadAvailableCourses();
  }, []);

  const loadAvailableCourses = async () => {
    try {
      setLoading(true);
      const data = await learnerService.getAvailableCourses();
      setCourses(data);
    } catch (error: any) {
      setError(error.message || 'Failed to load available courses');
    } finally {
      setLoading(false);
    }
  };

  const handlePurchase = async (courseId: string, courseTitle: string) => {
    try {
      setPurchasingCourse(courseId);
      await orderService.createOrder(courseId);
      alert(`Successfully enrolled in "${courseTitle}"!`);
      
      // Remove the purchased course from the list
      setCourses(courses.filter(course => course.id !== courseId));
    } catch (error: any) {
      alert(error.message || 'Failed to enroll in course');
    } finally {
      setPurchasingCourse(null);
    }
  };

  if (loading) {
    return (
      <div className="flex justify-center items-center h-64">
        <div className="text-lg">Loading available courses...</div>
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
      <h1 className="text-3xl font-bold mb-6">Available Courses</h1>
      
      {courses.length === 0 ? (
        <div className="text-center py-12">
          <div className="text-gray-500 text-lg mb-4">
            No courses available for enrollment at this time.
          </div>
          <button
            onClick={loadAvailableCourses}
            className="bg-blue-500 text-white px-6 py-2 rounded-lg hover:bg-blue-600"
          >
            Refresh
          </button>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {courses.map((course) => (
            <div key={course.id} className="bg-white rounded-lg shadow-md p-6">
              <h3 className="text-xl font-semibold mb-2">{course.title}</h3>
              <p className="text-gray-600 mb-4">{course.description}</p>
              <div className="space-y-2 text-sm text-gray-500 mb-4">
                <div><strong>Instructor:</strong> {course.instructor}</div>
                <div><strong>Duration:</strong> {course.durationHours} hours</div>
                <div className="text-lg font-bold text-green-600">
                  ${course.price.toFixed(2)}
                </div>
              </div>
              <button
                onClick={() => handlePurchase(course.id, course.title)}
                disabled={purchasingCourse === course.id}
                className="w-full bg-green-500 text-white py-2 px-4 rounded hover:bg-green-600 disabled:opacity-50 disabled:cursor-not-allowed"
              >
                {purchasingCourse === course.id ? 'Enrolling...' : 'Enroll Now'}
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default BuyCourses;
