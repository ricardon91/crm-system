import React, { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { leadService } from '@/services/leadService';
import { Card } from '@/components/common/Card';
import { Button } from '@/components/common/Button';
import { Plus, Edit, Trash2, UserCheck } from 'lucide-react';
import { Lead, LeadStatus, LeadSource } from '@/types';
import { format } from 'date-fns';

const getStatusBadge = (status: LeadStatus) => {
  const badges = {
    [LeadStatus.New]: 'bg-blue-100 text-blue-800',
    [LeadStatus.Contacted]: 'bg-yellow-100 text-yellow-800',
    [LeadStatus.Qualified]: 'bg-green-100 text-green-800',
    [LeadStatus.Unqualified]: 'bg-red-100 text-red-800',
    [LeadStatus.Converted]: 'bg-purple-100 text-purple-800',
    [LeadStatus.Lost]: 'bg-gray-100 text-gray-800',
  };
  
  const labels = {
    [LeadStatus.New]: 'New',
    [LeadStatus.Contacted]: 'Contacted',
    [LeadStatus.Qualified]: 'Qualified',
    [LeadStatus.Unqualified]: 'Unqualified',
    [LeadStatus.Converted]: 'Converted',
    [LeadStatus.Lost]: 'Lost',
  };
  
  return (
    <span className={`px-2 py-1 text-xs font-medium rounded-full ${badges[status]}`}>
      {labels[status]}
    </span>
  );
};

export const LeadsPage: React.FC = () => {
  const [selectedStatus, setSelectedStatus] = useState<LeadStatus | undefined>();
  const queryClient = useQueryClient();

  const { data: leads, isLoading } = useQuery({
    queryKey: ['leads', selectedStatus],
    queryFn: () => leadService.getAll(selectedStatus),
  });

  const deleteMutation = useMutation({
    mutationFn: leadService.delete,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['leads'] });
    },
  });

  const convertMutation = useMutation({
    mutationFn: leadService.convertToCustomer,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['leads'] });
    },
  });

  const handleDelete = (id: string) => {
    if (window.confirm('Are you sure you want to delete this lead?')) {
      deleteMutation.mutate(id);
    }
  };

  const handleConvert = (id: string) => {
    if (window.confirm('Convert this lead to a customer?')) {
      convertMutation.mutate(id);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Leads</h1>
          <p className="text-gray-600 mt-1">Manage your sales leads</p>
        </div>
        <Button variant="primary">
          <Plus className="w-5 h-5 mr-2" />
          Add Lead
        </Button>
      </div>

      <div className="flex gap-2 flex-wrap">
        <Button
          variant={selectedStatus === undefined ? 'primary' : 'secondary'}
          size="sm"
          onClick={() => setSelectedStatus(undefined)}
        >
          All
        </Button>
        {Object.values(LeadStatus).filter(v => typeof v === 'number').map((status) => (
          <Button
            key={status}
            variant={selectedStatus === status ? 'primary' : 'secondary'}
            size="sm"
            onClick={() => setSelectedStatus(status as LeadStatus)}
          >
            {LeadStatus[status as number]}
          </Button>
        ))}
      </div>

      <Card>
        {isLoading ? (
          <div className="text-center py-12">
            <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-primary-600"></div>
            <p className="text-gray-600 mt-4">Loading leads...</p>
          </div>
        ) : leads && leads.length > 0 ? (
          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-50">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Name
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Email
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Company
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Status
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Score
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Created
                  </th>
                  <th className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody className="bg-white divide-y divide-gray-200">
                {leads.map((lead: Lead) => (
                  <tr key={lead.id} className="hover:bg-gray-50">
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="text-sm font-medium text-gray-900">
                        {lead.firstName} {lead.lastName}
                      </div>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="text-sm text-gray-900">{lead.email}</div>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="text-sm text-gray-900">{lead.companyName || '-'}</div>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      {getStatusBadge(lead.status)}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap">
                      <div className="text-sm text-gray-900">{lead.score}</div>
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                      {format(new Date(lead.createdAt), 'MMM dd, yyyy')}
                    </td>
                    <td className="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                      <div className="flex items-center justify-end gap-2">
                        {lead.status !== LeadStatus.Converted && (
                          <button
                            onClick={() => handleConvert(lead.id)}
                            className="text-green-600 hover:text-green-900"
                            title="Convert to Customer"
                          >
                            <UserCheck className="w-5 h-5" />
                          </button>
                        )}
                        <button className="text-blue-600 hover:text-blue-900">
                          <Edit className="w-5 h-5" />
                        </button>
                        <button
                          onClick={() => handleDelete(lead.id)}
                          className="text-red-600 hover:text-red-900"
                        >
                          <Trash2 className="w-5 h-5" />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <div className="text-center py-12">
            <UserCheck className="w-12 h-12 text-gray-400 mx-auto mb-4" />
            <p className="text-gray-600 text-lg">No leads found</p>
            <p className="text-gray-500 text-sm mt-2">Get started by adding your first lead</p>
          </div>
        )}
      </Card>
    </div>
  );
};
