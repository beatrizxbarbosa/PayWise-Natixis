import { Component } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
} from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { UserRegisterDTO } from './dto/user-register.dto';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router, RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { TranslateService } from '@ngx-translate/core';
import { LanguageSwitcherComponent } from '../../../shared/language-switcher/language-switcher.component';
import { formatDate } from '@angular/common';
import { AuthService } from '../../../services/auth-service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    TranslateModule,
    MatInputModule,
    MatButtonModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatIconModule,
    MatTooltipModule,
    LanguageSwitcherComponent,  
  ],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss'],
})
export class RegisterComponent {
  registerForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private router: Router,
    private translate: TranslateService,
    private authService: AuthService
  ) {
    this.registerForm = this.fb.group({
      firstName: [
        '',
        [
          Validators.required,
          Validators.minLength(2),
          Validators.maxLength(50),
          this.lettersOnlyValidator(),
        ],
      ],
      lastName: [
        '',
        [
          Validators.required,
          Validators.minLength(2),
          Validators.maxLength(50),
          this.lettersOnlyValidator(),
        ],
      ],
      dateOfBirth: [
        null,
        [Validators.required, this.ageRangeValidator(18, 130)],
      ],
      username: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: [
        '',
        [
          Validators.required,
          Validators.minLength(8),
          this.strongPasswordValidator(),
        ],
      ],
    });
  }

  ngOnInit(): void {
    const token = this.authService.getToken();
    if (token) {
      this.router.navigate(['/dashboard']);
    }
  }
    

  lettersOnlyValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (value && !/^[A-Za-zÀ-ÿ\s'-]+$/.test(value)) {
        return { lettersOnly: true };
      }
      return null;
    };
  }

  hidePassword = true;

  togglePasswordVisibility() {
    this.hidePassword = !this.hidePassword;
  }

  strongPasswordValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (value) {
        const hasLetter = /[A-Za-z]/.test(value);
        const hasNumber = /\d/.test(value);
        const specialCharCount = (value.match(/[^A-Za-z0-9]/g) || []).length;

        if (!hasLetter || !hasNumber || specialCharCount < 2) {
          return { weakPassword: true };
        }
      }
      return null;
    };
  }

  getPasswordStrength(): number {
    const value = this.registerForm.get('password')?.value || '';
    let score = 0;

    if (value.length >= 8) score++;
    if (/[A-Za-z]/.test(value)) score++;
    if (/\d/.test(value)) score++;
    if ((value.match(/[^A-Za-z0-9]/g) || []).length >= 2) score++;

    return score;
  }

  getPasswordStrengthLabel(): string {
    const score = this.getPasswordStrength();
  
    if (score <= 1) return this.translate.instant('REGISTER.PASSWORD_WEAK');
    if (score === 2) return this.translate.instant('REGISTER.PASSWORD_MODERATE');
    if (score >= 3) return this.translate.instant('REGISTER.PASSWORD_STRONG');
  
    return '';
  }

  getPasswordStrengthClass(): string {
    const score = this.getPasswordStrength();
    if (score <= 1) return 'weak';
    if (score === 2) return 'moderate';
    return 'strong';
  }

  ageRangeValidator(minAge: number, maxAge: number): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (value) {
        const today = new Date();
        const birthDate = new Date(value);
        let age = today.getFullYear() - birthDate.getFullYear();
        const m = today.getMonth() - birthDate.getMonth();
        if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
          age--;
        }
        if (age < minAge) {
          return { tooYoung: true };
        }
        if (age > maxAge) {
          return { tooOld: true };
        }
      }
      return null;
    };
  }

  onSubmit() {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const dto: UserRegisterDTO = this.registerForm.value;

    dto.dateOfBirth = formatDate(dto.dateOfBirth, 'yyyy-MM-dd', 'en-US');

    this.http.post('https://localhost:61311/api/Auth/register', dto).subscribe({
      next: () => {
        alert('User Registered!');
        this.router.navigate(['/login']);
      },
      error: (err) => alert('Error Registering: ' + err.message),
    });
  }

  switchLanguage(lang: string) {
    this.translate.use(lang);
  }
}
