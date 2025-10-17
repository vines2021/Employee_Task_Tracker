import { Employee } from "./employee.model";
import { Manager } from "./manager.model";

export interface TaskItem {
  id: number;
  title: string;
  description?: string;
  progress: string; // e.g., "Not Started", "In Progress", "Completed"
  assignedByManagerId: number;
  assignedToEmployeeId: number;
  assignedByManager?: Manager; // Optional
  assignedToEmployee?: Employee; // Optional
}

export type { Employee };
