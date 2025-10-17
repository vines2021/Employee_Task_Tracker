import { User } from "./user.model";

export interface Manager {
  id: number;
  userId: number;
  user?: User; // Optional if you include user details
}