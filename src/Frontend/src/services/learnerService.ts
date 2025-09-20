import { Course, Enrollment } from '../types';

class LearnerService {
  private baseUrl = process.env.REACT_APP_LEARNER_API_URL || 'https://localhost:5002/api';

  private getAuthHeaders(): HeadersInit {
    const token = localStorage.getItem('token');
    return {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`,
    };
  }

  async getEnrollments(): Promise<Enrollment[]> {
    const response = await fetch(`${this.baseUrl}/learner/enrollments`, {
      method: 'GET',
      headers: this.getAuthHeaders(),
    });

    if (!response.ok) {
      const text = await response.text();
      console.error('Enrollments fetch failed:', response.status, text);
      throw new Error('Failed to fetch enrollments');
    }

    return response.json();
  }

  async getAvailableCourses(): Promise<Course[]> {
    const response = await fetch(`${this.baseUrl}/learner/courses/available`, {
      method: 'GET',
      headers: this.getAuthHeaders(),
    });

    if (!response.ok) {
      throw new Error('Failed to fetch available courses');
    }

    return response.json();
  }

  async getCourseDetails(courseId: string): Promise<Course> {
    const response = await fetch(`${this.baseUrl}/learner/courses/${courseId}`, {
      method: 'GET',
      headers: this.getAuthHeaders(),
    });

    if (!response.ok) {
      throw new Error('Failed to fetch course details');
    }

    return response.json();
  }
}

export const learnerService = new LearnerService();
