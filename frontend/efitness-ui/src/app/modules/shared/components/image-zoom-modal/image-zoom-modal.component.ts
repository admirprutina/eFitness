import { Component, EventEmitter, Input, Output, HostListener, OnChanges, SimpleChanges } from '@angular/core';

@Component({
  selector: 'app-image-zoom-modal',
  standalone: false,
  templateUrl: './image-zoom-modal.component.html',
  styleUrls: ['./image-zoom-modal.component.css'],
})
export class ImageZoomModalComponent implements OnChanges {
  @Input() isOpen = false;
  @Input() imageUrl: string | null = null;

  @Output() closed = new EventEmitter<void>();

  zoom = 1;

  zoomIn(): void {
    this.zoom = Math.min(3, +(this.zoom + 0.25).toFixed(2));
  }

  zoomOut(): void {
    this.zoom = Math.max(1, +(this.zoom - 0.25).toFixed(2));
  }

  close(): void {
    this.zoom = 1;
    this.closed.emit();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['isOpen']?.currentValue === true) {
      this.zoom = 1;
    }
  }

  @HostListener('document:keydown', ['$event'])
    onKeydown(event: KeyboardEvent): void {
      if (!this.isOpen) return;

      if (event.key === 'Escape') {
        this.close();
      }
    }
}