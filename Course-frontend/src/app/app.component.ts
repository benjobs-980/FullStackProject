import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  theme: 'light-theme' | 'dark-theme' = 'light-theme';

  toggleTheme(): void {
    this.theme = this.theme === 'light-theme' ? 'dark-theme' : 'light-theme';
  }

  onNavigate(page: string): void {
    alert(`Navigate to ${page} page (dummy)`); // For now, just a dummy action
  }
}
