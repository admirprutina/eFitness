import { platformBrowserDynamic } from '@angular/platform-browser-dynamic';
import { createIcons, Dumbbell, LayoutDashboard, Users, Calendar, ShoppingBag, CreditCard, MessageSquare, Apple, Settings, LogOut, Bell, Tag, FileText, Activity, Star } from 'lucide';

import { AppModule } from './app/app-module';

platformBrowserDynamic()
  .bootstrapModule(AppModule)
  .then(() => {
    createIcons({
      icons: {
        Dumbbell,
        LayoutDashboard,
        Users,
        Calendar,
        ShoppingBag,
        CreditCard,
        MessageSquare,
        Apple,
        Settings,
        LogOut,
        Bell,
        Tag,
        FileText,
        Activity,
        Star,
      },
    });
  })
  .catch((err) => console.error(err));
