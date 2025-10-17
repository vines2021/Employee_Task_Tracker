import { HttpClient, HttpHeaders } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";

@Injectable({ providedIn: 'root' })
export class ManagerService {
  private baseUrl = 'http://localhost:5133/api/Manager';

  constructor(private http: HttpClient) {}

  getEmployees(): Observable<any> {
    return this.http.get(`${this.baseUrl}/my-employees`, this.getAuthHeaders());
  }

  assignTask(title: string, description: string, employeeId: number): Observable<any> {
    return this.http.post(`${this.baseUrl}/assign-task`, null, {
      params: { title, description, employeeId },
      ...this.getAuthHeaders()
    });
  }

  private getAuthHeaders() {
    const token = localStorage.getItem('jwtToken');
    return { headers: new HttpHeaders({ Authorization: `Bearer ${token}` }) };
  }
}