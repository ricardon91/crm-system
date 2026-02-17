// Enums
export enum LeadStatus {
  New = 1,
  Contacted = 2,
  Qualified = 3,
  Unqualified = 4,
  Converted = 5,
  Lost = 6,
}

export enum LeadSource {
  Website = 1,
  Referral = 2,
  SocialMedia = 3,
  Email = 4,
  PhoneCall = 5,
  TradeShow = 6,
  Advertisement = 7,
  Other = 8,
}

export enum OpportunityStage {
  Prospecting = 1,
  Qualification = 2,
  NeedsAnalysis = 3,
  Proposal = 4,
  Negotiation = 5,
  Closed = 6,
}

export enum OpportunityStatus {
  Open = 1,
  Won = 2,
  Lost = 3,
  Abandoned = 4,
}

export enum ActivityType {
  Call = 1,
  Email = 2,
  Meeting = 3,
  Task = 4,
  Deadline = 5,
  Note = 6,
}

export enum ActivityStatus {
  Planned = 1,
  InProgress = 2,
  Completed = 3,
  Cancelled = 4,
  Overdue = 5,
}

export enum CustomerStatus {
  Active = 1,
  Inactive = 2,
  Prospect = 3,
  Former = 4,
}

// DTOs
export interface Lead {
  id: string;
  firstName: string;
  lastName: string;
  fullName?: string;
  email: string;
  phone?: string;
  companyName?: string;
  jobTitle?: string;
  status: LeadStatus;
  source: LeadSource;
  score: number;
  notes?: string;
  assignedToUserId?: string;
  assignedToUserName?: string;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateLeadRequest {
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  companyName?: string;
  jobTitle?: string;
  source: LeadSource;
  notes?: string;
  assignedToUserId?: string;
}

export interface UpdateLeadRequest {
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  companyName?: string;
  jobTitle?: string;
  status: LeadStatus;
  score: number;
  notes?: string;
  assignedToUserId?: string;
}

export interface Customer {
  id: string;
  name: string;
  companyName?: string;
  email: string;
  phone?: string;
  address?: Address;
  industry?: string;
  annualRevenue?: number;
  employeeCount?: number;
  website?: string;
  notes?: string;
  status: CustomerStatus;
  lastContactDate?: string;
  createdAt: string;
}

export interface Address {
  street: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
}

export interface Opportunity {
  id: string;
  name: string;
  customerId: string;
  customerName: string;
  amount: number;
  stage: OpportunityStage;
  probability: number;
  expectedCloseDate: string;
  actualCloseDate?: string;
  description?: string;
  assignedToUserId?: string;
  assignedToUserName?: string;
  status: OpportunityStatus;
  lossReason?: string;
  createdAt: string;
}

export interface Activity {
  id: string;
  subject: string;
  description?: string;
  type: ActivityType;
  status: ActivityStatus;
  dueDate?: string;
  completedDate?: string;
  priority: number;
  assignedToUserId: string;
  assignedToUserName?: string;
  leadId?: string;
  customerId?: string;
  opportunityId?: string;
  contactId?: string;
  createdAt: string;
}

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  isActive: boolean;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
}

export interface LoginResponse {
  token: string;
  userId: string;
  email: string;
  fullName: string;
}

export interface DashboardStats {
  totalLeads: number;
  totalCustomers: number;
  totalOpportunities: number;
  totalRevenue: number;
  openTasks: number;
  overdueTasks: number;
}
