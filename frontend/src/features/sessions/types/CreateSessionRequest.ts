export interface CreateSessionRequest {
  gameId: string;
  hostDisplayName: string;
  hostParticipates?: boolean;
}
