import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { MatBadgeModule } from '@angular/material/badge';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { AuthService } from '../../services/auth-service';

@Component({
  selector: 'app-sidebar',
  imports: [
    CommonModule,
    RouterModule,
    MatIconModule,
    MatCardModule,
    MatListModule,
    MatSlideToggleModule,
    MatBadgeModule,
    TranslateModule,
  ],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss',
})
export class SidebarComponent {

  isAdmin: boolean = false;
  isDarkMode: boolean = false;

  constructor(private authService: AuthService) {
    
  }

  ngOnInit() {
    this.isAdmin = this.authService.isAdmin();

    this.isDarkMode = localStorage.getItem('darkMode') === 'true';
  
    this.toggleTheme({ checked: this.isDarkMode });
  }

  toggleTheme(event: any) {
    const isDark = event.checked;

    this.isDarkMode = isDark;
    localStorage.setItem('darkMode', isDark.toString());

    if (isDark) {
      document.documentElement.classList.add('dark-mode');
      document.body.querySelector('body main')?.classList.add('dark-mode');
      document.body
        .querySelector('body app-sidebar')
        ?.classList.add('dark-mode');
    } else {
      document.documentElement.classList.remove('dark-mode');
      document.body.querySelector('body main')?.classList.remove('dark-mode');
      document.body
        .querySelector('body app-sidebar')
        ?.classList.remove('dark-mode');
    }
  }
}
