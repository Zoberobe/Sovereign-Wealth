import { useState, type SyntheticEvent } from 'react';
import { useAuth } from '../contexts/AuthContext';

export function Auth() {
    const { login, register } = useAuth();
    
    const [isLoginMode, setIsLoginMode] = useState(true);
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    
    const [error, setError] = useState('');
    const [isSubmitting, setIsSubmitting] = useState(false);

    async function handleSubmit(e: SyntheticEvent) {
        e.preventDefault();
        setError('');
        setIsSubmitting(true);

        try {
            if (isLoginMode) {
                await login({ email, password });
            } else {
                await register({ email, password });
            }
        } catch (err) {
            const apiError = err as { response?: { data?: { detail?: string } } };
            const errorMessage = apiError.response?.data?.detail || 'Ocorreu um erro ao conectar com o servidor.';
            setError(errorMessage);
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className="min-h-screen flex items-center justify-center p-4">
            <div className="max-w-md w-full bg-white rounded-2xl shadow-xl p-8 space-y-6 border border-gray-100">
                
                <div className="text-center">
                    <h1 className="text-3xl font-bold text-gray-900 tracking-tight">
                        Sovereign System
                    </h1>
                    <p className="text-sm text-gray-500 mt-2">
                        {isLoginMode ? 'Acesse o seu painel de controle.' : 'Forje a sua chave de acesso.'}
                    </p>
                </div>

                {error && (
                    <div className="bg-red-50 text-red-700 p-3 rounded-lg text-sm font-medium text-center">
                        {error}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="space-y-4">
                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">E-mail</label>
                        <input
                            type="email"
                            required
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            className="w-full px-4 py-3 rounded-lg border border-gray-300 focus:ring-2 focus:ring-slate-900 focus:border-slate-900 outline-none transition"
                            placeholder="seu@email.com"
                        />
                    </div>
                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">Senha</label>
                        <input
                            type="password"
                            required
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            className="w-full px-4 py-3 rounded-lg border border-gray-300 focus:ring-2 focus:ring-slate-900 focus:border-slate-900 outline-none transition"
                            placeholder="••••••••"
                        />
                    </div>

                    <button
                        type="submit"
                        disabled={isSubmitting}
                        className="w-full bg-slate-900 text-white font-semibold py-3 rounded-lg hover:bg-slate-800 transition disabled:opacity-70 mt-4"
                    >
                        {isSubmitting ? 'Processando...' : (isLoginMode ? 'Entrar' : 'Registrar')}
                    </button>
                </form>

                <div className="text-center mt-6">
                    <button
                        type="button"
                        onClick={() => {
                            setIsLoginMode(!isLoginMode);
                            setError(''); 
                        }}
                        className="text-sm text-slate-600 hover:text-slate-900 font-medium transition"
                    >
                        {isLoginMode 
                            ? 'Não possui uma conta? Inicie seu registro.' 
                            : 'Já possui uma chave? Acesse o sistema.'}
                    </button>
                </div>
                
            </div>
        </div>
    );
}