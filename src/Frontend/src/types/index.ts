export interface User {
  userId: string;
  username: string;
}

export interface Course {
  id: string;
  title: string;
  description: string;
  price: number;
  instructor: string;
  durationHours: number;
  isActive: boolean;
  createdAt: string;
}

export interface Enrollment {
  enrollmentId: string;
  courseId: string;
  title: string;
  description: string;
  instructor: string;
  durationHours: number;
  enrolledAt: string;
  status: string;
}

export interface Order {
  orderId: string;
  courseId: string;
  courseTitle: string;
  amount: number;
  orderDate: string;
  status: string;
}

export interface LoginResponse {
  token: string;
  userId: string;
  username: string;
}
