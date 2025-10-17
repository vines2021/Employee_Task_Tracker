import { Manager } from "./manager.model";
import { User } from "./user.model";

export interface Employee {
  id: number;
  userId: number;
  managerId: number;
  user?: User; // Optional
  manager?: Manager; // Optional
}