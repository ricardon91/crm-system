import React from 'react';
import { Card } from '@/components/common/Card';
import { Users, UserPlus, TrendingUp, DollarSign, CheckCircle, AlertCircle } from 'lucide-react';

interface StatCardProps {
  title: string;
  value: string | number;
  icon: React.ReactNode;
  trend?: string;
  color: string;
}

const StatCard: React.FC<StatCardProps> = ({ title, value, icon, trend, color }) => (
  <Card className="hover:shadow-lg transition-shadow">
    <div className="flex items-center justify-between">
      <div>
        <p className="text-sm font-medium text-gray-600">{title}</p>
        <p className="text-3xl font-bold text-gray-900 mt-2">{value}</p>
        {trend && (
          <p className="text-sm text-green-600 mt-2">{trend}</p>
        )}
      </div>
      <div className={`p-3 rounded-full ${color}`}>
        {icon}
      </div>
    </div>
  </Card>
);

export const DashboardPage: React.FC = () => {
  // Mock data - in production, fetch from API
  const stats = [
    {
      title: 'Total Leads',
      value: 148,
      icon: <UserPlus className="w-6 h-6 text-white" />,
      trend: '+12% from last month',
      color: 'bg-blue-500',
    },
    {
      title: 'Active Customers',
      value: 89,
      icon: <Users className="w-6 h-6 text-white" />,
      trend: '+8% from last month',
      color: 'bg-green-500',
    },
    {
      title: 'Opportunities',
      value: 34,
      icon: <TrendingUp className="w-6 h-6 text-white" />,
      trend: '+23% from last month',
      color: 'bg-purple-500',
    },
    {
      title: 'Revenue',
      value: '$248.5K',
      icon: <DollarSign className="w-6 h-6 text-white" />,
      trend: '+15% from last month',
      color: 'bg-yellow-500',
    },
  ];

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-3xl font-bold text-gray-900">Dashboard</h1>
        <p className="text-gray-600 mt-1">Welcome back! Here's what's happening with your CRM.</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        {stats.map((stat, index) => (
          <StatCard key={index} {...stat} />
        ))}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <Card title="Recent Activity">
          <div className="space-y-4">
            <div className="flex items-start gap-3">
              <CheckCircle className="w-5 h-5 text-green-500 mt-0.5" />
              <div className="flex-1">
                <p className="text-sm font-medium text-gray-900">Lead converted to customer</p>
                <p className="text-xs text-gray-500 mt-1">John Doe - 2 hours ago</p>
              </div>
            </div>
            <div className="flex items-start gap-3">
              <UserPlus className="w-5 h-5 text-blue-500 mt-0.5" />
              <div className="flex-1">
                <p className="text-sm font-medium text-gray-900">New lead added</p>
                <p className="text-xs text-gray-500 mt-1">Jane Smith - 4 hours ago</p>
              </div>
            </div>
            <div className="flex items-start gap-3">
              <TrendingUp className="w-5 h-5 text-purple-500 mt-0.5" />
              <div className="flex-1">
                <p className="text-sm font-medium text-gray-900">Opportunity stage updated</p>
                <p className="text-xs text-gray-500 mt-1">Acme Corp Deal - Yesterday</p>
              </div>
            </div>
          </div>
        </Card>

        <Card title="Tasks">
          <div className="space-y-4">
            <div className="flex items-start gap-3">
              <AlertCircle className="w-5 h-5 text-red-500 mt-0.5" />
              <div className="flex-1">
                <p className="text-sm font-medium text-gray-900">Follow up with lead</p>
                <p className="text-xs text-gray-500 mt-1">Due today</p>
              </div>
            </div>
            <div className="flex items-start gap-3">
              <CheckCircle className="w-5 h-5 text-gray-400 mt-0.5" />
              <div className="flex-1">
                <p className="text-sm font-medium text-gray-900">Send proposal to client</p>
                <p className="text-xs text-gray-500 mt-1">Due tomorrow</p>
              </div>
            </div>
            <div className="flex items-start gap-3">
              <CheckCircle className="w-5 h-5 text-gray-400 mt-0.5" />
              <div className="flex-1">
                <p className="text-sm font-medium text-gray-900">Schedule demo call</p>
                <p className="text-xs text-gray-500 mt-1">Due in 3 days</p>
              </div>
            </div>
          </div>
        </Card>
      </div>
    </div>
  );
};
