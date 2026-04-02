import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { lucideX, lucideShieldAlert, lucideCheck } from '@ng-icons/lucide';

@Component({
  selector: 'app-policy-modal',
  standalone: true,
  imports: [CommonModule, NgIconComponent],
  templateUrl: './policy-modal.component.html',
  styleUrl: './policy-modal.component.css',
  viewProviders: [provideIcons({ lucideX, lucideShieldAlert, lucideCheck })]
})
export class PolicyModalComponent {
  @Output() closeModal = new EventEmitter<void>();
  @Output() acceptAll = new EventEmitter<void>();

  onClose() {
    this.closeModal.emit();
  }

  onAccept() {
    this.acceptAll.emit();
    this.closeModal.emit();
  }
}
