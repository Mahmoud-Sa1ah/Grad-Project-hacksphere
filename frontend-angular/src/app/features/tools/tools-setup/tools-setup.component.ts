import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { lucideFolder, lucideFileText, lucideCircleAlert, lucideCircleCheck, lucideInfo } from '@ng-icons/lucide';

@Component({
  selector: 'app-tools-setup',
  standalone: true,
  imports: [CommonModule, RouterLink, NgIconComponent],
  templateUrl: './tools-setup.component.html',
  styleUrl: './tools-setup.component.css',
  viewProviders: [provideIcons({ lucideFolder, lucideFileText, lucideCircleAlert, lucideCircleCheck, lucideInfo })]
})
export class ToolsSetupComponent {

  downloadGuide(type: string) {
    // Mock download logic
    const content = `This is a placeholder guide for ${type}.\n\nIn a real application, this would download a PDF file from the server or assets folder.`;
    const blob = new Blob([content], { type: 'text/plain' });
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `${type}-guide-placeholder.txt`; // Using .txt for now as we don't have real PDFs
    document.body.appendChild(link);
    link.click();
    link.remove();
    window.URL.revokeObjectURL(url);
  }
}
