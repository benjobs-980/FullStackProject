import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface CourseDescription {
  id: number;
  longDescription: string;
}

@Injectable({
  providedIn: 'root'
})
export class CourseDescriptionService {
  private apiUrl = 'https://localhost:7130/api/CourseDescription'; // backend URL

  constructor(private http: HttpClient) {}

  get(id: number): Observable<CourseDescription> {
    return this.http.get<CourseDescription>(`${this.apiUrl}/${id}`);
  }
}