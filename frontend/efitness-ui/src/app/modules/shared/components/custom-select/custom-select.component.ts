import { Component, EventEmitter, HostListener, Input, Output } from '@angular/core';

export interface CustomSelectOption {
  label: string;
  value: any;
}

@Component({
  selector: 'app-custom-select',
  standalone: false,
  templateUrl: './custom-select.component.html',
  styleUrls: ['./custom-select.component.css']
})
export class CustomSelectComponent {
  private static openedInstance: CustomSelectComponent | null = null;

  @Input() label?: string;
  @Input() options: CustomSelectOption[] = [];
  @Input() value: any;
  @Input() disabled = false;

  @Output() valueChange = new EventEmitter<any>();

  open = false;

  toggle(): void {
    if (this.disabled) return;

    if (
      CustomSelectComponent.openedInstance &&
      CustomSelectComponent.openedInstance !== this
    ) {
      CustomSelectComponent.openedInstance.open = false;
    }

    this.open = !this.open;

    CustomSelectComponent.openedInstance = this.open ? this : null;
  }

  select(option: CustomSelectOption): void {
    this.value = option.value;
    this.valueChange.emit(option.value);
    this.open = false;

    if (CustomSelectComponent.openedInstance === this) {
      CustomSelectComponent.openedInstance = null;
    }
  }

  get selectedLabel(): string {
    const found = this.options.find(x => x.value === this.value);
    return found ? found.label : '';
  }

  @HostListener('document:click', ['$event'])
  closeOutside(event: Event): void {
    const target = event.target as HTMLElement;

    if (!target.closest('.custom-select')) {
      this.open = false;

      if (CustomSelectComponent.openedInstance === this) {
        CustomSelectComponent.openedInstance = null;
      }
    }
  }
}