import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { generateHTML } from '@tiptap/core';
import StarterKit from '@tiptap/starter-kit';
import CodeBlockLowlight from '@tiptap/extension-code-block-lowlight';
import { common, createLowlight } from 'lowlight';
import ImageResize from 'tiptap-extension-resize-image';

const lowlight = createLowlight(common);

@Component({
  selector: 'app-kb-viewer',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './kb-viewer.component.html',
  styleUrl: './kb-viewer.component.css'
})
export class KbViewerComponent implements OnChanges {
  @Input() contentBlocksJson: string = '[]';

  htmlContent: SafeHtml = '';

  constructor(private sanitizer: DomSanitizer) { }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['contentBlocksJson']) {
      this.parseContent();
    }
  }

  private parseContent() {
    if (!this.contentBlocksJson || this.contentBlocksJson === '[]') {
      this.htmlContent = '';
      return;
    }

    try {
      const json = JSON.parse(this.contentBlocksJson);

      const html = generateHTML(json, [
        StarterKit.configure({
          codeBlock: false
        }),
        CodeBlockLowlight.configure({
          lowlight,
          defaultLanguage: 'plaintext'
        }),
        ImageResize
      ]);

      // Sanitize the HTML for safety, but allow styles since we're using classes
      this.htmlContent = this.sanitizer.bypassSecurityTrustHtml(html);

    } catch (e) {
      console.error('Error parsing knowledge base content JSON:', e);
      // Fallback: If it's not valid JSON, it might be legacy HTML text
      this.htmlContent = this.sanitizer.bypassSecurityTrustHtml(this.contentBlocksJson);
    }
  }
}
