import { Component, forwardRef, OnDestroy, OnInit, Output, EventEmitter, ViewChild, ElementRef } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TiptapEditorDirective } from 'ngx-tiptap';
import { Editor } from '@tiptap/core';
import StarterKit from '@tiptap/starter-kit';
import CodeBlockLowlight from '@tiptap/extension-code-block-lowlight';
import { common, createLowlight } from 'lowlight';
import Placeholder from '@tiptap/extension-placeholder';
import ImageResize from 'tiptap-extension-resize-image';
import { NgIconComponent, provideIcons } from '@ng-icons/core';
import { lucideBold, lucideItalic, lucideStrikethrough, lucideCode, lucideQuote, lucideList, lucideListOrdered, lucideImage, lucideHeading1, lucideHeading2, lucideUndo, lucideRedo, lucideTerminal } from '@ng-icons/lucide';

const lowlight = createLowlight(common);

@Component({
  selector: 'app-kb-editor',
  standalone: true,
  imports: [CommonModule, FormsModule, TiptapEditorDirective, NgIconComponent],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => KbEditorComponent),
      multi: true
    },
    provideIcons({ lucideBold, lucideItalic, lucideStrikethrough, lucideCode, lucideQuote, lucideList, lucideListOrdered, lucideImage, lucideHeading1, lucideHeading2, lucideUndo, lucideRedo, lucideTerminal })
  ],
  templateUrl: './kb-editor.component.html',
  styleUrl: './kb-editor.component.css'
})
export class KbEditorComponent implements OnInit, OnDestroy, ControlValueAccessor {
  @Output() imageUpload = new EventEmitter<{ file: File, callback: (url: string) => void }>();
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  editor!: Editor;
  value = '';

  onChange: any = () => { };
  onTouch: any = () => { };

  triggerImageUpload() {
    this.fileInput.nativeElement.click();
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    const file = input.files[0];

    // Emit the event to the parent
    this.imageUpload.emit({
      file,
      callback: (url: string) => {
        if (url) {
          (this.editor.chain().focus() as any).setImage({ src: url }).run();
        }
      }
    });

    input.value = ''; // Reset
  }

  ngOnInit() {
    this.editor = new Editor({
      extensions: [
        StarterKit.configure({
          codeBlock: false // we use custom CodeBlockLowlight
        }),
        CodeBlockLowlight.configure({
          lowlight,
          defaultLanguage: 'plaintext'
        }),
        ImageResize,
        Placeholder.configure({
          placeholder: 'Type "/" for commands or start writing...',
        })
      ],
      editorProps: {
        attributes: {
          class: 'prose dark:prose-invert prose-sm sm:prose-base focus:outline-none min-h-[300px] max-w-none px-4 py-4',
        },
        handleDrop: (view, event, _slice, moved) => {
          if (!moved && event.dataTransfer && event.dataTransfer.files && event.dataTransfer.files[0]) {
            const file = event.dataTransfer.files[0];
            if (file.type.startsWith('image/')) {
              event.preventDefault();
              this.imageUpload.emit({
                file,
                callback: (url: string) => {
                  if (url) {
                    const { schema } = view.state;
                    const coordinates = view.posAtCoords({ left: event.clientX, top: event.clientY });
                    const node = schema.nodes['image'].create({ src: url });
                    const transaction = view.state.tr.insert(coordinates?.pos || 0, node);
                    view.dispatch(transaction);
                  }
                }
              });
              return true;
            }
          }
          return false;
        },
        handlePaste: (view, event) => {
          if (event.clipboardData && event.clipboardData.files && event.clipboardData.files[0]) {
            const file = event.clipboardData.files[0];
            if (file.type.startsWith('image/')) {
              event.preventDefault();
              this.imageUpload.emit({
                file,
                callback: (url: string) => {
                  if (url) {
                    const { schema } = view.state;
                    const node = schema.nodes['image'].create({ src: url });
                    const transaction = view.state.tr.replaceSelectionWith(node);
                    view.dispatch(transaction);
                  }
                }
              });
              return true;
            }
          }
          return false;
        }
      },
      onUpdate: ({ editor }) => {
        // Export structured JSON
        const json = editor.getJSON();
        this.value = JSON.stringify(json);
        this.onChange(this.value);
      }
    });

    // Substantially delay setting content to ensure editor is fully mounted
    setTimeout(() => {
      if (this.value && this.value !== '[]') {
        this.setEditorContent(this.value);
      }
    });
  }

  ngOnDestroy() {
    if (this.editor) {
      this.editor.destroy();
    }
  }

  writeValue(value: string): void {
    if (value !== undefined && value !== null && value !== this.value) {
      this.value = value;
      if (this.editor) {
        this.setEditorContent(value);
      }
    }
  }

  private setEditorContent(value: string) {
    try {
      const json = JSON.parse(value);
      this.editor.commands.setContent(json, { emitUpdate: false });
    } catch (e) {
      // Fallback if not JSON (e.g. legacy HTML)
      this.editor.commands.setContent(value, { emitUpdate: false });
    }
  }

  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouch = fn;
  }
}
