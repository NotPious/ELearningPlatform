import { Order } from '../types';

class OrderService {
  private baseUrl = process.env.REACT_APP_ORDER_API_URL || 'https://localhost:5003/api';

  private getAuthHeaders(): HeadersInit {
    const token = localStorage.getItem('token');
    return {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`,
    };
  }

  async createOrder(courseId: string): Promise<{ orderId: string; message: string }> {
    const response = await fetch(`${this.baseUrl}/order/create`, {
      method: 'POST',
      headers: this.getAuthHeaders(),
      body: JSON.stringify({ courseId }),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message || 'Failed to create order');
    }

    return response.json();
  }

  async getOrderHistory(): Promise<Order[]> {
    const response = await fetch(`${this.baseUrl}/order/history`, {
      method: 'GET',
      headers: this.getAuthHeaders(),
    });

    if (!response.ok) {
      throw new Error('Failed to fetch order history');
    }

    return response.json();
  }
}

export const orderService = new OrderService();
