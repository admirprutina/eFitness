import { Component, OnInit } from '@angular/core';
import { ToastService, ToastData } from '../../../../core/services/ui/toast.service';

@Component({
  selector: 'app-toast',
  standalone: false,
  templateUrl: './toast.component.html',
  styleUrls: ['./toast.component.css'],
})
export class ToastComponent implements OnInit {
  toasts: ToastData[] = [];

  constructor(private toastService: ToastService) {}

  ngOnInit(): void {
    this.toastService.toasts$.subscribe((data) => {
      this.toasts = data;
    });
  }

  close(id: number): void {
    this.toastService.hide(id);
  }
}