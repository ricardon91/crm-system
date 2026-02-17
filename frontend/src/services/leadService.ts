import api from './api';
import { Lead, CreateLeadRequest, UpdateLeadRequest, LeadStatus } from '@/types';

export const leadService = {
  async getAll(status?: LeadStatus): Promise<Lead[]> {
    const params = status ? { status } : {};
    const response = await api.get<Lead[]>('/leads', { params });
    return response.data;
  },

  async getById(id: string): Promise<Lead> {
    const response = await api.get<Lead>(`/leads/${id}`);
    return response.data;
  },

  async create(data: CreateLeadRequest): Promise<Lead> {
    const response = await api.post<Lead>('/leads', data);
    return response.data;
  },

  async update(id: string, data: UpdateLeadRequest): Promise<Lead> {
    const response = await api.put<Lead>(`/leads/${id}`, data);
    return response.data;
  },

  async delete(id: string): Promise<void> {
    await api.delete(`/leads/${id}`);
  },

  async convertToCustomer(id: string): Promise<Lead> {
    const response = await api.post<Lead>(`/leads/${id}/convert`);
    return response.data;
  },

  async getByUser(userId: string): Promise<Lead[]> {
    const response = await api.get<Lead[]>(`/leads/user/${userId}`);
    return response.data;
  },
};
