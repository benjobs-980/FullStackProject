import { NgModule } from '@angular/core';
import { RouterModule, Routes, ExtraOptions } from '@angular/router';
import { CourseListComponent } from './components/course-list/course-list.component';
import { PythonComponent } from './courses/python/python.component';
import { RubyComponent } from './courses/ruby/ruby.component';

const routes: Routes = [
  { path: '', component: CourseListComponent },          // Course list as default
  { path: 'course/python', component: PythonComponent }, // Individual Python course
  { path: 'course/ruby', component: RubyComponent },     // Individual Ruby course
  { path: '**', redirectTo: '' }                         // Fallback route
];

const routerOptions: ExtraOptions = {
  scrollPositionRestoration: 'enabled', // scrolls to top on navigation
  anchorScrolling: 'enabled',
};

@NgModule({
  imports: [RouterModule.forRoot(routes, routerOptions)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
