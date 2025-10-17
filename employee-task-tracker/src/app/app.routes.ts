import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Dashboard } from './dashboard/dashboard';
import { EmployeeList } from './employee-list/employee-list';
import { EmployeeAdd } from './employee-add/employee-add';
import { TaskAssignment } from './task-assignment/task-assignment';

export const routes: Routes = [
  { path: '', component: Dashboard},
  { path: 'employees', component: EmployeeList },
  { path: 'assign-task', component: TaskAssignment }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}