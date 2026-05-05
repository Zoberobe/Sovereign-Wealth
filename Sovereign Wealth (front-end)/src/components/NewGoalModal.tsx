import { useState, type SyntheticEvent } from 'react';
import { api } from '../api/client';
import { type CreateGoalPayload, type GoalResponse } from '../types';

interface NewGoalModalProps {
    isOpen: boolean;
    onClose: () => void;
    onSuccess: (newGoal: GoalResponse) => void;
}

export function NewGoalModal({ isOpen, onClose, onSuccess }: NewGoalModalProps) {
    const [title, setTitle] = useState('');
    const [targetAmount, setTargetAmount] = useState('');
    const [currency, setCurrency] = useState('CAD');
    const [targetDate, setTargetDate] = useState('');
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [error, setError] = useState('');

    if (!isOpen) return null;

    async function handleSubmit(e: SyntheticEvent) {
        e.preventDefault();
        setError('');
        setIsSubmitting(true);

        try {
            const payload: CreateGoalPayload = {
                title,
                targetAmount: Number(targetAmount),
                currency,
                targetDate: new Date(targetDate).toISOString(),
                category: 0 // Valor padrão para o seu Enum de categoria
            };

            const response = await api.post<GoalResponse>('/financialgoals', payload);
            
            // Limpa o formulário e avisa o Dashboard que a meta foi forjada
            setTitle('');
            setTargetAmount('');
            setTargetDate('');
            onSuccess(response.data);
            
        } catch (err) {
            const apiError = err as { response?: { data?: { detail?: string } } };
            setError(apiError.response?.data?.detail || 'Falha ao forjar o objetivo. Verifique os dados.');
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center p-4 z-50">
            <div className="bg-white rounded-2xl shadow-2xl max-w-md w-full p-6 border border-gray-100">
                <div className="flex justify-between items-center mb-6">
                    <h2 className="text-xl font-bold text-gray-900">Nova Diretriz Estratégica</h2>
                    <button onClick={onClose} className="text-gray-400 hover:text-gray-600 transition">✕</button>
                </div>

                {error && <div className="mb-4 bg-red-50 text-red-600 p-3 rounded-lg text-sm">{error}</div>}

                <form onSubmit={handleSubmit} className="space-y-4">
                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">Título do Projeto</label>
                        <input 
                            type="text" required value={title} onChange={e => setTitle(e.target.value)}
                            placeholder="Ex: Master of Science (MScAC)" 
                            className="w-full px-4 py-2 rounded-lg border border-gray-300 focus:ring-2 focus:ring-slate-900 outline-none"
                        />
                    </div>

                    <div className="grid grid-cols-3 gap-4">
                        <div className="col-span-2">
                            <label className="block text-sm font-medium text-gray-700 mb-1">Alvo Financeiro</label>
                            <input 
                                type="number" step="0.01" required value={targetAmount} onChange={e => setTargetAmount(e.target.value)}
                                placeholder="0.00" 
                                className="w-full px-4 py-2 rounded-lg border border-gray-300 focus:ring-2 focus:ring-slate-900 outline-none"
                            />
                        </div>
                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1">Moeda</label>
                            <select 
                                value={currency} onChange={e => setCurrency(e.target.value)}
                                className="w-full px-4 py-2 rounded-lg border border-gray-300 focus:ring-2 focus:ring-slate-900 outline-none"
                            >
                                <option value="CAD">CAD</option>
                                <option value="BRL">BRL</option>
                                <option value="USD">USD</option>
                            </select>
                        </div>
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">Data Limite</label>
                        <input 
                            type="date" required value={targetDate} onChange={e => setTargetDate(e.target.value)}
                            className="w-full px-4 py-2 rounded-lg border border-gray-300 focus:ring-2 focus:ring-slate-900 outline-none"
                        />
                    </div>

                    <button 
                        type="submit" disabled={isSubmitting}
                        className="w-full bg-slate-900 text-white font-semibold py-3 rounded-lg hover:bg-slate-800 transition mt-6 disabled:opacity-70"
                    >
                        {isSubmitting ? 'Processando...' : 'Confirmar Diretriz'}
                    </button>
                </form>
            </div>
        </div>
    );
}