import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-confirm-email',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './confirm-email.html',
  styleUrl: './confirm-email.css'
})
export class ConfirmEmail implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private authService = inject(AuthService);
  private cdr = inject(ChangeDetectorRef);

  isLoading = true;
  isSuccess = false;
  errorMessage = '';
  isLoggedIn = false;

  ngOnInit(): void {
    this.isLoggedIn = !!localStorage.getItem('token');

    this.route.queryParams.subscribe(params => {
      const userId = params['userId'];
      const code = params['code'];

      if (!userId || !code) {
        this.isLoading = false;
        this.errorMessage = 'Invalid confirmation link. Missing parameters.';
        this.cdr.detectChanges();
        return;
      }

      this.confirmUserEmail(userId, code);
    });
  }

  private confirmUserEmail(userId: string, code: string): void {
    this.authService.confirmEmail(userId, code).subscribe({
      next: () => {
        this.isLoading = false;
        this.isSuccess = true;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err.message || 'Failed to confirm email address.';
        this.cdr.detectChanges();
      }
    });
  }
}
