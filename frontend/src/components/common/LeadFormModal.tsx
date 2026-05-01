import React, { useState, useEffect } from 'react';
import { X } from 'lucide-react';
import { Button } from './Button';
import { Input } from './Input';
import { Lead, LeadSource, LeadStatus, CreateLeadRequest, UpdateLeadRequest } from '@/types';

interface LeadFormModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: CreateLeadRequest | UpdateLeadRequest) => void;
  isLoading?: boolean;
  lead?: Lead;
}

interface FormErrors {
  firstName?: string;
  lastName?: string;
  email?: string;
  source?: string;
  score?: string;
}

const SOURCE_LABELS: Record<LeadSource, string> = {
  [LeadSource.Website]: 'Website',
  [LeadSource.Referral]: 'Referral',
  [LeadSource.SocialMedia]: 'Social Media',
  [LeadSource.Email]: 'Email',
  [LeadSource.PhoneCall]: 'Phone Call',
  [LeadSource.TradeShow]: 'Trade Show',
  [LeadSource.Advertisement]: 'Advertisement',
  [LeadSource.Other]: 'Other',
};

const STATUS_LABELS: Record<LeadStatus, string> = {
  [LeadStatus.New]: 'New',
  [LeadStatus.Contacted]: 'Contacted',
  [LeadStatus.Qualified]: 'Qualified',
  [LeadStatus.Unqualified]: 'Unqualified',
  [LeadStatus.Converted]: 'Converted',
  [LeadStatus.Lost]: 'Lost',
};

const selectClass =
  'w-full px-3 py-2 border border-gray-300 rounded-lg shadow-sm focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-transparent transition-colors bg-white text-sm';

