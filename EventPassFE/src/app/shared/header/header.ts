import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';
import { UserService } from '../../core/services/user-service';
import { Subscription } from 'rxjs';
import { currentUserDto } from '../../core/dtos/auth/currentuser.dto';
import { Router, RouterLink } from "@angular/router";
import { ThemeMode, ThemeService } from '../../core/services/theme-service';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { ConfirmDialogComponent } from '../confirm-dialog/confirm-dialog';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, MatToolbarModule, MatButtonModule, MatIconModule, RouterLink, MatDialogModule],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class HeaderComponent implements OnInit, OnDestroy {
   
  service = inject(UserService);
  router = inject(Router);
  themeService = inject(ThemeService);
  dialog = inject(MatDialog);
  currentUser: currentUserDto | null = null;
  isAuthenticated = false;
  currentTheme: ThemeMode = 'light';
  private userSubscription: Subscription | undefined;
  private themeSubscription: Subscription | undefined;

  ngOnInit(): void {
   this.isAuthenticated = this.service.isLoggedIn();
 
   this.userSubscription = this.service.currentUser$.subscribe(user => {
      this.currentUser = user;
      this.isAuthenticated = !!user || this.service.isLoggedIn();
    });

    this.themeSubscription = this.themeService.themeMode$.subscribe(theme => {
      this.currentTheme = theme;
    });
  }

  ngOnDestroy(): void {
    this.userSubscription?.unsubscribe();
    this.themeSubscription?.unsubscribe();
  }

  redirectToHome() : void 
  {
    this.router.navigate(['/']);
  }

  toggleTheme(): void {
    this.themeService.toggleTheme();
  }

  onLogout(): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '400px',
      data: {
        title: 'Log Out',
        message: 'Are you sure you want to log out?',
        confirmText: 'Log Out',
        cancelText: 'Cancel'
      }
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (!confirmed) {
        return;
      }

      this.service.logout().subscribe({
        next: () => this.router.navigate(['/']),
        error: () => this.router.navigate(['/'])
      });
    });
  }

  get isDarkMode(): boolean {
    return this.currentTheme === 'dark';
  }
}
