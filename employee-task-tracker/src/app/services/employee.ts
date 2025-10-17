import { HttpClient, HttpHeaders } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";

@Injectable({ providedIn: 'root' })
export class EmployeeService {
  private baseUrl = 'http://localhost:5133/api/Employee';

  constructor(private http: HttpClient) {}

  getMyTasks(): Observable<any> {
    return this.http.get(`${this.baseUrl}/my-tasks`, this.getAuthHeaders());
  }

  updateProgress(taskId: number, progress: string): Observable<any> {
    return this.http.put(`${this.baseUrl}/update-progress/${taskId}`, null, {
      params: { progress },
      ...this.getAuthHeaders()
    });
  }

  private getAuthHeaders() {
    const token = localStorage.getItem('jwtToken');
    return { headers: new HttpHeaders({ Authorization: `Bearer ${token}` }) };
  }
}