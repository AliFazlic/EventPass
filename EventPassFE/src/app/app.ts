import { Component, OnInit, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HeaderComponent } from "./shared/header/header";
import { FooterComponent } from "./shared/footer/footer";
import { ThemeService } from './core/services/theme-service';


@Component({
  selector: 'app-root',
  imports: [
    RouterOutlet,
    HeaderComponent,
    FooterComponent
],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private readonly themeService = inject(ThemeService);
  protected title = 'EventPassFE';

  ngOnInit(): void {
    this.themeService.initializeTheme();
  }
}
