import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export type ToastType = 'info' | 'success' | 'warning' | 'error';

export interface ToastData {
  id: number;
  title: string;
  message: string;
  type: ToastType;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private readonly _toasts$ = new BehaviorSubject<ToastData[]>([]);
  public readonly toasts$ = this._toasts$.asObservable();

  show(
    title: string,
    message: string,
    type: ToastType = 'info',
    durationMs: number = 4000
  ): void {
    const toast: ToastData = {
      id: Date.now() + Math.floor(Math.random() * 1000),
      title,
      message,
      type,
    };

    const current = this._toasts$.value;
    this._toasts$.next([toast, ...current]);

    setTimeout(() => {
      this.hide(toast.id);
    }, durationMs);
  }

  hide(id: number): void {
    const current = this._toasts$.value;
    this._toasts$.next(current.filter((x) => x.id !== id));
  }
}