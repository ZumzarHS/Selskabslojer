import type { SessionMember } from "./SessionMember";

export interface GetSessionResult {
  sessionId: string;
  sessionCode: string;
  gameId: string;
  status: string;
  templateKey: string;
  members: SessionMember[];
}