export const LeadFormModal: React.FC<LeadFormModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  isLoading = false,
  lead,
}) => {
  const isEdit = !!lead;

  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');
  const [email, setEmail] = useState('');
  const [phone, setPhone] = useState('');
  const [companyName, setCompanyName] = useState('');
  const [jobTitle, setJobTitle] = useState('');
  const [source, setSource] = useState<LeadSource>(LeadSource.Website);
  const [status, setStatus] = useState<LeadStatus>(LeadStatus.New);
  const [score, setScore] = useState('0');
  const [notes, setNotes] = useState('');
  const [errors, setErrors] = useState<FormErrors>({});

  useEffect(() => {
    if (isOpen) {
      setFirstName(lead?.firstName ?? '');
      setLastName(lead?.lastName ?? '');
      setEmail(lead?.email ?? '');
      setPhone(lead?.phone ?? '');
      setCompanyName(lead?.companyName ?? '');
      setJobTitle(lead?.jobTitle ?? '');
      setSource(lead?.source ?? LeadSource.Website);
      setStatus(lead?.status ?? LeadStatus.New);
      setScore(String(lead?.score ?? 0));
      setNotes(lead?.notes ?? '');
      setErrors({});
    }
  }, [isOpen, lead]);

  if (!isOpen) return null;

  const validate = (): boolean => {
    const next: FormErrors = {};
    if (!firstName.trim()) next.firstName = 'First name is required';
    if (!lastName.trim()) next.lastName = 'Last name is required';
    if (!email.trim()) {
      next.email = 'Email is required';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
      next.email = 'Enter a valid email address';
    }
    if (isEdit) {
      const s = Number(score);
      if (isNaN(s) || s < 0 || s > 100) next.score = 'Score must be between 0 and 100';
    }
    setErrors(next);
    return Object.keys(next).length === 0;
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;

    if (isEdit) {
      const data: UpdateLeadRequest = {
        firstName: firstName.trim(),
        lastName: lastName.trim(),
        email: email.trim(),
        phone: phone.trim() || undefined,
        companyName: companyName.trim() || undefined,
        jobTitle: jobTitle.trim() || undefined,
        status,
        score: Number(score),
        notes: notes.trim() || undefined,
      };
      onSubmit(data);
    } else {
      const data: CreateLeadRequest = {
        firstName: firstName.trim(),
        lastName: lastName.trim(),
        email: email.trim(),
        phone: phone.trim() || undefined,
        companyName: companyName.trim() || undefined,
        jobTitle: jobTitle.trim() || undefined,
        source,
        notes: notes.trim() || undefined,
      };
      onSubmit(data);
    }
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center">
      <div className="absolute inset-0 bg-black/50" onClick={onClose} />
      <div className="relative bg-white rounded-xl shadow-xl w-full max-w-lg mx-4 max-h-[90vh] overflow-y-auto">
        <div className="flex items-center justify-between px-6 py-4 border-b border-gray-200">
          <h2 className="text-lg font-semibold text-gray-900">
            {isEdit ? 'Edit Lead' : 'Add Lead'}
          </h2>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600 transition-colors"
          >
            <X className="w-5 h-5" />
          </button>
        </div>

        <form onSubmit={handleSubmit} className="px-6 py-5 space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <Input
              label="First Name *"
              value={firstName}
              onChange={e => setFirstName(e.target.value)}
              error={errors.firstName}
              placeholder="Jane"
            />
            <Input
              label="Last Name *"
              value={lastName}
              onChange={e => setLastName(e.target.value)}
              error={errors.lastName}
              placeholder="Doe"
            />
          </div>

          <Input
            label="Email *"
            type="email"
            value={email}
            onChange={e => setEmail(e.target.value)}
            error={errors.email}
            placeholder="jane@example.com"
          />

          <Input
            label="Phone"
            type="tel"
            value={phone}
            onChange={e => setPhone(e.target.value)}
            placeholder="+1 555 123 4567"
          />

          <div className="grid grid-cols-2 gap-4">
            <Input
              label="Company"
              value={companyName}
              onChange={e => setCompanyName(e.target.value)}
              placeholder="Acme Corp"
            />
            <Input
              label="Job Title"
              value={jobTitle}
              onChange={e => setJobTitle(e.target.value)}
              placeholder="CEO"
            />
          </div>

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Source</label>
            <select
              className={selectClass}
              value={source}
              onChange={e => setSource(Number(e.target.value) as LeadSource)}
            >
              {Object.values(LeadSource)
                .filter(v => typeof v === 'number')
                .map(v => (
                  <option key={v} value={v}>
                    {SOURCE_LABELS[v as LeadSource]}
                  </option>
                ))}
            </select>
          </div>

          {isEdit && (
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Status</label>
                <select
                  className={selectClass}
                  value={status}
                  onChange={e => setStatus(Number(e.target.value) as LeadStatus)}
                >
                  {Object.values(LeadStatus)
                    .filter(v => typeof v === 'number')
                    .map(v => (
                      <option key={v} value={v}>
                        {STATUS_LABELS[v as LeadStatus]}
                      </option>
                    ))}
                </select>
              </div>
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Score (0–100)
                </label>
                <input
                  type="number"
                  min={0}
                  max={100}
                  value={score}
                  onChange={e => setScore(e.target.value)}
                  className={`${selectClass} ${errors.score ? 'border-red-300' : ''}`}
                />
                {errors.score && (
                  <p className="mt-1 text-sm text-red-600">{errors.score}</p>
                )}
              </div>
            </div>
          )}

          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Notes</label>
            <textarea
              rows={3}
              value={notes}
              onChange={e => setNotes(e.target.value)}
              placeholder="Optional notes..."
              className="w-full px-3 py-2 border border-gray-300 rounded-lg shadow-sm focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-transparent transition-colors resize-none text-sm"
            />
          </div>

          <div className="flex justify-end gap-3 pt-2">
            <Button type="button" variant="secondary" onClick={onClose} disabled={isLoading}>
              Cancel
            </Button>
            <Button type="submit" variant="primary" isLoading={isLoading}>
              {isEdit ? 'Save Changes' : 'Add Lead'}
            </Button>
          </div>
        </form>
      </div>
    </div>
  );
};
