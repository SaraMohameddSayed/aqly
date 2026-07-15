import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { LanguageService } from './core/services/language.service';
import { ThemeService } from './core/services/theme.service';

@Component({
  selector: 'aqly-root',
  standalone: true,
  imports: [RouterOutlet],
  template: `<router-outlet />`
})
export class AppComponent {
  // Injected (not used directly in template) purely to instantiate the services at bootstrap
  // so language/theme/direction are applied before the first paint.
  private readonly languageService = inject(LanguageService);
  private readonly themeService = inject(ThemeService);
}
