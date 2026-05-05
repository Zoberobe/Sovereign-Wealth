import { useState, useEffect } from 'react';
import { api } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import { type GoalResponse } from '../types';
import { NewGoalModal } from '../components/NewGoalModal';
import { GoalCard } from '../components/GoalCard';

export function Dashboard() {
    const { user, logout } = useAuth();
    const [goals, setGoals] = useState<GoalResponse[]>([]);
    
    const [cadRate, setCadRate] = useState<number | null>(null);
    
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState('');
    const [isModalOpen, setIsModalOpen] = useState(false);

    useEffect(() => {
        async function fetchDashboardData() {
            try {
                const [goalsResponse, rateResponse] = await Promise.all([
                    api.get<GoalResponse[]>('/financialgoals'),
                    api.get('/exchange/rate?from=CAD&to=BRL') 
                ]);
                
                setGoals(goalsResponse.data);
                setCadRate(rateResponse.data.rate);
            } catch {
                setError('Falha ao sincronizar com os servidores centrais.');
            } finally {
                setIsLoading(false);
            }
        }

        fetchDashboardData();
    }, []);

    const totalCurrentBRL = goals.reduce((acc, goal) => acc + goal.currentAmount, 0);
    const totalCurrentCAD = cadRate ? totalCurrentBRL / cadRate : 0;

    // Função crucial: Atualiza o React quando o GoalCard avisa que um depósito foi feito
    function handleUpdateGoal(updatedGoal: GoalResponse) {
        setGoals(prevGoals => prevGoals.map(g => g.id === updatedGoal.id ? updatedGoal : g));
    }

    return (
        <div className="min-h-screen p-8 max-w-6xl mx-auto space-y-8">
            
            <header className="flex justify-between items-end border-b border-gray-200 pb-4">
                <div>
                    <h1 className="text-3xl font-bold text-gray-900 tracking-tight">Painel de Soberania</h1>
                    <p className="text-sm text-gray-500 mt-1">Operador logado: {user?.email}</p>
                </div>
                <div className="flex gap-4 items-center">
                    <button 
                        onClick={() => setIsModalOpen(true)}
                        className="px-4 py-2 bg-slate-900 text-white text-sm font-semibold rounded-lg hover:bg-slate-800 transition shadow-sm"
                    >
                        + Forjar Meta
                    </button>
                    <button 
                        onClick={logout}
                        className="text-sm font-semibold text-red-600 hover:text-red-800 transition ml-2"
                    >
                        Desconectar
                    </button>
                </div>
            </header>

            {cadRate && (
                <div className="bg-slate-900 text-white p-6 rounded-2xl shadow-md flex justify-between items-center border border-slate-800">
                    <div>
                        <h2 className="text-sm font-medium text-slate-400">Patrimônio Global Projetado</h2>
                        <div className="flex items-baseline space-x-3 mt-1">
                            <span className="text-3xl font-bold">C$ {totalCurrentCAD.toLocaleString('en-CA', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}</span>
                            <span className="text-sm text-slate-400">CAD</span>
                        </div>
                    </div>
                    <div className="text-right">
                        <p className="text-xs text-slate-400 uppercase tracking-wider font-semibold">Cotação do Dia</p>
                        <p className="text-lg font-medium text-emerald-400">
                            1 CAD = {cadRate.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL', minimumFractionDigits: 4 })}
                        </p>
                    </div>
                </div>
            )}

            {isLoading && <p className="text-gray-500 animate-pulse">Sincronizando dados...</p>}
            {error && <p className="text-red-600 font-medium">{error}</p>}

            {!isLoading && !error && goals.length === 0 && (
                <div className="bg-white p-8 rounded-2xl border border-gray-100 text-center shadow-sm">
                    <h2 className="text-lg font-semibold text-gray-700">Nenhum objetivo traçado.</h2>
                    <p className="text-gray-500 mt-2">Está na hora de forjar a sua primeira meta.</p>
                </div>
            )}

            {/* AQUI É ONDE O CÓDIGO FICA LIMPO */}
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                {goals.map((goal) => (
                    <GoalCard 
                        key={goal.id} 
                        goal={goal} 
                        onUpdate={handleUpdateGoal} 
                    />
                ))}
            </div>

            <NewGoalModal 
                isOpen={isModalOpen} 
                onClose={() => setIsModalOpen(false)}
                onSuccess={(newGoal) => {
                    setGoals(prevGoals => [...prevGoals, newGoal]); 
                    setIsModalOpen(false); 
                }}
            />
            
        </div>
    );
}