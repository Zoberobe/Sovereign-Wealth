import { useState, type SyntheticEvent } from 'react';
import { api } from '../api/client';
import { type GoalResponse } from '../types';

interface GoalCardProps {
    goal: GoalResponse;
    onUpdate: (updatedGoal: GoalResponse) => void; 
}

export function GoalCard({ goal, onUpdate }: GoalCardProps) {
    const [depositAmount, setDepositAmount] = useState('');
    const [isDepositing, setIsDepositing] = useState(false);
    const [error, setError] = useState('');

    const progressPercentage = Math.min((goal.currentAmount / goal.targetAmount) * 100, 100);

    async function handleDeposit(e: SyntheticEvent) {
        e.preventDefault();
        if (!depositAmount || Number(depositAmount) <= 0) return;

        setIsDepositing(true);
        setError('');

        try {
            const response = await api.post<GoalResponse>(`/financialgoals/${goal.id}/deposit`, {
                amount: Number(depositAmount)
            });
            
            onUpdate(response.data);
            setDepositAmount(''); 
        } catch {
            setError('Falha ao registrar o aporte. Verifique a conexão.');
        } finally {
            setIsDepositing(false);
        }
    }

    return (
        <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-6 flex flex-col justify-between">
            <div>
                <h3 className="text-xl font-bold text-gray-900">{goal.title}</h3>
                <p className="text-sm text-gray-500 mt-1">Alvo: {new Date(goal.targetDate).toLocaleDateString('pt-BR')}</p>
            </div>

            <div className="mt-6 space-y-2">
                <div className="flex justify-between text-sm font-medium">
                    <span className="text-gray-700">
                        Progresso: {goal.currentAmount.toLocaleString('pt-BR', { style: 'currency', currency: goal.currency })}
                    </span>
                    <span className="text-slate-900">
                        {goal.targetAmount.toLocaleString('pt-BR', { style: 'currency', currency: goal.currency })}
                    </span>
                </div>
                <div className="w-full bg-gray-100 rounded-full h-3 overflow-hidden">
                    <div 
                        className="bg-slate-900 h-3 rounded-full transition-all duration-1000 ease-out" 
                        style={{ width: `${progressPercentage}%` }}
                    />
                </div>
                
            </div>

            {/* O bloco da barra de progresso termina aqui... */}
            
            {/* Novo Painel de Inteligência Financeira */}
            {goal.requiredMonthlySavings > 0 ? (
                <div className="mt-4 p-3 bg-slate-50 rounded-lg border border-slate-200 flex justify-between items-center">
                    <span className="text-xs font-semibold text-slate-500 uppercase tracking-wider">Aporte Necessário</span>
                    <span className="text-sm font-bold text-slate-900">
                        {goal.requiredMonthlySavings.toLocaleString('pt-BR', { style: 'currency', currency: goal.currency })} <span className="text-xs font-normal text-slate-500">/ mês</span>
                    </span>
                </div>
            ) : (
                <div className="mt-4 p-3 bg-emerald-50 rounded-lg border border-emerald-100 flex justify-center items-center">
                    <span className="text-sm font-bold text-emerald-700">Diretriz Alcançada / Paga</span>
                </div>
            )}

            {/* O <form> de depósito começa aqui... */}

            <form onSubmit={handleDeposit} className="mt-6 pt-4 border-t border-gray-50 flex flex-col gap-2">
                <div className="flex gap-2">
                    <input
                        type="number"
                        step="0.01"
                        min="0.01"
                        value={depositAmount}
                        onChange={(e) => setDepositAmount(e.target.value)}
                        placeholder={`Aporte em ${goal.currency}`}
                        className="flex-1 px-3 py-2 rounded-lg border border-gray-300 focus:ring-2 focus:ring-emerald-500 outline-none text-sm bg-gray-50"
                    />
                    <button
                        type="submit"
                        disabled={isDepositing || !depositAmount}
                        className="px-4 py-2 bg-emerald-600 text-white rounded-lg text-sm font-semibold hover:bg-emerald-700 disabled:opacity-50 transition"
                    >
                        {isDepositing ? 'Injetando...' : 'Injetar Capital'}
                    </button>
                </div>
                {error && <p className="text-red-500 text-xs">{error}</p>}
            </form>
        </div>
    );
}