import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CourseService } from '../../services/course.service';
import { Course } from '../../models/course.model';
import { CourseDescriptionService } from '../../services/course-description.service';
import { HttpClient } from '@angular/common/http';


@Component({
  selector: 'app-course-detail',
  templateUrl: './course-detail.component.html',
  styleUrls: ['./course-detail.component.css']
})
export class CourseDetailComponent implements OnInit {
  course: Course | null = null;
  longDescription: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private http: HttpClient, 
    private courseService: CourseService,
    private descriptionService: CourseDescriptionService,
  ) {}

  ngOnInit() {
  const id = +this.route.snapshot.paramMap.get('id')!;

  // Fetch course details
 this.http.get<any>(`https://localhost:7130/api/courses/${id}`).subscribe({
  next: (data: any) => this.course = data,
  error: (err: any) => console.error('Course fetch error', err)
});

  // Fetch long description from JSON backend
  this.descriptionService.get(id).subscribe({
    next: (data) => this.longDescription = data.longDescription,
    error: (err) => {
      console.log('No long description found', err);
      this.longDescription = null;
    }
  });
  }
}
