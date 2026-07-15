import { Injectable, signal, effect } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

export type AppLanguage = 'en' | 'ar';

const STORAGE_KEY = 'aqly.language';
const RTL_LANGUAGES: AppLanguage[] = ['ar'];

/**
 * Single source of truth for the active language + text direction.
 * Everything else (translate pipe, dir attribute, Material overlays, date/number formatting)
 * reacts to this signal — no component ever touches localStorage or <html dir> directly.
 */
@Injectable({ providedIn: 'root' })
export class LanguageService {
  readonly currentLanguage = signal<AppLanguage>(this.resolveInitialLanguage());
  readonly isRtl = signal<boolean>(RTL_LANGUAGES.includes(this.currentLanguage()));

  constructor(private readonly translate: TranslateService) {
    this.translate.addLangs(['en', 'ar']);
    this.translate.setDefaultLang('en');
    this.translate.use(this.currentLanguage());

    effect(() => {
      const lang = this.currentLanguage();
      const rtl = RTL_LANGUAGES.includes(lang);
      this.isRtl.set(rtl);
      document.documentElement.lang = lang;
      document.documentElement.dir = rtl ? 'rtl' : 'ltr';
      this.translate.use(lang);
      localStorage.setItem(STORAGE_KEY, lang);
    });
  }

  setLanguage(lang: AppLanguage): void {
    this.currentLanguage.set(lang);
  }

  toggle(): void {
    this.setLanguage(this.currentLanguage() === 'en' ? 'ar' : 'en');
  }

  private resolveInitialLanguage(): AppLanguage {
    const stored = localStorage.getItem(STORAGE_KEY) as AppLanguage | null;
    if (stored === 'en' || stored === 'ar') return stored;

    const browserLang = navigator.language?.slice(0, 2);
    return browserLang === 'ar' ? 'ar' : 'en';
  }
}
