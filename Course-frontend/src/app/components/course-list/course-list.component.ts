import { Component, OnInit } from '@angular/core';
import { CourseService } from '../../services/course.service';
import { Course } from '../../models/course.model';

@Component({
  selector: 'app-course-list',
  templateUrl: './course-list.component.html',
  styleUrls: ['./course-list.component.css']
})
export class CourseListComponent implements OnInit {
  courses: Course[] = [];

  constructor(private courseService: CourseService) {}

  ngOnInit(): void {
    this.loadCourses();
  }

  loadCourses(): void {
    this.courseService.getCourses().subscribe({
      next: (data: Course[]) => {
        // Ensure slug exists for each course
        this.courses = data.map(d => ({
          ...d,        // copy all backend properties
          slug: d.slug || d.title.toLowerCase().replace(/\s+/g, '-') // fallback if slug missing
        }));
      },
      error: (err) => console.error('Failed to fetch courses', err)
    });
  }
}
