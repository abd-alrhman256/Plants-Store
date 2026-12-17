import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Profile } from '../../api-services/profile';

@Component({
  imports: [CommonModule, FormsModule],
  standalone: true,
  selector: 'app-admin-profile',
  styleUrl: './adminprofile.css',
  templateUrl: './adminprofile.html',
})
export class AdminProfile implements OnInit {

  username = '';

  // Profile data
  admin: any = null;
  editAdmin: any = {};
  isEditing = false;

  isLoading = true;
  isSavingProfile = false;
  profileError = '';
  profileSuccess = '';

  // Password
  oldPassword = '';
  newPassword = '';
  confirmPassword = '';
  isSavingPassword = false;
  passwordError = '';
  passwordSuccess = '';

  constructor(
    private profileService: Profile,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    // Change 'username' to the key you use when saving the login data
    this.username = localStorage.getItem('username') || '';

    if (!this.username) {
      this.profileError = 'Username not found. Please log in again.';
      this.isLoading = false;
      return;
    }

    this.loadAdmin();
  }

  // ---------- Load ----------
  loadAdmin(): void {

    this.isLoading = true;
    this.profileError = '';

    this.profileService.getbyadminusername(this.username).subscribe({

      next: (data: any) => {
        console.log('Admin:', data);
        this.admin = data?.data ?? data;
        this.isLoading = false;
        this.cdr.detectChanges();
      },

      error: (err: any) => {
        console.error('Load admin error:', err);
        this.profileError = 'Could not load admin information.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ---------- Edit profile ----------
  startEdit(): void {
    this.editAdmin = { ...this.admin };   // copy, so Cancel discards changes
    this.isEditing = true;
    this.profileSuccess = '';
    this.profileError = '';
  }

  cancelEdit(): void {
    this.isEditing = false;
    this.profileError = '';
  }

  saveProfile(): void {

    this.profileError = '';
    this.profileSuccess = '';

    if (!this.editAdmin.name?.trim() || !this.editAdmin.email?.trim()) {
      this.profileError = 'Name and email are required.';
      return;
    }

    this.isSavingProfile = true;

    this.profileService.updatadmin(this.editAdmin).subscribe({

      next: () => {
        this.admin = { ...this.editAdmin };
        this.isEditing = false;
        this.isSavingProfile = false;
        this.profileSuccess = 'Profile updated successfully.';
        this.cdr.detectChanges();
      },

      error: (err: any) => {
        console.error('Update admin error:', err);
        this.isSavingProfile = false;
        this.profileError =
          typeof err.error === 'string' && err.error
            ? err.error
            : 'Failed to update profile.';
        this.cdr.detectChanges();
      }
    });
  }

  // ---------- Change password ----------
  changePassword(): void {

    this.passwordError = '';
    this.passwordSuccess = '';

    if (!this.oldPassword || !this.newPassword || !this.confirmPassword) {
      this.passwordError = 'Please fill in all password fields.';
      return;
    }

    if (this.newPassword.length < 6) {
      this.passwordError = 'New password must be at least 6 characters.';
      return;
    }

    if (this.newPassword !== this.confirmPassword) {
      this.passwordError = 'New password and confirmation do not match.';
      return;
    }

    // The service needs the numeric id, which comes from the loaded admin
    const id = Number(this.admin?.id ?? this.admin?.adminId);

    if (!id) {
      this.passwordError = 'Admin id not found in the loaded data.';
      return;
    }

    this.isSavingPassword = true;

    this.profileService
      .updatpasswprd(id, this.newPassword, this.oldPassword)
      .subscribe({

        next: () => {
          this.isSavingPassword = false;
          this.passwordSuccess = 'Password updated successfully.';
          this.oldPassword = '';
          this.newPassword = '';
          this.confirmPassword = '';
          this.cdr.detectChanges();
        },

        error: (err: any) => {
          console.error('Update password error:', err);
          this.isSavingPassword = false;
          this.passwordError =
            typeof err.error === 'string' && err.error
              ? err.error
              : 'Failed to update password.';
          this.cdr.detectChanges();
        }
      });
  }
}