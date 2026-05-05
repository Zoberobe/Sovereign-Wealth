// src/types/index.ts

export interface Milestone {
    id: string;
    title: string;
    targetAmount: number;
    isAchieved: boolean;
}

export interface GoalResponse {
    id: string;
    title: string;
    targetAmount: number;
    currentAmount: number;
    currency: string;
    targetDate: string;
    requiredMonthlySavings: number;
    milestones: Milestone[];
}

export interface CreateGoalPayload {
    title: string;
    targetAmount: number;
    currency: string;
    targetDate: string;
    category: number; 
}