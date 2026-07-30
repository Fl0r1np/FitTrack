import { Component, OnInit, inject, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { UserInfo, FitnessLevel } from '../auth/auth.models';
import { Subscription, switchMap, of } from 'rxjs';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [CommonModule, FormsModule],
  providers: [DatePipe],
  templateUrl: './settings.html',
  styleUrl: './settings.css'
})
export class Settings implements OnInit, OnDestroy {
  // ... (keep the rest identical until the save() method)
  private authService = inject(AuthService);
  private datePipe = inject(DatePipe);
  private cdr = inject(ChangeDetectorRef);

  // The form state
  user: any = {
    id: '',
    profilePictureUrl: '',
    fullName: '',
    gender: '',
    birthDay: '',
    fitnessLevel: FitnessLevel.Beginner
  };

  // Expose Enum to template
  FitnessLevel = FitnessLevel;

  // Backup for cancel
  private originalUser: UserInfo | null = null;
  private userSub!: Subscription;

  // State to track which field is in edit mode
  editingField: string | null = null;
  hasChanges = false;
  isSaving = false;
  
  // Local profile picture states
  selectedProfilePicture: File | null = null;
  localProfilePictureUrl: string | null = null;

  ngOnInit() {
    this.userSub = this.authService.currentUser$.subscribe(currentUser => {
      if (currentUser) {
        if (!this.editingField) {
          this.originalUser = JSON.parse(JSON.stringify(currentUser));
          this.user = { ...this.originalUser };
          // Format the date for the date input (YYYY-MM-DD)
          if (this.user.birthDay) {
             this.user.birthDay = this.datePipe.transform(this.user.birthDay, 'yyyy-MM-dd') || '';
          }
        } else {
          // If we are currently editing, only silently update the profile picture
          if (this.originalUser) {
            this.originalUser.profilePictureUrl = currentUser.profilePictureUrl;
          }
          this.user.profilePictureUrl = currentUser.profilePictureUrl;
        }
      }
    });
  }

  ngOnDestroy() {
    if (this.userSub) {
      this.userSub.unsubscribe();
    }
    this.cleanupLocalUrl();
  }

  toggleEdit(field: string) {
    if (this.editingField === field) {
      this.editingField = null;
    } else {
      this.editingField = field;
    }
  }

  onFieldChange() {
    this.hasChanges = true;
  }

  triggerFileUpload() {
    document.getElementById('profilePicInput')?.click();
  }

  onFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      this.selectedProfilePicture = file;
      this.cleanupLocalUrl();
      this.localProfilePictureUrl = URL.createObjectURL(file);
      this.hasChanges = true;
    }
  }

  cancel() {
    this.editingField = null;
    this.hasChanges = false;
    this.selectedProfilePicture = null;
    this.cleanupLocalUrl();
    
    if (this.originalUser) {
      this.user = { ...this.originalUser };
      if (this.user.birthDay) {
        this.user.birthDay = this.datePipe.transform(this.user.birthDay, 'yyyy-MM-dd') || '';
      }
    }
    this.cdr.detectChanges();
  }

  save() {
    if (!this.user.id || this.isSaving) return;

    this.isSaving = true;
    
    // Prepare the payload according to backend specs
    const payload = {
      fullName: this.user.fullName,
      birthDay: new Date(this.user.birthDay).toISOString(),
      gender: this.user.gender,
      fitnessLevel: Number(this.user.fitnessLevel) as FitnessLevel
    };

    // First update the profile
    this.authService.updateProfile(this.user.id, payload).pipe(
      // If we have a profile picture selected, upload it sequentially AFTER the profile update succeeds
      switchMap(() => {
        if (this.selectedProfilePicture) {
          return this.authService.uploadProfilePicture(this.user.id, this.selectedProfilePicture);
        }
        return of(null);
      })
    ).subscribe({
      next: () => {
        this.isSaving = false;
        this.editingField = null;
        this.hasChanges = false;
        this.selectedProfilePicture = null;
        this.cleanupLocalUrl();
        console.log('Changes saved successfully');
        this.cdr.detectChanges();
        
      },
      error: (err) => {
        this.isSaving = false;
        console.error('Failed to save profile', err);
        this.cdr.detectChanges();
      }
    });
  }

  confirmEmail() {
    console.log('Confirm email triggered');
    // TODO: Implement backend integration
  }

  changePassword() {
    console.log('Change password triggered');
    // TODO: Implement backend integration
  }
  
  private cleanupLocalUrl() {
    if (this.localProfilePictureUrl) {
      URL.revokeObjectURL(this.localProfilePictureUrl);
      this.localProfilePictureUrl = null;
      this.cdr.detectChanges();
    }
  }

  getFitnessLevelText(level: any): string {
    const numLevel = Number(level);
    
    // If it's a valid enum number (1-5), TypeScript can reverse-map it directly to the string name
    if (!isNaN(numLevel) && FitnessLevel[numLevel]) {
      return FitnessLevel[numLevel];
    }
    
    // Fallback: If your backend JSON serializer is returning the string name directly (e.g. "Beginner")
    if (typeof level === 'string' && isNaN(numLevel)) {
      return level; 
    }
    
    return 'Unknown';
  }

  getProfilePictureUrl(): string {
    if (this.localProfilePictureUrl) return this.localProfilePictureUrl;
    
    if (!this.user.profilePictureUrl) return '';
    if (this.user.profilePictureUrl.startsWith('http')) {
      return this.user.profilePictureUrl;
    }
    return `${environment.serverUrl}${this.user.profilePictureUrl}`;
  }
}
