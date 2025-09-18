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
  newCourse: Course = new Course();

  constructor(private courseService: CourseService) {}

  ngOnInit(): void {
    this.loadCourses();
  }
  
  loadCourses(): void {
    this.courseService.getCourses().subscribe(data => {
      this.courses = data;
    });
  }

  onSubmit(): void {
    this.courseService.addCourse(this.newCourse).subscribe({
      next: (course) => {
        this.courses.push(course);
        this.newCourse = new Course(); // reset form
       
      },
      error: (err) => console.error('Add course failed', err)
    });
  }
}
