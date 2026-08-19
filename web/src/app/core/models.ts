export type CallSessionState = 'Ringing' | 'InProgress' | 'Resolved' | 'Escalated' | number;

export interface UtteranceTurn {
  id: string;
  speaker: string;
  text: string;
  timestamp: string;
}

export interface DiagnosisHypothesis {
  id: string;
  appliance: string;
  intent: string;
  summary: string;
  confidence: number;
  recommendedSteps: string[];
  requiresTechnician: boolean;
  createdAt: string;
}

export interface ToolInvocation {
  id: string;
  toolName: string;
  inputSummary: string;
  outputSummary?: string;
  succeeded: boolean;
  invokedAt: string;
}

export interface SessionSnapshot {
  id: string;
  state: CallSessionState;
  callerLabel?: string;
  applianceHint?: string;
  createdAt: string;
  updatedAt: string;
  turns: UtteranceTurn[];
  hypotheses: DiagnosisHypothesis[];
  toolInvocations: ToolInvocation[];
  bookedAppointmentId?: string;
  photoAnalysisSummary?: string;
}

export interface UtteranceResult {
  sessionId: string;
  agentReply: string;
  hypothesis?: DiagnosisHypothesis;
  state: CallSessionState;
  recentTools: ToolInvocation[];
}

export interface AppointmentSlot {
  id: string;
  startUtc: string;
  endUtc: string;
  technicianName: string;
  region?: string;
  isBooked: boolean;
  sessionId?: string;
}

export interface PhotoAnalysisResult {
  sessionId: string;
  summary: string;
  observations: string[];
  confidence: number;
}
